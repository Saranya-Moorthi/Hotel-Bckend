using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace HotelDashboard.Infrastructure.HealthChecks
{
    public class MemoryHealthCheck : IHealthCheck
    {
        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                var memoryUsed = GC.GetTotalMemory(false);
                var memoryUsedMB = memoryUsed / 1024 / 1024;
                
                if (memoryUsedMB < 500) // Less than 500MB
                {
                    return await Task.FromResult(HealthCheckResult.Healthy($"Memory usage: {memoryUsedMB}MB"));
                }
                else if (memoryUsedMB < 1000) // 500MB - 1GB
                {
                    return await Task.FromResult(HealthCheckResult.Degraded($"Memory usage: {memoryUsedMB}MB"));
                }
                else
                {
                    return await Task.FromResult(HealthCheckResult.Unhealthy($"Memory usage: {memoryUsedMB}MB"));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(HealthCheckResult.Unhealthy("Unable to check memory usage", ex));
            }
        }
    }
}