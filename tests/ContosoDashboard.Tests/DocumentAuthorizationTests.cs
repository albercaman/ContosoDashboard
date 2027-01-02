using ContosoDashboard.Data;
using ContosoDashboard.Models;
using ContosoDashboard.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ContosoDashboard.Tests;

public sealed class DocumentAuthorizationTests
{
    [Fact]
    public async Task OwnerCanDownloadAndForeignUserCannot()
    {
        await using var harness = await DocumentHarness.CreateAsync();
        var document = await harness.CreateDocumentAsync(ownerUserId: 1);

        var ownerDownload = await harness.Service.DownloadAsync(document.DocumentId, 1);
        var foreignDownload = await harness.Service.DownloadAsync(document.DocumentId, 2);

        Assert.NotNull(ownerDownload);
        Assert.Null(foreignDownload);
        if (ownerDownload != null)
            await ownerDownload.Content.DisposeAsync();
    }

    [Fact]
    public async Task OwnerCanDeleteAndForeignUserCannot()
    {
        await using var harness = await DocumentHarness.CreateAsync();
        var document = await harness.CreateDocumentAsync(ownerUserId: 1);

        var foreignDelete = await harness.Service.DeleteAsync(document.DocumentId, 2);
        Assert.False(foreignDelete);
        Assert.NotNull(await harness.Context.Documents.FindAsync(document.DocumentId));

        var ownerDelete = await harness.Service.DeleteAsync(document.DocumentId, 1);
        Assert.True(ownerDelete);
        Assert.Null(await harness.Context.Documents.FindAsync(document.DocumentId));
    }

    [Fact]
    public async Task ListingIncludesOnlyOwnedDocuments()
    {
        await using var harness = await DocumentHarness.CreateAsync();
        await harness.CreateDocumentAsync(ownerUserId: 1);
        await harness.CreateDocumentAsync(ownerUserId: 1);
        await harness.CreateDocumentAsync(ownerUserId: 2);

        var ownerDocuments = await harness.Service.GetMyDocumentsAsync(1);

        Assert.Equal(2, ownerDocuments.Count);
        Assert.All(ownerDocuments, document => Assert.Equal(1, document.OwnerUserId));
    }

    [Fact]
    public async Task UploadAcceptsNonSeekableInputStreams()
    {
        await using var harness = await DocumentHarness.CreateAsync();
        await using var stream = new NonSeekableStream("%PDF-test".ToBytes());

        var (document, error) = await harness.Service.UploadAsync(
            stream,
            "document.pdf",
            "Document",
            DocumentCategory.PersonalFiles,
            null,
            ownerUserId: 1);

        Assert.Null(error);
        Assert.NotNull(document);
        Assert.Equal("%PDF-test".Length, document.FileSizeBytes);
    }

    private sealed class DocumentHarness : IAsyncDisposable
    {
        public ApplicationDbContext Context { get; }
        public DocumentService Service { get; }

        private DocumentHarness(ApplicationDbContext context, DocumentService service)
        {
            Context = context;
            Service = service;
        }

        public static async Task<DocumentHarness> CreateAsync()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            var context = new ApplicationDbContext(options);
            context.Users.AddRange(
                new User { UserId = 1, Email = "owner@contoso.com", DisplayName = "Owner" },
                new User { UserId = 2, Email = "foreign@contoso.com", DisplayName = "Foreign" });
            await context.SaveChangesAsync();

            var storage = new MemoryStorage();
            var service = new DocumentService(context, new FileValidator(), storage);
            return new DocumentHarness(context, service);
        }

        public async Task<Document> CreateDocumentAsync(int ownerUserId)
        {
            await using var stream = new MemoryStream("%PDF-test".ToBytes());
            var (document, error) = await Service.UploadAsync(
                stream,
                "document.pdf",
                "Document",
                DocumentCategory.PersonalFiles,
                null,
                ownerUserId);

            Assert.True(error == null, error);
            Assert.NotNull(document);
            return document!;
        }

        public ValueTask DisposeAsync()
        {
            Context.Dispose();
            return ValueTask.CompletedTask;
        }
    }

    private sealed class NonSeekableStream(byte[] content) : Stream
    {
        private readonly MemoryStream _inner = new(content, writable: false);

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override int Read(byte[] buffer, int offset, int count) => _inner.Read(buffer, offset, count);
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
            => _inner.ReadAsync(buffer, cancellationToken);
        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
            => _inner.ReadAsync(buffer, offset, count, cancellationToken);
        public override void Flush() => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _inner.Dispose();
            base.Dispose(disposing);
        }

        public override ValueTask DisposeAsync() => _inner.DisposeAsync();
    }

    private sealed class MemoryStorage : IFileStorageService
    {
        private readonly Dictionary<string, byte[]> _files = new();

        public async Task<string> SaveAsync(Stream content, string extension, CancellationToken cancellationToken = default)
        {
            var relativePath = $"{Guid.NewGuid():N}{extension}";
            await using var copy = new MemoryStream();
            content.Position = 0;
            await content.CopyToAsync(copy, cancellationToken);
            _files[relativePath] = copy.ToArray();
            return relativePath;
        }

        public Task<Stream> OpenReadAsync(string storedRelativePath, CancellationToken cancellationToken = default)
            => Task.FromResult<Stream>(new MemoryStream(_files[storedRelativePath]));

        public Task DeleteAsync(string storedRelativePath, CancellationToken cancellationToken = default)
        {
            _files.Remove(storedRelativePath);
            return Task.CompletedTask;
        }

        public Task RestoreAsync(string storedRelativePath, Stream content, CancellationToken cancellationToken = default)
        {
            var copy = new MemoryStream();
            content.Position = 0;
            content.CopyTo(copy);
            _files[storedRelativePath] = copy.ToArray();
            return Task.CompletedTask;
        }
    }
}
