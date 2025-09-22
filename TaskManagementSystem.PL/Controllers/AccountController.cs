using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using TaskManagementSystem.DAL.Models;
using TaskManagementSystem.PL.Helpers;
using TaskManagementSystem.PL.ViewModels;

namespace TaskManagementSystem.PL.Controllers
{
    public class AccountController : Controller
    {

        public AccountController(UserManager<AppUser> userManager,SignInManager<AppUser> signInManager)
        {
            UserManager = userManager;
            SignInManager = signInManager;
        }

        public UserManager<AppUser> UserManager { get; }
        public SignInManager<AppUser> SignInManager { get; }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel registerVM)
        {
            if (ModelState.IsValid)
            {
                var user = new AppUser
                {
                    Email = registerVM.Email,
                    UserName = new MailAddress(registerVM.Email).User,
                    FirstName = registerVM.FirstName,
                    LastName = registerVM.LastName,
                    IsAgree = registerVM.AgreeTerms
                };
                var result = await UserManager.CreateAsync(user,registerVM.Password);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    return View(registerVM);
                }
                return RedirectToAction(nameof(Login));
            }
            else
            {
                return View(registerVM);
            }
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginVM)
        {
            if (!ModelState.IsValid)
                return View(loginVM);
            var user = await UserManager.FindByEmailAsync(loginVM.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid Email Or Password");
                return View(loginVM);
            }
            var result = await SignInManager.PasswordSignInAsync(user, loginVM.Password,loginVM.RememberMe,false);
            if (result.Succeeded)
                return RedirectToAction(actionName: "Index", controllerName: "Home");
            else
                ModelState.AddModelError("", "Invalid email or password.");
            return View(loginVM);
        }

        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> SendEmail(ForgetPasswordViewModel forgetPasswordVM)
        {
            if (!ModelState.IsValid)
                return View(nameof(ForgetPassword));
            var user = await UserManager.FindByEmailAsync(forgetPasswordVM.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Email is Not Correct");
                return View(nameof(ForgetPassword));
            }
            var token = await UserManager.GeneratePasswordResetTokenAsync(user);
            var reseatEmailLink = Url.Action(action: "ReseatPassword", controller: "Account", new { Email = user.Email, Token = token }, Request.Scheme);
            await EmailService.SendEmailAsync(to: user.Email, subject: "Reseat Password", body: reseatEmailLink);
            return RedirectToAction(nameof(CheckYourInbox));
        }

        [HttpGet]
        public IActionResult CheckYourInbox()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ReseatPassword(string email,string token)
        {
            TempData["Email"] = email;
            TempData["Token"] = token;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ReseatPassword(ReseatPasswordViewModel reseatPasswordVM)
        {
            if (!ModelState.IsValid)
                return View(reseatPasswordVM);
            var email = TempData["Email"] as string;
            var token = TempData["Token"] as string;
            var user = await UserManager.FindByEmailAsync(email);
            var result = await UserManager.ResetPasswordAsync(user, token, reseatPasswordVM.NewPassword);
            if (result.Succeeded)
                return RedirectToAction(nameof(Login));
            else
                foreach (var e in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, e.Description);
                }
            return View(reseatPasswordVM);
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
           await SignInManager.SignOutAsync();
           return RedirectToAction(nameof(Login));
        }
    }
}
