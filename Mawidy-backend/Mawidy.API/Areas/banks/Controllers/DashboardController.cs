using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Mawidy.Domain.Entities;
using Mawidy.Infrastructure.Persistence;

namespace Mawidy.API.Areas.banks.Controllers
{
    [Area("banks")]
    [Route("banks/[controller]/[action]")]
    public class DashboardController : BaseController
    {
        public DashboardController(AppDbContext context, IConfiguration configuration)
            : base(context, configuration)
        {
        }

        public IActionResult Index()
        {
            var authResult = CheckAuthorization();
            if (authResult != null) return authResult;

            var user = CurrentUser;
            if (user == null)
            {
                return RedirectToAction("Login", "Home");
            }

            if (user.IsEmployee)
            {
                return RedirectToAction("Index", "Employee");
            }

            // Fetch appointments
            var appointments = _context.BankAppointments
                .Where(a => a.BankUserId == CurrentUserId)
                .Include(a => a.BankBranch)
                .ToList();

            ViewBag.UserName = user.Name;
            ViewBag.UserEmail = user.Email;

            return View(appointments);
        }

        [HttpPost]
        public IActionResult Cancel(int id)
        {
            if (CurrentUser == null)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = false, message = "Authentication required." });
                }
                return RedirectToAction("Login", "Home");
            }

            var appointment = _context.BankAppointments.FirstOrDefault(a => a.Id == id && a.BankUserId == CurrentUserId);
            if (appointment != null)
            {
                appointment.Status = "cancelled";
                _context.SaveChanges();

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true });
                }

                TempData["Message"] = "bookingCancelled";
                return RedirectToAction(nameof(Index));
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = false, message = "Appointment not found" });
            }

            return NotFound();
        }

        [HttpGet]
        public IActionResult Profile()
        {
            var authResult = CheckAuthorization();
            if (authResult != null) return authResult;

            var user = CurrentUser;
            if (user == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var cities = _context.BankBranches
                .Select(b => new { b.CityEn, b.CityAr })
                .AsEnumerable()
                .GroupBy(c => c.CityEn)
                .Select(g => g.First())
                .ToList();
            ViewBag.Cities = cities;

            return View(user);
        }

        [HttpPost]
        public IActionResult Profile(string name, string email, string phone, string city, string address)
        {
            if (CurrentUser == null)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = false, message = "Authentication required." });
                }
                return RedirectToAction("Login", "Home");
            }

            var user = _context.BankUsers.FirstOrDefault(u => u.Id == CurrentUserId);
            if (user == null)
            {
                return NotFound();
            }

            user.Name = name ?? string.Empty;
            user.Email = email ?? string.Empty;
            user.Phone = phone ?? string.Empty;
            user.City = city ?? string.Empty;
            user.Address = address ?? string.Empty;

            _context.SaveChanges();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true });
            }

            TempData["Message"] = "profileUpdated";
            return RedirectToAction(nameof(Profile));
        }
    }
}
