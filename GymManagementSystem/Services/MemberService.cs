using AutoMapper;
using GymManagementSystemOnline.Entities;
using GymManagementSystemOnline.Repsoitories.Contract;
using GymManagementSystemOnline.Services.Contract;
using GymManagementSystemOnline.ViewModels.MemberViewModels;

namespace GymManagementSystemOnline.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IAttachementService _attachementService;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membershipRepository;

        public MemberService(IMemberRepository memberRepository,IAttachementService attachementService,IMapper mapper,IMembershipRepository membershipRepository)
        {
           _memberRepository = memberRepository;
           _attachementService = attachementService;
            _mapper = mapper;
           _membershipRepository = membershipRepository;
        }



        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map< IEnumerable<MemberViewModel>>(members);

        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberWithUpcomingOrCurrentMembershipByIdAsync(id,now, ct);

            if (member is null)
                return null;
             

            return _mapper.Map<MemberDetailsViewModel>(member);
        }


        private const string PhotosFolder = "MemberPhotos";
        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            //Member Must Be Old Enough  >16 yrs
                         
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);
            //Phone,Email not exist before in db

            if (!isOldEnough)
                return false;

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email))
                return false;

            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone))
                return false;

            await using var photoInputStream = model.PhotoFile.OpenReadStream();

            var photo = await _attachementService.UploadAsync(photoInputStream, model.PhotoFile.FileName, PhotosFolder, ct);

            if (string.IsNullOrEmpty(photo))
                return false;


            var member = _mapper.Map< Member>(model);  //detached
            member.Photo = photo;

            var result = await _memberRepository.AddAsync(member, ct)>0; // >0


            if (!result && member.Photo is not null)
                _attachementService.Delete(member.Photo, PhotosFolder);

            return result;

           
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdate(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id);

            return member is null?null: _mapper.Map< UpdateMemberViewModel>(member);

        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, tracking: true, ct);  //unmodified

            if (member is null)
                return false;

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email&&m.Id!=id))  //check if someone changed his mail to another email existed but if you changed in anythin else you must pass because you are owner [Member Id==id]
                return false;

            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone&&m.Id!=id))  //check if someone changed his phone to another phone existed but if you changed in anythin else you must pass because you are owner [Member Id==id]
                return false;


            _mapper.Map(model, member);  //map overload(src,dest)  copy src value into destination object with creating any new object

            //member => modified/Changed
            member.UpdatedAt = DateTime.UtcNow;

            var result = await _memberRepository.UpdateAsync(ct);

            return result > 0;



        }

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, true, ct);  //unchanged

            if (member is null)
                return false;

            //Has active or Upcoming Membership

            if (await _membershipRepository.AnyAsync(ms => ms.MemberId == id && ms.EndDate > DateTime.Now, ct))
                return false;



            var result = await _memberRepository.DeleteAsync(member, ct)>0;


            if (result && member.Photo is not null)
                _attachementService.Delete(member.Photo, PhotosFolder);

            return result;



            


        }

        public async Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await _memberRepository.GetPhotoAsync(memberId, ct);
        }
    }
}
