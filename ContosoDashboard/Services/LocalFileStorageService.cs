using Microsoft.Extensions.Options;

namespace ContosoDashboard.Services;

public sealed class LocalFileStorageOptions
{
    public const string SectionName = "DocumentStorage";
    public string RootPath { get; set; } = "App_Data/DocumentStorage";
}

public sealed class LocalFileStorageService : IFileStorageService
{
    private readonly string _rootPath;

    public LocalFileStorageService(IOptions<LocalFileStorageOptions> options, IWebHostEnvironment environment)
    {
        var configured = options.Value.RootPath;
        _rootPath = Path.IsPathRooted(configured)
            ? Path.GetFullPath(configured)
            : Path.GetFullPath(Path.Combine(environment.ContentRootPath, configured));

        if (_rootPath.StartsWith(Path.GetFullPath(Path.Combine(environment.ContentRootPath, "wwwroot")), StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Document storage must remain outside wwwroot.");

        Directory.CreateDirectory(_rootPath);
    }

    public async Task<string> SaveAsync(Stream content, string extension, CancellationToken cancellationToken = default)
    {
        var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var fullPath = Path.Combine(_rootPath, fileName);

        try
        {
            await using var output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            await content.CopyToAsync(output, cancellationToken);
            await output.FlushAsync(cancellationToken);
        }
        catch (Exception saveException)
        {
            try
            {
                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }
            catch (Exception cleanupException)
            {
                throw new AggregateException(
                    "Document storage failed and its partial file could not be removed.",
                    saveException,
                    cleanupException);
            }
            throw;
        }

        return fileName;
    }

    public Task<Stream> OpenReadAsync(string storedRelativePath, CancellationToken cancellationToken = default)
    {
        var fullPath = ResolvePath(storedRelativePath);
        if (!File.Exists(fullPath))
            throw new FileNotFoundException("Stored document is unavailable.");
        Stream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string storedRelativePath, CancellationToken cancellationToken = default)
    {
        var fullPath = ResolvePath(storedRelativePath);
        if (File.Exists(fullPath))
            File.Delete(fullPath);
        return Task.CompletedTask;
    }

    public async Task RestoreAsync(string storedRelativePath, Stream content, CancellationToken cancellationToken = default)
    {
        var fullPath = ResolvePath(storedRelativePath);
        await using var output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        content.Position = 0;
        await content.CopyToAsync(output, cancellationToken);
        await output.FlushAsync(cancellationToken);
    }

    private string ResolvePath(string relativePath)
    {
        var fullPath = Path.GetFullPath(Path.Combine(_rootPath, relativePath));
        if (!fullPath.StartsWith(_rootPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Invalid stored document path.");
        return fullPath;
    }
}
