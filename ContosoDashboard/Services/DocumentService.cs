using ContosoDashboard.Data;
using ContosoDashboard.Models;
using Microsoft.EntityFrameworkCore;

namespace ContosoDashboard.Services;

public sealed class DocumentService : IDocumentService
{
    private readonly ApplicationDbContext _context;
    private readonly IFileValidator _validator;
    private readonly IFileStorageService _storage;

    public DocumentService(
        ApplicationDbContext context,
        IFileValidator validator,
        IFileStorageService storage)
    {
        _context = context;
        _validator = validator;
        _storage = storage;
    }

    public async Task<(Document? Document, string? Error)> UploadAsync(
        Stream content,
        string originalFileName,
        string title,
        DocumentCategory category,
        string? description,
        int ownerUserId,
        CancellationToken cancellationToken = default)
    {
        if (ownerUserId <= 0)
            return (null, "Debe iniciar sesión.");

        title = title.Trim();
        if (title.Length == 0)
            return (null, "El título es obligatorio.");
        if (title.Length > 255)
            return (null, "El título no puede superar 255 caracteres.");
        if (!Enum.IsDefined(category))
            return (null, "La categoría no es válida.");

        await using var bufferedContent = new MemoryStream();
        var fileSize = await CopyWithLimitAsync(
            content,
            bufferedContent,
            IFileValidator.MaximumFileSizeBytes,
            cancellationToken);
        if (fileSize == 0)
            return (null, "El archivo está vacío.");
        if (fileSize > IFileValidator.MaximumFileSizeBytes)
            return (null, "El archivo supera el límite de 25 MiB.");

        bufferedContent.Position = 0;
        var validation = await _validator.ValidateAsync(bufferedContent, originalFileName, cancellationToken);
        if (!validation.IsValid)
            return (null, validation.ErrorMessage);

        bufferedContent.Position = 0;
        var storedPath = await _storage.SaveAsync(bufferedContent, validation.Extension!, cancellationToken);

        var safeName = Path.GetFileName(originalFileName);
        if (string.IsNullOrWhiteSpace(safeName))
            safeName = $"document{validation.Extension}";
        if (safeName.Length > 255)
            safeName = safeName[..255];

        var document = new Document
        {
            Title = title,
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim()[..Math.Min(description.Trim().Length, 2000)],
            Category = category,
            OwnerUserId = ownerUserId,
            OriginalFileName = safeName,
            StoredRelativePath = storedPath,
            FileExtension = validation.Extension!,
            ContentType = validation.ContentType!,
            FileSizeBytes = fileSize,
            UploadedAtUtc = DateTime.UtcNow
        };

        try
        {
            _context.Documents.Add(document);
            await _context.SaveChangesAsync(cancellationToken);
            return (document, null);
        }
        catch (Exception persistenceException)
        {
            _context.Entry(document).State = EntityState.Detached;
            try
            {
                await _storage.DeleteAsync(storedPath, cancellationToken);
            }
            catch (Exception cleanupException)
            {
                throw new AggregateException(
                    "Document metadata could not be saved and the stored file could not be removed.",
                    persistenceException,
                    cleanupException);
            }
            throw;
        }
    }

    public Task<List<Document>> GetMyDocumentsAsync(int ownerUserId, CancellationToken cancellationToken = default)
        => _context.Documents
            .AsNoTracking()
            .Where(d => d.OwnerUserId == ownerUserId)
            .OrderByDescending(d => d.UploadedAtUtc)
            .ToListAsync(cancellationToken);

    public async Task<DocumentDownload?> DownloadAsync(
        int documentId,
        int ownerUserId,
        CancellationToken cancellationToken = default)
    {
        var document = await _context.Documents
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.DocumentId == documentId && d.OwnerUserId == ownerUserId, cancellationToken);

        if (document is null)
            return null;

        try
        {
            var stream = await _storage.OpenReadAsync(document.StoredRelativePath, cancellationToken);
            return new DocumentDownload(document, stream);
        }
        catch (FileNotFoundException)
        {
            return null;
        }
    }

    public async Task<bool> DeleteAsync(
        int documentId,
        int ownerUserId,
        CancellationToken cancellationToken = default)
    {
        var document = await _context.Documents
            .FirstOrDefaultAsync(d => d.DocumentId == documentId && d.OwnerUserId == ownerUserId, cancellationToken);

        if (document is null)
            return false;

        await using var fileBackup = await _storage.OpenReadAsync(document.StoredRelativePath, cancellationToken);
        var backup = new MemoryStream();
        await fileBackup.CopyToAsync(backup, cancellationToken);

        await _storage.DeleteAsync(document.StoredRelativePath, cancellationToken);
        _context.Documents.Remove(document);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (Exception persistenceException)
        {
            _context.Entry(document).State = EntityState.Unchanged;
            try
            {
                await _storage.RestoreAsync(document.StoredRelativePath, backup, cancellationToken);
            }
            catch (Exception restoreException)
            {
                throw new AggregateException(
                    "Document deletion failed and the stored file could not be restored.",
                    persistenceException,
                    restoreException);
            }
            throw;
        }
    }

    private static async Task<long> CopyWithLimitAsync(
        Stream source,
        Stream destination,
        long maximumBytes,
        CancellationToken cancellationToken)
    {
        var buffer = new byte[81920];
        long totalBytes = 0;
        int bytesRead;

        while ((bytesRead = await source.ReadAsync(buffer.AsMemory(), cancellationToken)) > 0)
        {
            if (totalBytes > maximumBytes - bytesRead)
                return maximumBytes + 1;

            await destination.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);
            totalBytes += bytesRead;
        }

        return totalBytes;
    }
}
