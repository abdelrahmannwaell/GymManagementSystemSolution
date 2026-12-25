using GymManagementSystemOnline.Contexts;
using GymManagementSystemOnline.Entities;
using GymManagementSystemOnline.Repsoitories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystemOnline.Repositories
{
    public class SessionRepository:GenericRepository<Session>,ISessionRepository
    {

        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
            
        }

        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(Expression<Func<Session, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<Session> query = _dbContext.Sessions.AsNoTracking().Include(s => s.Trainer);

            if (predicate is not null) query = query.Where(predicate);

            return await query.OrderByDescending(s => s.StartDate).ToListAsync(ct);
        }

        public Task<Session?> GetSessionWithTrainerAsync(int sessionId, CancellationToken ct = default)
            => _dbContext.Sessions.AsNoTracking()
                  .Include(s => s.Trainer)
                  .FirstOrDefaultAsync(s => s.Id == sessionId, ct);
    }
}
