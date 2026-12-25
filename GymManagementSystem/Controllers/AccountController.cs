using GymManagementSystemOnline.Entities.Identity;
using GymManagementSystemOnline.Services.Contract;
using GymManagementSystemOnline.Templates;
using GymManagementSystemOnline.ViewModels.AccountViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystemOnline.Controllers
{
  
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IMailService _mailService;

        public AccountController(UserManager<ApplicationUser>userManager,SignInManager<ApplicationUser>signInManager,IMailService mailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
           _mailService = mailService;
        }

        [HttpGet]

        public IActionResult Login() => View();


        [HttpPost]


        //  6

        public async Task<IActionResult>Login(LoginViewModel model,CancellationToken ct)
        {
            //1-Model Validation
            if (!ModelState.IsValid)
                return View(model);

            //validate on user existence
            var user = await _userManager.FindByEmailAsync(model.Email);

            if(user is not null)
            {
                //3-Check Password 
                //succeded =>generate cookie
                //password wrong : lockout mecahnism after attempts [5]
                //4-Generate Cookie
                var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, true);

                if(result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }

                if (result.IsLockedOut)  // IsLockedOut =.> filled with true if you have right email and right password but your account is locked eithin 5 minutes
                {
                    ModelState.AddModelError("", "Account Locked out Try again later");
                    return View(model);
                }
            }

            ModelState.AddModelError("", "Email or password may be invalid");
            return View(model);

           

    
        }

        [HttpPost,Authorize,ValidateAntiForgeryToken] //Compine Attrbiute

        public async Task<IActionResult>Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }


        [HttpGet]

        public IActionResult AccessDenied()
         => View();


        [HttpGet]

        public IActionResult ForgetPassword()
        {
            return View();
        }


        [HttpPost,ValidateAntiForgeryToken]

        //Https 7084 : Post/Account/ForgetPassword   :request scheme
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if(user is not null)
            {

                //HTTPGET:BaseUrl/Account/ResetPassword?email="KhaledAhmed12@gmail.com"&token=bd765421ff
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var resetLink = Url.Action("ResetPassword", "Account", new
                {
                    email = model.Email,
                    token=token
                },Request.Scheme);

                //send Email  [Not implemented Yet]

                await _mailService.SendEmail(new Email()
                {
                    To = model.Email,
                    Subject = "Reset Your Password",
                    Body = ResetPasswordTemplate.ResetPassword(user.FirstName,resetLink!)
                });
            }

            return RedirectToAction(nameof(CheckYourInbox));


            
        }

        [HttpGet]

        public IActionResult CheckYourInbox()
        {
            return View();
        }



        [HttpGet]

        public IActionResult ResetPassword(string email,string token)
        {
            if (email is null || token is null)
                return BadRequest();

            return View(new ResetPasswordViewModel() { Email=email,Token=token});
        }

        [HttpPost,ValidateAntiForgeryToken]
        public async Task<IActionResult>ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user is null)
                return RedirectToAction(nameof(Login));

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);

            if(result.Succeeded)
            {
                TempData["SuccessMessage"] = "Password Changed succesfully";
                return RedirectToAction(nameof(Login));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);


        }







    }
}
