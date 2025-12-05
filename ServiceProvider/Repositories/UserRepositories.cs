using Microsoft.EntityFrameworkCore;
using ServiceProvider.Context;
using ServiceProvider.Entities;
using ServiceProvider.Interfaces;

namespace ServiceProvider.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ServiceDbContext _db;

        public UserRepository(ServiceDbContext db)
        {
            _db = db;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task AddUserAsync(User user)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }
    }
}
