using Microsoft.EntityFrameworkCore;
using ServiceProvider.Context;
using ServiceProvider.Interfaces;

namespace ServiceProvider.Repositories
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
    {
        protected readonly ServiceDbContext _db;
        protected readonly DbSet<TEntity> _set;
        public GenericRepository(ServiceDbContext db)
        {
            _db = db;
            _set = _db.Set<TEntity>();
        }
        public virtual async Task AddAsync(TEntity entity)
        {
            _set.Add(entity);
            await _db.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(int id)
        {
            var nv = await _set.FindAsync(id);
            if (nv != null)
            {
                _set.Remove(nv);
                await _db.SaveChangesAsync();
            }
        }

        public virtual async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await _set.ToListAsync();
        }

        public virtual async Task<TEntity?> GetAsync(int id)
        {
            return await _set.FindAsync(id);
        }

        public virtual async Task UpdateAsync(TEntity entity)
        {
            _set.Update(entity);
            await _db.SaveChangesAsync();
        }
    }

}
