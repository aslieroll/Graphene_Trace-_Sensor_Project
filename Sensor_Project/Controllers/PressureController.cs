using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Sensor_Project.Data;
using Sensor_Project.Models;
using Sensor_Project.Services;

namespace Sensor_Project.Controllers
{
    [Authorize]
    public class PressureController : Controller
    {
        private readonly AppDbContext _context;

        public PressureController(AppDbContext context)
        {
            _context = context;
        }

        // --- 1. DASHBOARD & REPORTING & LISTING ---
        public IActionResult Index()
        {
            var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            var userIdClaim = User.FindFirst("UserId");
            if (userIdClaim == null) return RedirectToAction("Login", "Account");
            int userId = int.Parse(userIdClaim.Value);

            List<PressureFrame> frames;
            IQueryable<PressureFrame> query = _context.PressureFrames;

            // Role control
            if (role == "Patient")
            {
                // The patient only sees their own data
                query = query.Where(p => p.UserId == userId);
            }
            else
            {
                // Doctor/Admin sees everyone + Also retrieves user names (Include)
                query = query.Include(p => p.User);
            }

            // Sort the data by date
            frames = query.OrderByDescending(p => p.Timestamp).ToList();

            // --- REPORTING METRICS (For Statistical Cards) ---
            var todayData = frames.Where(f => f.Timestamp.Date == DateTime.Today).ToList();
            var yesterdayData = frames.Where(f => f.Timestamp.Date == DateTime.Today.AddDays(-1)).ToList();

            // Today's Averages
            ViewBag.AvgPPI = todayData.Any() ? Math.Round(todayData.Average(f => f.PeakPressureIndex), 1) : 0;
            ViewBag.AvgArea = todayData.Any() ? Math.Round(todayData.Average(f => f.ContactAreaPercent), 1) : 0;

            // Change from yesterday (%)
            double yesterdayPPI = yesterdayData.Any() ? yesterdayData.Average(f => f.PeakPressureIndex) : 0;
            if (yesterdayPPI > 0)
            {
                ViewBag.PPIChange = Math.Round(((ViewBag.AvgPPI - yesterdayPPI) / yesterdayPPI) * 100, 1);
            }
            else
            {
                ViewBag.PPIChange = 0;
            }

            return View(frames);
        }

        // --- 2. GRAPHIC DATA PROVIDER (AJAX/JSON) ---
        [HttpGet]
        public IActionResult GetChartData(string period)
        {
            var userIdClaim = User.FindFirst("UserId");
            if (userIdClaim == null) return Unauthorized();
            int userId = int.Parse(userIdClaim.Value);
            string role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

            var query = _context.PressureFrames.AsQueryable();

            if (role == "Patient")
            {
                query = query.Where(p => p.UserId == userId);
            }

            // Time Filter Logic
            DateTime now = DateTime.Now;
            switch (period)
            {
                case "1h": query = query.Where(p => p.Timestamp >= now.AddHours(-1)); break;
                case "6h": query = query.Where(p => p.Timestamp >= now.AddHours(-6)); break;
                case "24h": query = query.Where(p => p.Timestamp >= now.AddHours(-24)); break;
                case "all": default: break;
            }

            var data = query.OrderBy(p => p.Timestamp)
                            .Select(p => new {
                                time = p.Timestamp.ToString("HH:mm"),
                                ppi = p.PeakPressureIndex,
                                area = p.ContactAreaPercent
                            })
                            .ToList();

            return Json(data);
        }

        // --- 3. LOADING SCREEN (FORM) ---
        [HttpGet]
        public IActionResult Upload()
        {
            return View();
        }

        // --- 4. UPLOAD PROCESS (POST - CSV ANALYSIS) ---
        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                ViewBag.Error = "Please select a file.";
                return View();
            }

            var userIdClaim = User.FindFirst("UserId");
            if (userIdClaim == null) return RedirectToAction("Login", "Account");

            int userId = int.Parse(userIdClaim.Value);

            var newFrames = new List<PressureFrame>();

            // File reading process (using StreamReader)
            using (var reader = new StreamReader(file.OpenReadStream()))
            {
                while (!reader.EndOfStream)
                {
                    var line = await reader.ReadLineAsync();
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var values = line.Split(new[] { ',', ';', '\t', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                                     .Select(v => int.TryParse(v, out int i) ? i : 0)
                                     .ToList();

                    if (values.Count == 0) continue;

                    // Perform calculations with AnalysisService
                    var result = AnalysisService.AnalyzeFrame(values);

                    bool warning = result.ppi > 200; // Threshold value check

                    newFrames.Add(new PressureFrame
                    {
                        UserId = userId,
                        Timestamp = DateTime.Now,
                        PeakPressureIndex = result.ppi,
                        ContactAreaPercent = Math.Round(result.contactArea, 2),
                        RawDataJson = result.json,
                        HasHighPressureWarning = warning,
                        WarningMessage = warning ? "Critical Pressure Level!" : null
                    });
                }
            }

            // Bulk Registration (AddRange)
            if (newFrames.Count > 0)
            {
                _context.PressureFrames.AddRange(newFrames);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"{newFrames.Count} pieces of data were successfully analysed and recorded.";
            }
            else
            {
                ViewBag.Error = "Valid data could not be read from the file.";
                return View();
            }

            return RedirectToAction("Index");
        }

       // --- 5. ADD COMMENT(Clinician Only) ---
        [HttpPost]
        [Authorize(Roles = "Clinician")]
        public IActionResult AddComment(int frameId, string comment)
        {
            var frame = _context.PressureFrames.Find(frameId);
            if (frame != null)
            {
                frame.ClinicianComment = comment;
                frame.CommentDate = DateTime.Now;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}