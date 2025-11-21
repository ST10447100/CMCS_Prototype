using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using CMCS_Prototype.Models;

namespace CMCS_Prototype.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;        

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
            {
                var user = await _userManager.FindByNameAsync(username);
                if (user != null && await _userManager.CheckPasswordAsync(user, password))
                {
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    var roleClaim = new System.Security.Claims.Claim(ClaimTypes.Role, user.Role);
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(new ClaimsIdentity(new[] { new System.Security.Claims.Claim(ClaimTypes.Name, username), roleClaim }, CookieAuthenticationDefaults.AuthenticationScheme)));

                    // Redirect based on role
                    return user.Role switch
                    {
                        "Lecturer" => RedirectToAction("SubmitClaim", "Claims"),
                        "Coordinator" => RedirectToAction("PreApprove", "Claims"),
                        "Manager" => RedirectToAction("Approve", "Claims"),
                        _ => RedirectToAction("Index", "Home")
                    };
                }
            }
            ModelState.AddModelError("", "Invalid login attempt.");
            return View();
        }

        // NEW: Register Action
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Models.RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existingUser = await _userManager.FindByNameAsync(model.Username);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Username", "Username already exists.");
                    return View(model);
                }

                var user = new Models.User
                {
                    UserName = model.Username,
                    Email = model.Email,
                    Role = model.Role
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    TempData["SuccessMessage"] = "Registration successful! Welcome.";
                    // Redirect based on role (same as login)
                    return user.Role switch
                    {
                        "Lecturer" => RedirectToAction("SubmitClaim", "Claims"),
                        "Coordinator" => RedirectToAction("PreApprove", "Claims"),
                        "Manager" => RedirectToAction("Approve", "Claims"),
                        _ => RedirectToAction("Index", "Home")
                    };
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
}