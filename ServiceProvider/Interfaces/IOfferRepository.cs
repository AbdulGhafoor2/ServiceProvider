using ServiceProvider.Entities;

namespace ServiceProvider.Interfaces
{
    public interface IOfferRepository : IGenericRepository<Offer>
    {
        Task<IEnumerable<Offer>> SearchAsync(int? categoryId, string? city, string? q, double? lat, double? lon, bool? featured);
        Task<IEnumerable<Offer>> GetByProviderAsync(int providerId);
    }

}
