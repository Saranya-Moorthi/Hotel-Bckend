// src/HotelDashboard.Infrastructure/HealthChecks/CpuHealthCheck.cs
using Microsoft.Extensions.Diagnostics.HealthChecks;
using HotelDashboard.Infrastructure.Services.Green;

namespace HotelDashboard.Infrastructure.HealthChecks
{
    public class CpuHealthCheck : IHealthCheck
    {
        private readonly IPerformanceCounterService _performanceCounter;

        public CpuHealthCheck(IPerformanceCounterService performanceCounter)
        {
            _performanceCounter = performanceCounter;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                var cpuUsage = await _performanceCounter.GetCpuUsageAsync();
                
                if (cpuUsage < 70)
                {
                    return HealthCheckResult.Healthy($"CPU usage: {cpuUsage:F1}%");
                }
                else if (cpuUsage < 85)
                {
                    return HealthCheckResult.Degraded($"CPU usage: {cpuUsage:F1}%");
                }
                else
                {
                    return HealthCheckResult.Unhealthy($"CPU usage: {cpuUsage:F1}%");
                }
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy("Unable to check CPU usage", ex);
            }
        }
    }
}