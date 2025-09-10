using HotelDashboard.Domain.Entities;

namespace HotelDashboard.Domain.Interfaces.Repositories
{
    public interface IBookingRepository : IRepository<Booking>
    {
        Task<IEnumerable<Booking>> GetByHotelIdAsync(int hotelId);
        Task<IEnumerable<Booking>> GetByGuestIdAsync(int guestId);
        Task<Booking?> GetByReferenceAsync(string bookingReference);
    }
}
