using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sensor_Project.Data;
using Sensor_Project.Models;

namespace Sensor_Project.Controllers
{
    [Authorize(Roles = "Admin")] // Only Admin can enter
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult CreateUser()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateUser(Sensor_Project.Models.User user)
        {
            // Id 0 should be set so that the database automatically increments.
            user.Id = 0;

            // Simple validation (Is it empty?)
            if (string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.Password))
            {
                ViewBag.Error = "Username and password cannot be empty.";
                return View(user);
            }

            // Has the username already been taken?
            if (_context.Users.Any(u => u.Username == user.Username))
            {
                ViewBag.Error = "This username is already in use.";
                return View(user);
            }

            try
            {
                _context.Users.Add(user);
                _context.SaveChanges();
                ViewBag.Success = $"{user.Username}  Successfully created. Role: {user.Role}";

                // We are sending a new model to clear the form
                ModelState.Clear();
                return View(new Sensor_Project.Models.User());
            }
            catch (Exception ex)
            {
                ViewBag.Error = "An error occurred during registration: " + ex.Message;
                return View(user);
            }
        }
    }
}