using System.IO.Compression;
using System.Text;

namespace ContosoDashboard.Services;

public sealed class FileValidator : IFileValidator
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".txt", ".jpg", ".jpeg", ".png"
    };

    public async Task<FileValidationResult> ValidateAsync(
        Stream stream,
        string originalFileName,
        CancellationToken cancellationToken = default)
    {
        if (stream.Length < 1)
            return Invalid("El archivo está vacío.");

        if (stream.Length > IFileValidator.MaximumFileSizeBytes)
            return Invalid("El archivo supera el límite de 25 MiB.");

        var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
            return Invalid("Tipo de archivo no permitido.");

        if (!stream.CanRead)
            return Invalid("No se pudo leer el archivo.");

        stream.Position = 0;
        var bytes = new byte[stream.Length];
        await stream.ReadExactlyAsync(bytes, cancellationToken);
        stream.Position = 0;

        var detected = DetectContent(bytes, extension);
        if (detected is null)
            return Invalid("El contenido no coincide con una extensión admitida.");

        var mime = extension switch
        {
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".xls" => "application/vnd.ms-excel",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ".ppt" => "application/vnd.ms-powerpoint",
            ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
            ".txt" => "text/plain",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            _ => null
        };

        if (detected != extension)
            return Invalid("La extensión no coincide con el contenido real del archivo.");

        return new FileValidationResult(true, null, extension, mime);
    }

    private static FileValidationResult Invalid(string message)
        => new(false, message, null, null);

    private static string? DetectContent(byte[] bytes, string extension)
    {
        if (bytes.AsSpan().StartsWith("%PDF-"u8))
            return ".pdf";

        if (bytes.Length >= 8 && bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E &&
            bytes[3] == 0x47 && bytes[4] == 0x0D && bytes[5] == 0x0A && bytes[6] == 0x1A && bytes[7] == 0x0A)
            return ".png";

        if (bytes.Length >= 3 && bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF)
            return extension is ".jpg" or ".jpeg" ? extension : ".jpg";

        if (bytes.Length >= 8 && bytes.AsSpan(0, 8).SequenceEqual(new byte[] { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1 }))
        {
            try
            {
                var ascii = Encoding.Latin1.GetString(bytes);
                if (ascii.Contains("WordDocument", StringComparison.OrdinalIgnoreCase))
                    return ".doc";
                if (ascii.Contains("Workbook", StringComparison.OrdinalIgnoreCase))
                    return ".xls";
                if (ascii.Contains("Presentation", StringComparison.OrdinalIgnoreCase))
                    return ".ppt";
            }
            catch { }
        }

        if (bytes.Length >= 4 && bytes[0] == 0x50 && bytes[1] == 0x4B && bytes[2] == 0x03 && bytes[3] == 0x04)
        {
            try
            {
                using var stream = new MemoryStream(bytes, writable: false);
                using var zip = new ZipArchive(stream, ZipArchiveMode.Read);
                var names = zip.Entries.Select(e => e.FullName).ToHashSet(StringComparer.OrdinalIgnoreCase);
                if (names.Contains("word/document.xml"))
                    return ".docx";
                if (names.Contains("xl/workbook.xml"))
                    return ".xlsx";
                if (names.Contains("ppt/presentation.xml"))
                    return ".pptx";
            }
            catch { }
        }

        if (extension == ".txt" && IsPlainText(bytes))
            return ".txt";

        return null;
    }

    private static bool IsPlainText(byte[] bytes)
    {
        if (bytes.Length == 0)
            return false;

        if (bytes.AsSpan().IndexOf((byte)0) >= 0)
            return false;

        try
        {
            _ = new UTF8Encoding(false, true).GetString(bytes);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
