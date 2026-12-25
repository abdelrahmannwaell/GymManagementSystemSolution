using GymManagementSystemOnline.Contexts;
using GymManagementSystemOnline.Entities;
using GymManagementSystemOnline.Repsoitories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystemOnline.Repositories
{
    public class MemberRepository : GenericRepository<Member>,IMemberRepository
    {
      

        public MemberRepository(GymDbContext dbContext):base(dbContext)
        {
           
        }

        public async Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await _dbContext.Members
                .AsNoTracking().Where(m => m.Id == memberId)
                .Select(m => m.Photo)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<Member?> GetMemberWithUpcomingOrCurrentMembershipByIdAsync(int id,DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                .Include(m => m.MemberSubscriptions
                 .Where(ms => ms.EndDate > now)  //Upcoming ,Active
                 .OrderBy(ms => ms.StartDate)
                 .Take(1))
                .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(ms => ms.Id == id);
        }




    }
}
