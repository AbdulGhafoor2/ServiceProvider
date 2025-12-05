using Microsoft.EntityFrameworkCore;
using ServiceProvider.Context;
using ServiceProvider.Entities;
using ServiceProvider.Interfaces;

namespace ServiceProvider.Repositories
{
    public class PaymentRepository : GenericRepository<PaymentRecord>, IPaymentRepository
    {
        public PaymentRepository(ServiceDbContext db) : base(db) { }

        public async Task<PaymentRecord?> GetByGatewayIdAsync(string gatewayId)
        {
            return await _db.PaymentRecords.FirstOrDefaultAsync(p => p.PaymentGatewayId == gatewayId);
        }
    }

}
