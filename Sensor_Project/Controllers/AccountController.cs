using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;     // Required for claims
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Sensor_Project.Data;        // Database
using Sensor_Project.Models;      // Models (User, LoginViewModel)

namespace Sensor_Project.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // Login Page
        [HttpGet]
        public IActionResult Login()
        {
            // If the user is already logged in, redirect them directly to the homepage
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // --- LOGIN PROCEDURE (POST) ---
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            // ViewModel validation (Left blank?)
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Search for the user in the database
            var user = _context.Users.FirstOrDefault(u => u.Username == model.Username && u.Password == model.Password);

            if (user != null)
            {
                // Prepare identity card information (Claims)
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Username ?? ""),
                    new Claim(ClaimTypes.Role, user.Role.ToString()), // Admin, Patient, vs.
                    new Claim("UserId", user.Id.ToString()),
                    new Claim("FullName", user.FullName ?? "")
                };

                var claimsIdentity = new ClaimsIdentity(claims, "CookieAuth");
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true // Should the session remain open even if the browser is closed? (Optional)
                };

                // Log in to the system (create a cookie)
                await HttpContext.SignInAsync("CookieAuth", new ClaimsPrincipal(claimsIdentity), authProperties);

                return RedirectToAction("Index", "Home");
            }

            // Invalid entry
            ViewBag.Error = "Username or password is incorrect";
            return View(model);
        }

        // --- EXIT PROCEDURE ---
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToAction("Login");
        }

        // --- NO PERMISSIONS PAGE ---
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}