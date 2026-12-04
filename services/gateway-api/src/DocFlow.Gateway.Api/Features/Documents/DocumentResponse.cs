using DocFlow.Gateway.Api.Domain;

namespace DocFlow.Gateway.Api.Features.Documents
{
    public sealed record DocumentResponse(
    Guid Id,
    string FileName,
    string ContentType,
    long SizeBytes,
    string Status,
    DateTimeOffset CreatedAt)
    {
        public static DocumentResponse From(Document d) =>
            new(d.Id, d.OriginalFileName, d.ContentType, d.SizeBytes, d.Status.ToString(), d.CreatedAt);
    }
}
