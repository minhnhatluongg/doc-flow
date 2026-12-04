using System.Security.Cryptography;
using DocFlow.Gateway.Api.Domain;
using DocFlow.Gateway.Api.Infrastructure.Persistence;
using DocFlow.Gateway.Api.Infrastructure.Storage;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace DocFlow.Gateway.Api.Features.Documents;

public static class DocumentEndpoints
{
    private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB

    public static IEndpointRouteBuilder MapDocumentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/documents").WithTags("Documents");

        // Pure JSON API without cookie auth -> no CSRF risk -> antiforgery not needed.
        group.MapPost("/", Upload).DisableAntiforgery();
        group.MapGet("/{id:guid}", GetById);
        group.MapGet("/{id:guid}/content", GetContent);

        return app;
    }

    private static async Task<Results<Created<DocumentResponse>, Ok<DocumentResponse>, ValidationProblem>> Upload(
        IFormFile file,
        AppDbContext db,
        IObjectStorage storage,
        TimeProvider clock,
        CancellationToken ct)
    {
        if (file.Length is 0 or > MaxFileSizeBytes)
            return Invalid($"File size must be between 1 byte and {MaxFileSizeBytes / 1024 / 1024} MB.");

        await using var stream = file.OpenReadStream();

        var detected = FileSignatures.Detect(stream);
        if (detected is null)
            return Invalid("Only PDF, PNG and JPEG files are supported.");
        var (contentType, extension) = detected.Value;

        var sha256 = Convert.ToHexStringLower(await SHA256.HashDataAsync(stream, ct));

        // Same bytes uploaded again -> return the existing document (idempotent upload).
        var existing = await db.Documents.AsNoTracking().FirstOrDefaultAsync(d => d.Sha256 == sha256, ct);
        if (existing is not null)
            return TypedResults.Ok(DocumentResponse.From(existing));

        var id = Guid.CreateVersion7();
        var now = clock.GetUtcNow();
        var key = $"{now:yyyy}/{now:MM}/{now:dd}/{id}{extension}";

        // 1) Store the file first, 2) then the metadata.
        // If step 2 fails we only leave an orphan file (harmless, can be cleaned up),
        // never a database row pointing to a file that does not exist.
        stream.Position = 0;
        await storage.UploadAsync(key, stream, contentType, ct);

        var document = Document.Create(id, Path.GetFileName(file.FileName), contentType, file.Length, sha256, key, now);
        db.Documents.Add(document);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // Race: another request saved the same file between our check above and this insert.
            // The unique index caught it -> answer exactly like the "already exists" path.
            // Our S3 object becomes an orphan: the harmless failure mode we chose on purpose.
            var winner = await db.Documents.AsNoTracking().FirstAsync(d => d.Sha256 == sha256, ct);
            return TypedResults.Ok(DocumentResponse.From(winner));
        }

        return TypedResults.Created($"/api/documents/{id}", DocumentResponse.From(document));
    }

    private static async Task<Results<Ok<DocumentResponse>, NotFound>> GetById(
        Guid id, AppDbContext db, CancellationToken ct)
    {
        var document = await db.Documents.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id, ct);
        return document is null ? TypedResults.NotFound() : TypedResults.Ok(DocumentResponse.From(document));
    }

    private static async Task<Results<FileStreamHttpResult, NotFound>> GetContent(
        Guid id, AppDbContext db, IObjectStorage storage, CancellationToken ct)
    {
        var document = await db.Documents.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id, ct);
        if (document is null)
            return TypedResults.NotFound();

        var stream = await storage.OpenReadAsync(document.StorageKey, ct);
        return TypedResults.Stream(stream, document.ContentType, document.OriginalFileName);
    }

    private static ValidationProblem Invalid(string message) =>
        TypedResults.ValidationProblem(new Dictionary<string, string[]> { ["file"] = [message] });
}