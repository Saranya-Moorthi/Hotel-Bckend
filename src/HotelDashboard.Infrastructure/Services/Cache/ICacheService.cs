namespace HotelDashboard.Infrastructure.Services.Cache
{
    public interface ICacheService
    {
        Task<T?> GetAsync<T>(string key) where T : class;
        Task SetAsync<T>(string key, T value, TimeSpan? expiration = null) where T : class;
        Task RemoveAsync(string key);
        Task ClearAllAsync();
        Task<bool> ExistsAsync(string key);
    }
}