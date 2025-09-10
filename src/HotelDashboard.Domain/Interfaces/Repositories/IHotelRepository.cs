using HotelDashboard.Domain.Entities;

namespace HotelDashboard.Domain.Interfaces.Repositories
{
    public interface IHotelRepository : IRepository<Hotel>
    {
        Task<Hotel?> GetWithRoomsAsync(int hotelId);
        Task<Hotel?> GetWithBookingsAsync(int hotelId);
        Task<IEnumerable<Hotel>> GetActiveHotelsAsync();
    }
}
