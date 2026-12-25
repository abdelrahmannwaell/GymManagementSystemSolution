using GymManagementSystemOnline.Services.Contract;
using GymManagementSystemOnline.ViewModels.MembershipViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystemOnline.Controllers
{
    [Authorize]  //Action filter UseAuthenication :will be activated and check that user request i having cookie with it [cookie that server genrate it]

    public class MembershipController : Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MembershipController(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }


        [HttpGet]

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _memberShipService.GetAllMembershipAsync(ct);
            return View(memberships);
        }


        [HttpGet]

        public async Task<IActionResult> Create(int?memberId,CancellationToken ct)
        {
            await PopulateDropDownsAsync(ct);
            return View(new CreateMembershipViewModel() { MemberId=memberId??0,StartDate =DateTime.Now});
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model,CancellationToken ct)
        {
            //Model Validation
            if (!ModelState.IsValid)
            {
                await PopulateDropDownsAsync(ct);
                return View(model);
            }

            
            //Call service

            var result = await _memberShipService.CreateMembershipAsync(model, ct);

            //take decesion [result validation]
            if(!result)
            {
                ModelState.AddModelError("", "Membership Cannot be created");
                await PopulateDropDownsAsync(ct);
                return View(model);
            }

            TempData["SuccessMessage"] = "Membership Created Succesfully";
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id,CancellationToken ct)
        {
            // Call service
            var result = await _memberShipService.CancelMembersShipAsync(id, ct);
            //Result Validation
            if (!result)
                TempData["ErrorMessage"] = "Membership failed to cancel or delete";
            else
                TempData["SuccessMessage"] = "Membership succesfully canclled";

            return RedirectToAction(nameof(Index));
        }
        private async Task PopulateDropDownsAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await _memberShipService.GetAllPlansForDropDownAsync(ct), "Id", "Name");
            ViewBag.Members = new SelectList(await _memberShipService.GetAllMembersForDropDownAsync(ct), "Id", "Name");
        }
    }
}
