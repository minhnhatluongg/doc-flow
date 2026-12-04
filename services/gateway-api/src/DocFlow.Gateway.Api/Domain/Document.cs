namespace DocFlow.Gateway.Api.Domain
{
    public sealed class Document
    {
        private Document() { }

        public Guid Id { get; private set; }
        public string OriginalFileName { get; private set; } = default!;
        public string ContentType { get; private set; } = default!;
        public long SizeBytes { get; private set; }
        public string Sha256 { get; private set; } = default!;
        public string StorageKey { get; private set; } = default!;
        public DocumentStatus Status { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset UpdatedAt { get; private set; }
        public static Document Create(
        Guid id,
        string originalFileName,
        string contentType,
        long sizeBytes,
        string sha256,
        string storageKey,
        DateTimeOffset now) => new()
        {
            Id = id,
            OriginalFileName = originalFileName,
            ContentType = contentType,
            SizeBytes = sizeBytes,
            Sha256 = sha256,
            StorageKey = storageKey,
            Status = DocumentStatus.Uploaded,
            CreatedAt = now,
            UpdatedAt = now
        };
    }
}
