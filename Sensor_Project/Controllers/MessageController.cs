using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sensor_Project.Data;
using Sensor_Project.Models;

namespace Sensor_Project.Controllers
{
    [Authorize] // Sadece giriş yapanlar mesajlaşabilir
    public class MessageController : Controller
    {
        private readonly AppDbContext _context;

        public MessageController(AppDbContext context)
        {
            _context = context;
        }

        // Mesajları Listele (Thread)
        public IActionResult Index()
        {
            var username = User.Identity.Name;
            var currentUser = _context.Users.FirstOrDefault(u => u.Username == username);

            if (currentUser == null) return RedirectToAction("Login", "Account");

            // Kullanıcının aldığı veya attığı tüm mesajları getir
            var messages = _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .Where(m => m.SenderId == currentUser.Id || m.ReceiverId == currentUser.Id)
                .OrderBy(m => m.Timestamp)
                .ToList();

            // Mesaj atabileceği kişileri de gönderelim (Admin hariç herkes birbirini görsün)
            ViewBag.Users = _context.Users.Where(u => u.Id != currentUser.Id && u.Role != UserRole.Admin).ToList();
            ViewBag.CurrentUserId = currentUser.Id;

            return View(messages);
        }

        // Yeni Mesaj Gönder
        [HttpPost]
        public IActionResult Send(int receiverId, string content)
        {
            var username = User.Identity.Name;
            var sender = _context.Users.FirstOrDefault(u => u.Username == username);

            if (sender != null && !string.IsNullOrEmpty(content))
            {
                var msg = new Message
                {
                    SenderId = sender.Id,
                    ReceiverId = receiverId,
                    Content = content,
                    Timestamp = DateTime.Now
                };

                _context.Messages.Add(msg);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}