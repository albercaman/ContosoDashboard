namespace ContosoDashboard.Services;

public sealed record FileValidationResult(bool IsValid, string? ErrorMessage, string? Extension, string? ContentType);

public interface IFileValidator
{
    const long MaximumFileSizeBytes = 26_214_400;

    Task<FileValidationResult> ValidateAsync(Stream stream, string originalFileName, CancellationToken cancellationToken = default);
}
