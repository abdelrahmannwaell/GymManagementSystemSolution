using GymManagementSystemOnline.ViewModels.PlanViewModels;

namespace GymManagementSystemOnline.Services.Contract
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);

        Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);

        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct = default);

        Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default);
    }
}
