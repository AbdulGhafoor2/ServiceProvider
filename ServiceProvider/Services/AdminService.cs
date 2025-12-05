using Microsoft.EntityFrameworkCore;
using ServiceProvider.Context;
using ServiceProvider.Entities;
using static ServiceProvider.DTO.AdminDtos;

namespace ServiceProvider.Services
{
    public class AdminService
    {
        private readonly ServiceDbContext _db;
        public AdminService(ServiceDbContext db) => _db = db;

        public async Task<AdminStatsDto> GetStatsAsync()
        {
            var totalUsers = await _db.Users.CountAsync();
            var totalProviders = await _db.Users.CountAsync(u => u.Role == UserRole.Provider);
            var totalBookings = await _db.Bookings.CountAsync();
            var revenue = await _db.PaymentRecords.Where(p => p.Success).SumAsync(p => (decimal?)p.Amount) ?? 0m;
            return new AdminStatsDto(totalUsers, totalProviders, totalBookings, revenue);
        }

        public async Task FeatureOfferAsync(int offerId, bool feature)
        {
            var o = await _db.Offers.FindAsync(offerId) ?? throw new Exception("Offer not found");
            o.Featured = feature;
            _db.Offers.Update(o);
            await _db.SaveChangesAsync();
        }
    }
}
