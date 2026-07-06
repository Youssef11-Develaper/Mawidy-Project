using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Mawidy.Domain.Entities;
using Mawidy.Infrastructure.Persistence;
using Mawidy.API.Areas.banks.Services;

namespace Mawidy.API.Areas.banks.Controllers
{
    [Area("banks")]
    [Route("banks/[controller]/[action]")]
    public class EmployeeController : BaseController
    {
        private readonly LocalizationService _localizer;

        public EmployeeController(AppDbContext context, LocalizationService localizer, IConfiguration configuration)
            : base(context, configuration)
        {
            _localizer = localizer;
        }

        public IActionResult Index()
        {
            var authResult = CheckAuthorization();
            if (authResult != null) return authResult;

            var currentUser = _context.BankUsers.Include(u => u.BankBranch).FirstOrDefault(u => u.Id == CurrentUserId);
            if (currentUser == null || !currentUser.IsEmployee)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            var branches = _context.BankBranches.OrderBy(b => b.NameEn).AsQueryable();
            if (currentUser.BankBranchId.HasValue)
            {
                branches = branches.Where(b => b.Id == currentUser.BankBranchId.Value);
            }
            ViewBag.Branches = branches.ToList();

            var query = _context.BankAppointments
                .Include(a => a.BankBranch)
                .Include(a => a.BankUser)
                .AsQueryable();

            if (currentUser.BankBranchId.HasValue)
            {
                query = query.Where(a => a.BankBranchId == currentUser.BankBranchId.Value);
                ViewBag.EmployeeBranchId = currentUser.BankBranchId.Value;
                ViewBag.EmployeeBranchName = _localizer.GetCurrentCulture() == "ar" ? currentUser.BankBranch?.NameAr : currentUser.BankBranch?.NameEn;
            }

            var appointments = query
                .OrderByDescending(a => a.Date)
                .ThenByDescending(a => a.Time)
                .ToList();

            ViewBag.TotalCount = appointments.Count;
            ViewBag.PendingCount = appointments.Count(a => a.Status == "confirmed");
            ViewBag.CompletedCount = appointments.Count(a => a.Status == "completed");
            ViewBag.CancelledCount = appointments.Count(a => a.Status == "cancelled");

            return View(appointments);
        }

        [HttpPost]
        public IActionResult UpdateStatus(int id, string status, string? remarks)
        {
            var currentUser = CurrentUser;
            if (currentUser == null || !IsEmployee)
            {
                return Json(new { success = false, message = "Unauthorized access." });
            }

            if (string.IsNullOrEmpty(status))
            {
                return Json(new { success = false, message = "Status is required." });
            }

            status = status.ToLower();
            if (status != "confirmed" && status != "completed" && status != "cancelled")
            {
                return Json(new { success = false, message = "Invalid status value." });
            }

            var appointment = _context.BankAppointments.FirstOrDefault(a => a.Id == id);
            if (appointment == null)
            {
                return Json(new { success = false, message = "Appointment not found." });
            }

            if (currentUser.BankBranchId.HasValue && appointment.BankBranchId != currentUser.BankBranchId.Value)
            {
                return Json(new { success = false, message = "Unauthorized to manage appointments for other branches." });
            }

            appointment.Status = status;
            appointment.EmployeeRemarks = remarks;
            _context.SaveChanges();

            return Json(new { success = true });
        }
    }
}
