using GymManagementSystemOnline.Contexts;
using GymManagementSystemOnline.Entities;
using GymManagementSystemOnline.Repsoitories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystemOnline.Repositories
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly GymDbContext _dbContext;

        protected readonly DbSet<TEntity> _Set;
        public GenericRepository(GymDbContext dbContext)
        {
          _dbContext = dbContext;
            _Set = _dbContext.Set<TEntity>();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _Set.Add(entity);

            return await SaveAllAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return await _Set.AnyAsync(predicate, ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _Set.Remove(entity);
            return await SaveAllAsync(ct);
        }

        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            return await (tracking ? _Set.FirstOrDefaultAsync(predicate, ct) 
                : _Set.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }



        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAllAsync(ct);
        }


        private async Task<int> SaveAllAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? expression = null, CancellationToken ct = default)
        {
            return expression is null ? await _Set.CountAsync(ct) : await _Set.CountAsync(expression, ct);
        }
    }
}
