using Microsoft.EntityFrameworkCore;
using ServiceProvider.Context;
using ServiceProvider.Entities;
using ServiceProvider.Interfaces;

namespace ServiceProvider.Repositories
{
    public class OfferRepository : GenericRepository<Offer>, IOfferRepository
    {
        public OfferRepository(ServiceDbContext db) : base(db) { }

        public async Task<IEnumerable<Offer>> SearchAsync(int? categoryId, string? city, string? q, double? lat, double? lon, bool? featured)
        {
            var query = _db.Offers.Include(o => o.Provider).Include(o => o.Category).AsQueryable();
            if (categoryId.HasValue) query = query.Where(o => o.CategoryId == categoryId.Value);
            if (!string.IsNullOrWhiteSpace(city)) query = query.Where(o => o.City.Contains(city));
            if (!string.IsNullOrWhiteSpace(q)) query = query.Where(o => o.Title.Contains(q) || o.Description.Contains(q));
            if (featured.HasValue) query = query.Where(o => o.Featured == featured.Value);

            // simple distance filter if lat/lon provided (approx)
            if (lat.HasValue && lon.HasValue)
            {
                double latVal = lat.Value, lonVal = lon.Value;
                query = query.Where(o => o.Latitude != null && o.Longitude != null
                    && (Math.Pow((o.Latitude!.Value - latVal), 2) + Math.Pow((o.Longitude!.Value - lonVal), 2)) < 1.0); // crude radius
            }
            return await query.ToListAsync();
        }

        public async Task<IEnumerable<Offer>> GetByProviderAsync(int providerId)
        {
            return await _db.Offers.Where(o => o.ProviderId == providerId).ToListAsync();
        }
    }
}
