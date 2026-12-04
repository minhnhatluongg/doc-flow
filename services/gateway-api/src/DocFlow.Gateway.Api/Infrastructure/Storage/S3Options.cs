using System.ComponentModel.DataAnnotations;

namespace DocFlow.Gateway.Api.Infrastructure.Storage
{
    public sealed class S3Options
    {
        public const string SectionName = "S3";

        [Required, Url] public string ServiceUrl { get; init; } = default!;
        [Required] public string AccessKey { get; init; } = default!;
        [Required] public string SecretKey { get; init; } = default!;
        [Required] public string BucketName { get; init; } = default!;
        public string Region { get; init; } = "us-east-1";
    }
}
