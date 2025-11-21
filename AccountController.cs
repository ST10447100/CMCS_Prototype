csharp CMCS_Prototype\Controllers\AccountController.cs
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using CMCS_Prototype.Models;
using CMCS_Prototype.Services;

namespace CMCS_Prototype.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Username and password are required.");
                return View();
            }

            var user = await _userService.ValidateCredentialsAsync(username, password);
            if (user == null)
            {
                ModelState.AddModelError("", "Invalid login attempt.");
                return View();
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.UserName ?? username),
                new Claim(ClaimTypes.Role, user.Role ?? string.Empty)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return user.Role switch
            {
                "Lecturer" => RedirectToAction("SubmitClaim", "Claims"),
                "Coordinator" => RedirectToAction("PreApprove", "Claims"),
                "Manager" => RedirectToAction("Approve", "Claims"),
                _ => RedirectToAction("Index", "Home")
            };
        }

        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var existing = await _userService.FindByNameAsync(model.Username);
            if (existing != null)
            {
                ModelState.AddModelError("Username", "Username already exists.");
                return View(model);
            }

            var user = new User
            {
                UserName = model.Username,
                Email = model.Email,
                Role = model.Role
            };

            var created = await _userService.CreateUserAsync(user, model.Password);
            if (!created)
            {
                ModelState.AddModelError("", "Could not create user.");
                return View(model);
            }

            // Sign-in after registration
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role ?? string.Empty)
            };
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));

            return user.Role switch
            {
                "Lecturer" => RedirectToAction("SubmitClaim", "Claims"),
                "Coordinator" => RedirectToAction("PreApprove", "Claims"),
                "Manager" => RedirectToAction("Approve", "Claims"),
                _ => RedirectToAction("Index", "Home")
            };
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied() => View();
    }
}