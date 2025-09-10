using Microsoft.EntityFrameworkCore;
using HotelDashboard.Domain.Entities;
using HotelDashboard.Domain.Interfaces.Repositories;
using HotelDashboard.Infrastructure.Data;

namespace HotelDashboard.Infrastructure.Repositories
{
    public class RevenueRepository : Repository<RevenueRecord>, IRevenueRepository
    {
        public RevenueRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<RevenueRecord>> GetByHotelIdAsync(int hotelId, DateTime fromDate, DateTime toDate)
        {
            return await _dbSet
                .Include(r => r.Hotel)
                .Include(r => r.Booking)
                .Where(r => r.HotelId == hotelId && 
                           r.IsActive &&
                           r.RevenueDate >= fromDate && 
                           r.RevenueDate <= toDate)
                .OrderByDescending(r => r.RevenueDate)
                .ToListAsync();
        }
    }
}