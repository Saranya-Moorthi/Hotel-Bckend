using Microsoft.EntityFrameworkCore;
using HotelDashboard.Domain.Entities;
using HotelDashboard.Domain.Interfaces.Repositories;
using HotelDashboard.Infrastructure.Data;
using HotelDashboard.Domain.Enums;

namespace HotelDashboard.Infrastructure.Repositories
{
    public class GuestRepository : Repository<Guest>, IGuestRepository
    {
        public GuestRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Guest?> GetByEmailAsync(string email)
        {
            return await _dbSet
                .Include(g => g.Bookings)
                .FirstOrDefaultAsync(g => g.Email == email.ToLowerInvariant() && g.IsActive);
        }

        public async Task<IEnumerable<Guest>> GetVipGuestsAsync()
        {
            return await _dbSet
                .Where(g => g.IsActive && g.LoyaltyLevel >= LoyaltyLevel.Gold)
                .OrderByDescending(g => g.TotalStays)
                .ToListAsync();
        }
    }
}