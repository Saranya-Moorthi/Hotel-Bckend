namespace HotelDashboard.Infrastructure.Services.Green
{
    public interface IPerformanceCounterService
    {
        Task<double> GetCpuUsageAsync();
        Task<double> GetMemoryUsageAsync();
        Task<long> GetDiskUsageAsync();
        Task<int> GetActiveConnectionsAsync();
        Task<Dictionary<string, object>> GetSystemMetricsAsync();
    }
}