using GymManagementSystemOnline.Contexts;
using GymManagementSystemOnline.Entities;
using GymManagementSystemOnline.Repsoitories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystemOnline.Repositories
{
    public class MembershipRepository : GenericRepository<Membership>,IMembershipRepository
    {


        public MembershipRepository(GymDbContext dbContext):base(dbContext)
        {
            
        }


        public async Task<IEnumerable<Membership>> GetAllMembershipsWithPlanAndMemberAsync(CancellationToken ct = default)
        {
            return await _dbContext.Memberships
                 .Include(ms => ms.Member)
                 .Include(ms => ms.Plan)
                 .OrderBy(ms=>ms.StartDate)
                 .ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestMembershipEndDate(int memberId, CancellationToken ct = default)
        {
            return await _dbContext.Memberships
                .Where(ms => ms.MemberId == memberId && ms.EndDate > DateTime.Now)
                .MaxAsync(ms =>(DateTime?) ms.EndDate);
        }
    }
}
