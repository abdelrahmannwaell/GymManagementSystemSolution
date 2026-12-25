using GymManagementSystemOnline.Repositories;
using GymManagementSystemOnline.Repsoitories.Contract;
using GymManagementSystemOnline.Services.Contract;
using GymManagementSystemOnline.ViewModels.PlanViewModels;

namespace GymManagementSystemOnline.Services
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository,IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
           _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct:ct);


            var plansViewModels = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive

            });

            return plansViewModels;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            // Plan is null => no edit
            //Plan isInActive =>No Edit
            // Plan has active Memberships => No edit

            if (plan is null || !plan.IsActive)
                return null;
            

            // retreive Memberships has PlanId , Check EndDate>DateTime.Now

          

            if (await HasCurrentActiveMembershipAsync(id,ct))
                return null;
           

            var planToUpdate = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays
            };

            return planToUpdate;

        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            // Plan is null => no edit
            //Plan isInActive =>No Edit
            // Plan has active Memberships => No edit

            if (plan is null || !plan.IsActive)
                return false;
            

            // retreive Memberships has PlanId , Check EndDate>DateTime.Now

           

            if (await HasCurrentActiveMembershipAsync(id,ct))
                return false;


            plan.Price = UpdatedPlan.Price;
            plan.Description = UpdatedPlan.Description;
            plan.DurationDays = UpdatedPlan.DurationDays;

            plan.UpdatedAt = DateTime.Now;


            var result = await _planRepository.UpdateAsync(ct) > 0;

            return result;
        }



        public async Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(planId, ct);

            if (plan is null || (plan.IsActive && await HasCurrentActiveMembershipAsync(planId, ct)))
                return false;

            plan.IsActive = !plan.IsActive;

            plan.UpdatedAt = DateTime.Now;


            return await _planRepository.UpdateAsync(ct) > 0;



          
        }


        #region Helper Methods
        private async Task<bool> HasCurrentActiveMembershipAsync(int planId, CancellationToken ct)
        {
            var hasActiveMemberships = await _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);

            return hasActiveMemberships;

        } 
        #endregion
    }
}
