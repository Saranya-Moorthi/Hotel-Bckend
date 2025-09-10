using HotelDashboard.Domain.Entities;

namespace HotelDashboard.Domain.Interfaces.Repositories
{
    public interface IRevenueRepository : IRepository<RevenueRecord>
    {
        Task<IEnumerable<RevenueRecord>> GetByHotelIdAsync(int hotelId, DateTime fromDate, DateTime toDate);
    }
}
