namespace HotelDashboard.Infrastructure.Services.Green
{
    public interface IResourceMonitoringService
    {
        Task StartMonitoringAsync(CancellationToken cancellationToken = default);
        Task StopMonitoringAsync();
        Task<bool> IsSystemOverloadedAsync();
        Task<ResourceUsageReport> GetResourceReportAsync();
    }

    public class ResourceUsageReport
    {
        public double CpuUsage { get; set; }
        public double MemoryUsage { get; set; }
        public long DiskUsage { get; set; }
        public int ActiveConnections { get; set; }
        public bool IsOverloaded { get; set; }
        public DateTime Timestamp { get; set; }
        public List<string> Recommendations { get; set; } = new();
    }
}
