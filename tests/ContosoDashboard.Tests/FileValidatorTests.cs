using System.Text;
using ContosoDashboard.Services;
using Xunit;

namespace ContosoDashboard.Tests;

public sealed class FileValidatorTests
{
    [Fact]
    public async Task RejectsFilesAbove25MiB()
    {
        var validator = new FileValidator();
        await using var stream = new MemoryStream(new byte[IFileValidator.MaximumFileSizeBytes + 1]);

        var result = await validator.ValidateAsync(stream, "large.pdf");

        Assert.False(result.IsValid);
        Assert.Contains("25 MiB", result.ErrorMessage);
    }

    [Theory]
    [InlineData("document.exe")]
    [InlineData("archive.zip")]
    public async Task RejectsDisallowedExtensions(string fileName)
    {
        var validator = new FileValidator();
        await using var stream = new MemoryStream("%PDF-test".ToBytes());

        var result = await validator.ValidateAsync(stream, fileName);

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task RejectsExtensionContentMismatch()
    {
        var validator = new FileValidator();
        await using var stream = new MemoryStream("%PDF-test".ToBytes());

        var result = await validator.ValidateAsync(stream, "document.png");

        Assert.False(result.IsValid);
        Assert.Contains("no coincide", result.ErrorMessage);
    }

    [Fact]
    public async Task AcceptsValidPdfAt25MiBLimit()
    {
        var validator = new FileValidator();
        var bytes = new byte[IFileValidator.MaximumFileSizeBytes];
        "%PDF-".ToBytes().CopyTo(bytes, 0);
        await using var stream = new MemoryStream(bytes);

        var result = await validator.ValidateAsync(stream, "document.pdf");

        Assert.True(result.IsValid);
        Assert.Equal(".pdf", result.Extension);
    }
}

internal static class ByteTestExtensions
{
    public static byte[] ToBytes(this string value) => Encoding.UTF8.GetBytes(value);
}
