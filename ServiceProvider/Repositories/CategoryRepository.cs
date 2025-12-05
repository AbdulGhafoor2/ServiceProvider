using Microsoft.EntityFrameworkCore;
using ServiceProvider.Context;
using ServiceProvider.Entities;
using ServiceProvider.Interfaces;

namespace ServiceProvider.Repositories
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(ServiceDbContext db) : base(db) { }

        public async Task<Category?> GetByNameAsync(string name)
        {
            return await _db.Categories.FirstOrDefaultAsync(c => c.Name == name);
        }
    }
}
