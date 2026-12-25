using GymManagementSystemOnline.Models;
using GymManagementSystemOnline.Services.Contract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GymManagementSystemOnline.Controllers
{
    [Authorize]  //Action filter UseAuthenication :will be activated and check that user request i having cookie with it [cookie that server genrate it]
    
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IAnalyticalService _analyticalService;

        public HomeController(ILogger<HomeController> logger,IAnalyticalService analyticalService)
        {
            _logger = logger;
            _analyticalService = analyticalService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
             
           
            return View(await _analyticalService.GetAnalyticsAsync(ct));
        }

        
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
