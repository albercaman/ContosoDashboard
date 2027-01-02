using ContosoDashboard.Models;

namespace ContosoDashboard.Services;

public sealed record DocumentDownload(Document Document, Stream Content);

public interface IDocumentService
{
    Task<(Document? Document, string? Error)> UploadAsync(
        Stream content,
        string originalFileName,
        string title,
        DocumentCategory category,
        string? description,
        int ownerUserId,
        CancellationToken cancellationToken = default);

    Task<List<Document>> GetMyDocumentsAsync(int ownerUserId, CancellationToken cancellationToken = default);
    Task<DocumentDownload?> DownloadAsync(int documentId, int ownerUserId, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int documentId, int ownerUserId, CancellationToken cancellationToken = default);
}
