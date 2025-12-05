using Microsoft.EntityFrameworkCore;
using ServiceProvider.Context;
using ServiceProvider.Entities;
using ServiceProvider.Interfaces;

namespace ServiceProvider.Repositories
{
    public class RefreshTokenRepositories : IRefreshTokenRepository
    {
        private readonly ServiceDbContext _db;
        public RefreshTokenRepositories(ServiceDbContext db) => _db = db;

        public async Task AddAsync(RefreshToken token)
        {
            _db.RefreshTokens.Add(token);
            await _db.SaveChangesAsync();
        }

        public async Task<RefreshToken?> GetByTokenAsync(string token)
        {
            return await _db.RefreshTokens.Include(rt => rt.User)
                         .FirstOrDefaultAsync(rt => rt.Token == token);
        }

        public async Task UpdateAsync(RefreshToken token)
        {
            _db.RefreshTokens.Update(token);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<RefreshToken>> GetActiveTokensByUserAsync(int userId)
        {
            return await _db.RefreshTokens
                    .Where(rt => rt.UserId == userId && !rt.IsRevoked && rt.ExpiresAt > DateTime.UtcNow)
                    .ToListAsync();
        }
    }
}
