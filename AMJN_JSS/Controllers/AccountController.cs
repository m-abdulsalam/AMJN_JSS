using AMJN_JSS.Interface.Services;
using AMJN_JSS.Models.DTOs.ViewModels;
using AMJN_JSS.Models.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace AMJN_JSS.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> Register()
        {
            var jamaatsResponse = await _userService.GetJamaatsAsync();
            ViewBag.Jamaats = new SelectList(jamaatsResponse.Data, "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = new User
            {
                FullName = model.FullName,
                Email = model.Email,
                JamaatId = model.JamaatId,
                PasswordHash = model.Password,  
                Role = "Member"
            };

            var response = await _userService.RegisterAsync(user, model.Password);

            if (response.Status)
            {
                TempData["SuccessMessage"] = "Registration successful! You can now log in.";
                return RedirectToAction("Login");
            }

            ModelState.AddModelError("", response.Message);
            return View(model);
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            var response = await _userService.LoginAsync(model.Email, model.Password);

            if (response.Status && response.Data != null)
            {
                var user = response.Data;

                var claims = new List<Claim>
{
    new Claim(ClaimTypes.Name, user.FullName),
    new Claim(ClaimTypes.Email, user.Email),
    new Claim(ClaimTypes.Role, user.Role.ToString()),
    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), 
    new Claim("JamaatId", user.JamaatId.ToString())          
};

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity));

                if (user.Role.ToString() == "JamaatPresident")
                {
                    return RedirectToAction("Index", "President");
                }

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = response.Message;
            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied() => View();
    }
}