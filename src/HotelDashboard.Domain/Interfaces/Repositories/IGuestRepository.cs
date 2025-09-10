using HotelDashboard.Domain.Entities;

namespace HotelDashboard.Domain.Interfaces.Repositories
{
    public interface IGuestRepository : IRepository<Guest>
    {
        Task<Guest?> GetByEmailAsync(string email);
        Task<IEnumerable<Guest>> GetVipGuestsAsync();
    }
}
