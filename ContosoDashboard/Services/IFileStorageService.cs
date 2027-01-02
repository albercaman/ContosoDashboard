namespace ContosoDashboard.Services;

public interface IFileStorageService
{
    Task<string> SaveAsync(Stream content, string extension, CancellationToken cancellationToken = default);
    Task<Stream> OpenReadAsync(string storedRelativePath, CancellationToken cancellationToken = default);
    Task DeleteAsync(string storedRelativePath, CancellationToken cancellationToken = default);
    Task RestoreAsync(string storedRelativePath, Stream content, CancellationToken cancellationToken = default);
}
