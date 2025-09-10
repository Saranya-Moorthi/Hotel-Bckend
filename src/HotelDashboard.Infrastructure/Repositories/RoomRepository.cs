using Microsoft.EntityFrameworkCore;
using HotelDashboard.Domain.Entities;
using HotelDashboard.Domain.Interfaces.Repositories;
using HotelDashboard.Infrastructure.Data;
using HotelDashboard.Domain.Enums;

namespace HotelDashboard.Infrastructure.Repositories
{
    public class RoomRepository : Repository<Room>, IRoomRepository
    {
        public RoomRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Room>> GetAvailableRoomsAsync(int hotelId, DateTime checkIn, DateTime checkOut)
        {
            return await _dbSet
                .Include(r => r.RoomType)
                .Where(r => r.HotelId == hotelId && 
                           r.IsActive && 
                           r.Status == RoomStatus.Available &&
                           !r.RoomBookings.Any(rb => 
                               rb.IsActive &&
                               rb.Booking.Status != BookingStatus.Cancelled &&
                               rb.CheckInDate < checkOut &&
                               rb.CheckOutDate > checkIn))
                .OrderBy(r => r.RoomNumber)
                .ToListAsync();
        }

        public async Task<IEnumerable<Room>> GetByHotelIdAsync(int hotelId)
        {
            return await _dbSet
                .Include(r => r.RoomType)
                .Where(r => r.HotelId == hotelId && r.IsActive)
                .OrderBy(r => r.RoomNumber)
                .ToListAsync();
        }
    }
}

