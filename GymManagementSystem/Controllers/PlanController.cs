using GymManagementSystemOnline.Contexts;
using GymManagementSystemOnline.Entities;
using GymManagementSystemOnline.Repositories;
using GymManagementSystemOnline.Repsoitories.Contract;
using GymManagementSystemOnline.Services.Contract;
using GymManagementSystemOnline.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymManagementSystemOnline.Controllers
{
    [Authorize]  //Action filter UseAuthenication :will be activated and check that user request i having cookie with it [cookie that server genrate it]

    public class PlanController : Controller
    {

        #region Old ways [Before DI]

        // private GymDbContext dbContext = new GymDbContext(); // Resolved By DI

        // private PlanRepository planRepository = new PlanRepository();

        //private IPlanRepository planRepository = new PlanRepository(); 
        #endregion



        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)  // object
        {
            _planService = planService;
        }


        public async Task<IActionResult> Index(CancellationToken ct)
        {
            //var plans = await dbContext.Plans.ToListAsync();

            var plansViewModels = await _planService.GetAllPlansAsync(ct);


            return View(plansViewModels);
        }


        #region ViewData-ViewBag

        //Send extra data between Controller and View
        // use Same storage

        // ViewData[x]=10
        //ViewBag.X=20

        //Both available in same http request [No redirection will not survive]


        // Send data from Controller to View
        //Send data from View to Layout
        // Send data from View to partial view


        //View Data 
        //ViewData Dictionry [Key]=value;
        //Required to retreive value inside key sometimes i need explicit casting


        //Viewbag
        //Dynamic Resolver at run time
        //No explicit casting needed 
        #endregion


        #region Temp Data

        //Transfer Extra Infromation from Controller to View
        // But if theere is a redirection [ TempData will live] with its value
        // Stored in Cookie / Session

        //Send success message / Error Message

        // TempData[key]=value
        //Redirect To another request


        //Once is read by View : Data erased [key-value]

        //.Peek () read key-value with removing it -
        //Keep key-value is kept to the next request [once happen key-value erased]


        #endregion


        [HttpGet]

        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var planToUpdate = await _planService.GetPlanToUpdateAsync(id, ct);

            if(planToUpdate is null)
            {
                TempData["ErrorMessage"] = "This Plan Cannot be Updated";
                return RedirectToAction(nameof(Index));
            }


            return View(planToUpdate);


        }


        [ValidateAntiForgeryToken]  // Attrbiute:Action Filter
        [HttpPost]

        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct)
        {

            //ModelState:
            //Has IsValid => vilaote only or more validations=>false
            //Has IsValid=> true

            if(!ModelState.IsValid)
            {
                
                return View(UpdatedPlan);
            }


            var result = await _planService.UpdatePlanAsync(id, UpdatedPlan, ct);

            if(result)
            {
                TempData["SuccessMessage"] = "Plan Updated Succesfully";
               
               return RedirectToAction(nameof(Index));
            }

            else
            {

                ModelState.AddModelError("", "Plan Cannot be Updated Succesfully");
                return View(UpdatedPlan);
            }





        }



        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id,CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id);

            if (result)
            
                TempData["SuccessMessage"] = "Plan Activity Changed";
      

            else
            
                TempData["ErrorMessage"] = "Failed to change activity of plan";

                 return RedirectToAction(nameof(Index));

        }






        //baseUrl/Plan/IndexTest
        public IActionResult IndexTest()
        {
            return View();  //return View with same action Name : Views/Plan/IndexTest.cshtml

            //return View("Test"); //return View with  Name is test : Views / Plan / Test.cshtml

            //return View(new Member() { Id=10})

           // return View("Test", new Member() { Id = 10 });
        }

    }
}
