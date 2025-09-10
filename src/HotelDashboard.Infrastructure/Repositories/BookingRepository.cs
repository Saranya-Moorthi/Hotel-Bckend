using Microsoft.EntityFrameworkCore;
using HotelDashboard.Domain.Entities;
using HotelDashboard.Domain.Interfaces.Repositories;
using HotelDashboard.Infrastructure.Data;

namespace HotelDashboard.Infrastructure.Repositories
{
    public class BookingRepository : Repository<Booking>, IBookingRepository
    {
        public BookingRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Booking>> GetByHotelIdAsync(int hotelId)
        {
            return await _dbSet
                .Include(b => b.Guest)
                .Include(b => b.RoomBookings)
                .ThenInclude(rb => rb.Room)
                .Where(b => b.HotelId == hotelId && b.IsActive)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetByGuestIdAsync(int guestId)
        {
            return await _dbSet
                .Include(b => b.Hotel)
                .Include(b => b.RoomBookings)
                .ThenInclude(rb => rb.Room)
                .Where(b => b.GuestId == guestId && b.IsActive)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<Booking?> GetByReferenceAsync(string bookingReference)
        {
            return await _dbSet
                .Include(b => b.Guest)
                .Include(b => b.Hotel)
                .Include(b => b.RoomBookings)
                .ThenInclude(rb => rb.Room)
                .ThenInclude(r => r.RoomType)
                .Include(b => b.GuestServices)
                .ThenInclude(gs => gs.Service)
                .FirstOrDefaultAsync(b => b.BookingReference == bookingReference && b.IsActive);
        }
    }
}
