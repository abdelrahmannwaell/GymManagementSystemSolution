using GymManagementSystemOnline.Entities;
using System.Linq.Expressions;

namespace GymManagementSystemOnline.Repsoitories.Contract
{
    public interface IMembershipRepository:IGenericRepository<Membership>
    {
      

        Task<IEnumerable<Membership>> GetAllMembershipsWithPlanAndMemberAsync(CancellationToken ct = default);

        Task<DateTime?> GetLatestMembershipEndDate(int memberId, CancellationToken ct = default);


    }
}
