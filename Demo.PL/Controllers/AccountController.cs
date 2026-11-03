using Demo.DAL.Models;
using Demo.PL.Controllers.Helpers;
using Demo.PL.ViewModels;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace Demo.PL.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;



        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public SignInManager<ApplicationUser> SignInManager { get; }
        #region Register 

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if(ModelState.IsValid) //server side validation 
            {
                var user = new ApplicationUser()
                {
                    FName = model.FName,
                    LName = model.LName,
                    UserName = model.Email.Split("@")[0],
                    Email = model.Email,
                    IsAgree = model.IsAgree,
                };

                var result = await _userManager.CreateAsync(user , model.Password);

                if (result.Succeeded)
                {
                    return RedirectToAction(nameof(Login));
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }

        #endregion

        #region Login
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if(ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
               


                if (user is not null)
                {
                    var flag = await _userManager.CheckPasswordAsync(user , model.Password);
                    if(flag)
                    {
                        await _signInManager.PasswordSignInAsync(user, model.Password, false, false);

                        return RedirectToAction("Index" , "Home");
                    }
                    ModelState.AddModelError("", "Invalid Password");
                }
                
                ModelState.AddModelError("", "Or Email is not Existed");
            }
            return View();
        }
        #endregion

        #region signout

        public new async Task<IActionResult> SignOut()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction(nameof(Login));
        }

        #endregion

        #region Forget Password

        public IActionResult ForgetPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SendEmail(ForgetPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);

                if (user is not null)
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                    var link = Url.Action(
                        "ResetPassword",
                        "Account", 
                        new 
                        {
                            email = user.Email , 
                            token = token
                        },
                        Request.Scheme);

                    var email = new Email
                    {
                        Subject = "Reset Password",
                        To = model.Email,
                        Body = $@"
                        Hello,
                         
                        Please click the following link:
                         
                        {link}
                         
                        Thank you."

                    };
                    EmailSettings.SendEmail(email);
                    return RedirectToAction(nameof(CheckYourInbox));


                }
                ModelState.AddModelError("", "Emial is not Existed");
            }
            return View(model);
        }

        public IActionResult CheckYourInbox()
        {
            return View();

            
        }
        #endregion

        #region Reset Password

        public IActionResult ResetPassword(string email, string token)
        {
            TempData["email"] = email;
            TempData["token"] = token;
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            string email = (string) TempData["email"];
            string token = (string) TempData["token"];

            var user = await _userManager.FindByNameAsync(email);

            if(user is not null)
            {
                var result = await _userManager.ResetPasswordAsync(user, token, model.ConfirmPassword);

                if(result.Succeeded)
                {
                    return RedirectToAction(nameof(Login));
                }
                else
                {
                    foreach(var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }

            }

            return View();

        }


        #endregion
    }
}
