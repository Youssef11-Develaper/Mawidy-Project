using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Mawidy.Domain.Entities;
using Mawidy.Infrastructure.Persistence;
using Mawidy.API.Hubs;

namespace Mawidy.API.Areas.banks.Controllers
{
    [Area("banks")]
    [Route("banks/[controller]/[action]")]
    public class BookingController : BaseController
    {
        private readonly IHubContext<BookingHub> _hubContext;
        private static readonly object _bookingLock = new object();

        public BookingController(AppDbContext context, IConfiguration configuration, IHubContext<BookingHub> hubContext)
            : base(context, configuration)
        {
            _hubContext = hubContext;
        }

        public IActionResult Index()
        {
            var authResult = CheckAuthorization();
            if (authResult != null) return authResult;

            var user = CurrentUser;
            if (user != null && user.IsEmployee)
            {
                return RedirectToAction("Index", "Employee");
            }

            var branches = _context.BankBranches.OrderBy(b => b.DistanceKm).ToList();
            ViewBag.Branches = branches;

            var services = _context.BankServices.ToList();
            ViewBag.Services = services;

            ViewBag.UserName = user?.Name ?? "Adham Emad";
            ViewBag.UserCity = user?.City ?? string.Empty;
            ViewBag.UserPhone = user?.Phone ?? string.Empty;
            ViewBag.UserAddress = user?.Address ?? string.Empty;

            return View();
        }

        [HttpPost]
        public IActionResult Confirm([FromBody] BookingDto dto)
        {
            if (CurrentUser == null)
            {
                return Json(new { success = false, message = "Authentication required. Please log in." });
            }

            if (dto == null || string.IsNullOrEmpty(dto.Service) || dto.BranchId <= 0 || string.IsNullOrEmpty(dto.Date) || string.IsNullOrEmpty(dto.Time))
            {
                return Json(new { success = false, message = "Invalid booking details." });
            }

            var branchExists = _context.BankBranches.Any(b => b.Id == dto.BranchId);
            if (!branchExists)
            {
                return Json(new { success = false, message = "Selected branch does not exist." });
            }

            BankAppointment appointment;

            lock (_bookingLock)
            {
                var slotTaken = _context.BankAppointments.Any(a => 
                    a.BankBranchId == dto.BranchId && 
                    a.Date == dto.Date && 
                    a.Time == dto.Time && 
                    a.Status != "cancelled");

                if (slotTaken)
                {
                    return Json(new { success = false, message = "This slot is already booked by another customer. Please choose a different slot." });
                }

                appointment = new BankAppointment
                {
                    Service = dto.Service,
                    BankBranchId = dto.BranchId,
                    Date = dto.Date,
                    Time = dto.Time,
                    Notes = dto.Notes,
                    Status = "confirmed",
                    CreatedAt = DateTime.UtcNow,
                    BankUserId = CurrentUserId
                };

                _context.BankAppointments.Add(appointment);
                _context.SaveChanges();
            }

            var createdAppointment = _context.BankAppointments
                .Include(a => a.BankBranch)
                .Include(a => a.BankUser)
                .FirstOrDefault(a => a.Id == appointment.Id);

            if (createdAppointment != null)
            {
                _hubContext.Clients.All.SendAsync("NewBookingReceived", new
                {
                    id = createdAppointment.Id,
                    service = createdAppointment.Service,
                    branchId = createdAppointment.BankBranchId,
                    branchNameEn = createdAppointment.BankBranch?.NameEn ?? string.Empty,
                    branchNameAr = createdAppointment.BankBranch?.NameAr ?? string.Empty,
                    date = createdAppointment.Date,
                    time = createdAppointment.Time,
                    notes = createdAppointment.Notes ?? string.Empty,
                    status = createdAppointment.Status,
                    userName = createdAppointment.BankUser?.Name ?? string.Empty,
                    userEmail = createdAppointment.BankUser?.Email ?? string.Empty,
                    userPhone = createdAppointment.BankUser?.Phone ?? string.Empty,
                    userCity = createdAppointment.BankUser?.City ?? string.Empty,
                    userAddress = createdAppointment.BankUser?.Address ?? string.Empty,
                    createdAt = createdAppointment.CreatedAt.ToString("o")
                });
            }

            return Json(new { success = true, appointmentId = appointment.Id });
        }

        [HttpGet]
        public IActionResult GetUserAppointments()
        {
            if (CurrentUser == null)
            {
                return Json(new { success = false, message = "Not authenticated" });
            }
            var appointments = _context.BankAppointments
                .Include(a => a.BankBranch)
                .Where(a => a.BankUserId == CurrentUserId)
                .Select(a => new {
                    id = a.Id,
                    serviceName = "البنك - " + a.Service,
                    branchName = a.BankBranch.NameAr,
                    appointmentDate = a.Date,
                    timeSlot = a.Time,
                    status = a.Status,
                    queueNumber = a.Id,
                    category = "Bank"
                })
                .ToList();
            return Json(new { success = true, data = appointments });
        }
    }

    public class BookingDto
    {
        public string Service { get; set; } = string.Empty;
        public int BranchId { get; set; }
        public string Date { get; set; } = string.Empty;
        public string Time { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
}
