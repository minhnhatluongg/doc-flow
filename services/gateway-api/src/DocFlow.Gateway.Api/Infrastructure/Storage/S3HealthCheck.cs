using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace DocFlow.Gateway.Api.Infrastructure.Storage;

public sealed class S3HealthCheck(IObjectStorage storage) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken ct = default)
    {
        try
        {
            return await storage.BucketExistsAsync(ct)
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy("Bucket not found.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("S3 is unreachable.", ex);
        }
    }
}