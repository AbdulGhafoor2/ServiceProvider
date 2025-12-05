using ServiceProvider.Entities;

namespace ServiceProvider.Interfaces
{
    public interface IPaymentRepository : IGenericRepository<PaymentRecord>
    {
        Task<PaymentRecord?> GetByGatewayIdAsync(string gatewayId);
    }

}
