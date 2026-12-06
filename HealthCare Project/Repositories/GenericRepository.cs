using HealthCare_Project.Data;
using Microsoft.EntityFrameworkCore;

namespace HealthCare_Project.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly ApplicationDbContext _dbContext;
        public GenericRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<T>> GetAllAsync()
            => await _dbContext.Set<T>().ToListAsync();
        public async Task<T> GetByIdAsync(int id)
            => await _dbContext.Set<T>().FindAsync(id);
        public async Task<T> CreateAsync(T entity)
        {
            await _dbContext.Set<T>().AddAsync(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }
        public async Task<bool> UpdateAsync(T entity)
        {
            _dbContext.Set<T>().Update(entity);
            var updated = await _dbContext.SaveChangesAsync();
            return updated > 0;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity == null) return false;
            _dbContext.Set<T>().Remove(entity);
            var deleted = await _dbContext.SaveChangesAsync();
            return deleted > 0;
        }
    }
}
