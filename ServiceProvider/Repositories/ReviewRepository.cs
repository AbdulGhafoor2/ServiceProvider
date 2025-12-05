using Microsoft.EntityFrameworkCore;
using ServiceProvider.Context;
using ServiceProvider.Entities;
using ServiceProvider.Interfaces;

namespace ServiceProvider.Repositories
{
    public class ReviewRepository : GenericRepository<Review>, IReviewRepository
    {
        public ReviewRepository(ServiceDbContext db) : base(db) { }

        public async Task<IEnumerable<Review>> GetByProviderAsync(int providerId)
        {
            return await _db.Reviews.Include(r => r.Customer).Where(r => r.ProviderId == providerId).ToListAsync();
        }
    }
}
