using GymManagementSystemOnline.Contexts;
using GymManagementSystemOnline.Entities;
using GymManagementSystemOnline.Repsoitories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystemOnline.Repositories
{

    //Singleton
    public class PlanRepository:IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        // private GymDbContext dbContext = new GymDbContext();

        public PlanRepository(GymDbContext dbContext)
        {
           _dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan,bool>>?expression=default,CancellationToken ct=default)
        {

            IQueryable<Plan> query = _dbContext.Plans.AsNoTracking();   

            if(expression is not null)
            {
                query = query.Where(expression);  //select * from Plans where P.IsActive==tru
            }
            var plans = await query.ToListAsync(ct);  // // select * from Plans

            return plans;
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id], ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct)
        {

            try
            {
                return await _dbContext.SaveChangesAsync();
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;

            }





        }
    }
}
