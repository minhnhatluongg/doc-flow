using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Util;
using Microsoft.Extensions.Options;

namespace DocFlow.Gateway.Api.Infrastructure.Storage;

public sealed class S3ObjectStorage(IAmazonS3 s3, IOptions<S3Options> options) : IObjectStorage
{
    private readonly string _bucket = options.Value.BucketName;

    public async Task UploadAsync(string key, Stream content, string contentType, CancellationToken ct = default)
    {
        var request = new PutObjectRequest
        {
            BucketName = _bucket,
            Key = key,
            InputStream = content,
            ContentType = contentType,
            AutoCloseStream = false
        };
        await s3.PutObjectAsync(request, ct);
    }

    public async Task<Stream> OpenReadAsync(string key, CancellationToken ct = default)
    {
        var response = await s3.GetObjectAsync(_bucket, key, ct);
        return response.ResponseStream;
    }

    public Task<bool> BucketExistsAsync(CancellationToken ct = default)
        => AmazonS3Util.DoesS3BucketExistV2Async(s3, _bucket);

    public async Task EnsureBucketExistsAsync(CancellationToken ct = default)
    {
        if (!await BucketExistsAsync(ct))
            await s3.PutBucketAsync(new PutBucketRequest { BucketName = _bucket }, ct);
    }
}