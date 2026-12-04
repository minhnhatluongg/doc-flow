namespace DocFlow.Gateway.Api.Infrastructure.Storage
{
    public interface IObjectStorage
    {
        Task UploadAsync(string key, Stream content, string contentType, CancellationToken ct = default);
        Task<Stream> OpenReadAsync(string key, CancellationToken ct = default);
        Task<bool> BucketExistsAsync(CancellationToken ct = default);
        Task EnsureBucketExistsAsync(CancellationToken ct = default);
    }
}
