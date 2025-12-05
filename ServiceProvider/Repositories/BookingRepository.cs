using Microsoft.EntityFrameworkCore;
using ServiceProvider.Context;
using ServiceProvider.Entities;
using ServiceProvider.Interfaces;

namespace ServiceProvider.Repositories
{
    public class BookingRepository : GenericRepository<Booking>, IBookingRepository
    {
        public BookingRepository(ServiceDbContext db) : base(db) { }

        public async Task<IEnumerable<Booking>> GetByCustomerAsync(int customerId)
        {
            return await _db.Bookings.Include(b => b.Offer).Where(b => b.CustomerId == customerId).ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetByProviderAsync(int providerId)
        {
            return await _db.Bookings.Include(b => b.Offer).Where(b => b.ProviderId == providerId).ToListAsync();
        }
    }
}