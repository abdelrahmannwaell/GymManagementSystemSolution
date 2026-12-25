using GymManagementSystemOnline.ViewModels.MembershipViewModels;
using GymManagementSystemOnline.ViewModels.PlanViewModels;

namespace GymManagementSystemOnline.Services.Contract
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default);

        Task<IEnumerable<PlanSelectListViewModel>> GetAllPlansForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetAllMembersForDropDownAsync(CancellationToken ct = default);

        Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default);

        Task<bool> CancelMembersShipAsync(int id, CancellationToken ct = default);
    }
}
