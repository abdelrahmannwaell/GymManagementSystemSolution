using GymManagementSystemOnline.Services.Contract;
using GymManagementSystemOnline.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystemOnline.Controllers
{
    [Authorize(Roles ="SuperAdmin")]  //Action filter UseAuthenication :will be activated and check that user request i having cookie with it [cookie that server genrate it]

    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttachementService _attachementService;

        public MemberController(IMemberService memberService,IAttachementService attachementService)
        {
           _memberService = memberService;
            _attachementService = attachementService;
        }


        #region Index & Details
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        [HttpGet]

        public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct)
        {
            var memberDetailsToReturn = await _memberService.GetMemberDetailsAsync(id, ct);

            if (memberDetailsToReturn is null)
            {
                TempData["ErrorMessage"] = "Member Not found";
                return RedirectToAction(nameof(Index));
            }

            return View(memberDetailsToReturn);
        }
        #endregion


        #region Create
        [HttpGet]

        //Member/Create
        public IActionResult Create() => View();


        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _memberService.CreateMemberAsync(model, ct);

            if (!result)
            {
                ModelState.AddModelError("", "Cannot Create Member");

                return View(model);
            }

            TempData["SuccessMessage"] = "Member Created Succesfully";
            return RedirectToAction(nameof(Index));

        }
        #endregion

        #region Edit

        [HttpGet]

        public async Task<IActionResult> Edit([FromRoute] int id,CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdate(id, ct);

            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit([FromRoute]int id,UpdateMemberViewModel model,CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _memberService.UpdateMemberAsync(id, model, ct);

            if(!result)
            {
                ModelState.AddModelError("", "Member Cannot be edited");

                return View(model);
            }

            TempData["SuccessMessage"] = "Member Edited Succesfully";

            return RedirectToAction(nameof(Index));
        }
        #endregion


        [HttpGet]

        public async Task<IActionResult>Delete([FromRoute]int id,CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);

            if(member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]

        public async Task<IActionResult> DeleteConfirmed([FromRoute]int id,CancellationToken ct)
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);

            if (!result)
                TempData["ErrorMessage"] = "Failed to Delete Member";
            else
                TempData["SuccessMessage"] = "Succesfully Deleted Member";

          return  RedirectToAction(nameof(Index));
        }



        [HttpGet]

        public async Task<IActionResult>Picture(int id,CancellationToken ct)
        {
            var photo = await _memberService.GetMemberPhotoAsync(id, ct);

            if (string.IsNullOrEmpty(photo))
                return NotFound();

            var file =  _attachementService.GetFile(photo, "MemberPhotos");

            if (file is null)
                return NotFound();

            return File(file.Value.stream, file.Value.contentType);
        }


        


    }
}
