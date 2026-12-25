using AutoMapper;
using GymManagementSystemOnline.Entities;
using GymManagementSystemOnline.Repsoitories.Contract;
using GymManagementSystemOnline.Services.Contract;
using GymManagementSystemOnline.ViewModels.MembershipViewModels;

namespace GymManagementSystemOnline.Services
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IMapper _mapper;

        public MemberShipService(IMembershipRepository membershipRepository,IMemberRepository memberRepository,IPlanRepository planRepository,IMapper mapper)
        {
          _membershipRepository = membershipRepository;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
            _mapper = mapper;
        }



        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository.GetAllMembershipsWithPlanAndMemberAsync(ct);
            return _mapper.Map< IEnumerable<MembershipViewModel>>(memberships);

        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetAllMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);

            return _mapper.Map< IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetAllPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(p => p.IsActive == true, ct);

            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            //check Member Exist
            if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId))
                return false;


            //Check Plan exist -active
            var plan = await _planRepository.GetByIdAsync(model.PlanId, ct);

            if (plan is null || !plan.IsActive)
                return false;

            //check start Date
            if (model.StartDate.Date < DateTime.Today)
                return false;

            //Check Latest end Date => Queue Subscription Pattern

            // member = membership : 15/12/206   15/1/2027               05/01/2027  05/03/2027

            var latestEndDate = await _membershipRepository.GetLatestMembershipEndDate(model.MemberId, ct);

            if (latestEndDate.HasValue && model.StartDate < latestEndDate)
            {
                model.StartDate = latestEndDate.Value;
            }

            //Create Membership : AddAsync

            var membershipToCreate = new Membership()
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = model.StartDate,
                EndDate = model.StartDate.AddDays(plan.DurationDays)

            };


            return await _membershipRepository.AddAsync(membershipToCreate, ct) > 0;
        }

        public async Task<bool> CancelMembersShipAsync(int id, CancellationToken ct = default)
        {
            //Get Membership By Id
            var membership = await _membershipRepository.FirstOrDefaultAsync(ms => ms.Id == id && ms.EndDate > DateTime.UtcNow,true,ct);

            if (membership is null)
                return false;


            //Upcoming   => Delete(membership) 
            if (membership.StartDate > DateTime.UtcNow)
               return await _membershipRepository.DeleteAsync(membership, ct)>0;

            else
            {
                //Active => Update EndDate =DateTime.UTcNow , updatedAt , Update Method => Savchanges
                membership.EndDate = DateTime.UtcNow;
                membership.UpdatedAt = DateTime.UtcNow;

               return await _membershipRepository.UpdateAsync(ct)>0;

            }

          


        }
    }
}
