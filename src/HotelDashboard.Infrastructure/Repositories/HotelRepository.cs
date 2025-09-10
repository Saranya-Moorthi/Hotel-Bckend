using Microsoft.EntityFrameworkCore;
using HotelDashboard.Domain.Entities;
using HotelDashboard.Domain.Interfaces.Repositories;
using HotelDashboard.Infrastructure.Data;

namespace HotelDashboard.Infrastructure.Repositories
{
    public class HotelRepository : Repository<Hotel>, IHotelRepository
    {
        public HotelRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Hotel?> GetWithRoomsAsync(int hotelId)
        {
            return await _dbSet
                .Include(h => h.Rooms)
                .FirstOrDefaultAsync(h => h.Id == hotelId && h.IsActive);
        }

        public async Task<Hotel?> GetWithBookingsAsync(int hotelId)
        {
            return await _dbSet
                .Include(h => h.Bookings)
                .FirstOrDefaultAsync(h => h.Id == hotelId && h.IsActive);
        }

        public async Task<IEnumerable<Hotel>> GetActiveHotelsAsync()
        {
            return await _dbSet
                .Where(h => h.IsActive)
                .OrderBy(h => h.Name)
                .ToListAsync();
        }
    }
}
