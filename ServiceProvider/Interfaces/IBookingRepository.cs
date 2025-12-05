using ServiceProvider.Entities;

namespace ServiceProvider.Interfaces
{
    public interface IBookingRepository : IGenericRepository<Booking>
    {
        Task<IEnumerable<Booking>> GetByProviderAsync(int providerId);
        Task<IEnumerable<Booking>> GetByCustomerAsync(int customerId);
    }

}
