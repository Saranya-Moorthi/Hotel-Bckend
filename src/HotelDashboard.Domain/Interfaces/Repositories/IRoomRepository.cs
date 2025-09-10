using HotelDashboard.Domain.Entities;

namespace HotelDashboard.Domain.Interfaces.Repositories
{
    public interface IRoomRepository : IRepository<Room>
    {
        Task<IEnumerable<Room>> GetAvailableRoomsAsync(int hotelId, DateTime checkIn, DateTime checkOut);
        Task<IEnumerable<Room>> GetByHotelIdAsync(int hotelId);
    }
}
