using ServiceProvider.Entities;

namespace ServiceProvider.Interfaces
{
    public interface IReviewRepository : IGenericRepository<Review>
    {
        Task<IEnumerable<Review>> GetByProviderAsync(int providerId);
    }

}
