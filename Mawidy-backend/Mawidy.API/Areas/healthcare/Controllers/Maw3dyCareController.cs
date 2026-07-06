using Mawidy.Domain.Entities;
using Mawidy.API.Areas.banks.Models;
using Maw3dyCare.ViewModels;
using Mawidy.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace Maw3dyCare.Controllers
{
    [Area("healthcare")]
    public class Maw3dyCareController : Controller
    {
        private readonly AppDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public Maw3dyCareController(AppDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }





        public IActionResult Landing()
        {
            return View();
        }



        public IActionResult Hospitals()
        {
            var Hospital = _db.Hospitals
                .Where(h => h.IsActive)
                .Include(h => h.Beds)
                    .ThenInclude(b => b.BedType)
                .ToList();

            return View(Hospital);
        }
        public IActionResult HospitalDetails(int id)
        {
            var hospital = _db.Hospitals
                .Where(h => h.HospitalId == id && h.IsActive)
                .Include(h => h.Beds)
                    .ThenInclude(b => b.BedType)
                .FirstOrDefault();

            if (hospital == null)
                return NotFound();

            return View(hospital);
        }

        public IActionResult Reserve(int id)
        {
            var hospital = _db.Hospitals
                .Include(h => h.Beds)
                    .ThenInclude(b => b.BedType)
                .FirstOrDefault(h => h.HospitalId == id);

            if (hospital == null)
                return NotFound();

            ViewBag.HospitalName = hospital.Name;
            ViewBag.HospitalId = hospital.HospitalId;
            ViewBag.BedType = hospital.Beds
                .Where(b => b.Status == "Available")
                .Select(b => b.BedType)
                .Distinct()
                .ToList();

            return View();
        }

       
        [HttpPost]
        public IActionResult Reserve(HospitalReservation reservation)
        {
            bool isBlocked = _db.HospitalBlockedPhones.Any(b =>
                b.HospitalId == reservation.HospitalId &&
                b.Phone == reservation.PatientPhone);

            if (isBlocked)
            {
                ModelState.AddModelError(
                    "PatientPhone",
                    "This number is blocked and cannot make HospitalReservation.");
            }

            reservation.Status = "Pending";
            reservation.ReservedAt = DateTime.Now;
            reservation.ExpiresAt = DateTime.Now.AddMinutes(30);

            ModelState.Remove("Hospital");
            ModelState.Remove("HospitalBedType");
            ModelState.Remove("QueueTickets");
            ModelState.Remove("Status");
            ModelState.Remove("Bed");

            if (!ModelState.IsValid)
            {
                var hospital = _db.Hospitals
                    .Include(h => h.Beds)
                        .ThenInclude(b => b.BedType)
                    .FirstOrDefault(h => h.HospitalId == reservation.HospitalId);

                ViewBag.HospitalName = hospital?.Name;
                ViewBag.HospitalId = hospital?.HospitalId;
                ViewBag.BedType = hospital?.Beds
                    .Where(b => b.Status == "Available")
                    .Select(b => b.BedType)
                    .Distinct()
                    .ToList();

                return View(reservation);
            }

            _db.HospitalReservations.Add(reservation);
            _db.SaveChanges();

            return RedirectToAction("Confirmation",
                new { id = reservation.ReservationId });
        }

       
        public IActionResult Confirmation(int id)
        {
            var reservation = _db.HospitalReservations
                .Include(r => r.BedType)
                .Include(r => r.Hospital)
                .FirstOrDefault(r => r.ReservationId == id);

            if (reservation == null)
                return NotFound();

            return View(reservation);
        }

       
        public IActionResult Status(int id)
        {
            var reservation = _db.HospitalReservations
                .Include(r => r.BedType)
                .Include(r => r.Hospital)
                .FirstOrDefault(r => r.ReservationId == id);

            if (reservation == null)
                return NotFound();

            return View(reservation);
        }

       
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var Hospital = await _db.Hospitals
                .Include(h => h.Beds)
                .ToListAsync();

            var vm = new DashboardViewModel
            {
                TotalHospitals = Hospital.Count,
                TotalBeds = Hospital.Sum(h => h.Beds?.Count ?? 0),
                AvailableBeds = Hospital.Sum(h => h.Beds?
                                 .Count(b => b.Status == "Available") ?? 0),
                OccupiedBeds = Hospital.Sum(h => h.Beds?
                                 .Count(b => b.Status == "Occupied") ?? 0),
                Hospitals = Hospital.Select(h => new HospitalCardViewModel
                {
                    HospitalId = h.HospitalId,
                    Name = h.Name,
                    City = h.City,
                    Address = h.Address,
                    IsActive = h.IsActive,
                    TotalBeds = h.Beds?.Count ?? 0,
                    AvailableBeds = h.Beds?.Count(b => b.Status == "Available") ?? 0
                }).ToList()
            };

            return View(vm);
        }

      
        [Authorize]
        public IActionResult HospitalsList(string? search)
        {
            var query = _db.Hospitals
                .Include(h => h.Beds)
                .ThenInclude(b => b.BedType)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(h =>
                    h.Name.Contains(search) ||
                    h.City.Contains(search));

            var vm = new HospitalsPageVM
            {
                SearchTerm = search,
                Hospitals = query.Select(h => new HospitalListItemVM
                {
                    HospitalId = h.HospitalId,
                    Name = h.Name,
                    City = h.City,
                    Address = h.Address,
                    Phone = h.Phone,
                    Email = h.Email,
                    IsActive = h.IsActive,
                    TotalBeds = h.Beds.Count,
                    AvailableBeds = h.Beds.Count(b => b.Status == "Available"),
                    OccupiedBeds = h.Beds.Count(b => b.Status == "Occupied")
                }).ToList()
            };

            return View(vm);
        }

      
        [Authorize]
        public IActionResult HospitalDetail(int id)
        {
            var h = _db.Hospitals
                .Include(h => h.Beds)
                .ThenInclude(b => b.BedType)
                .FirstOrDefault(h => h.HospitalId == id);

            if (h == null) return NotFound();

            var vm = new HospitalDetailsVM
            {
                HospitalId = h.HospitalId,
                Name = h.Name,
                City = h.City,
                Address = h.Address,
                Phone = h.Phone,
                Email = h.Email,
                Description = h.Description,
                Latitude = h.Latitude,
                Longitude = h.Longitude,
                IsActive = h.IsActive,
                CreatedAt = h.CreatedAt,
                BedTypeStatuses = h.Beds
                    .GroupBy(b => b.BedType!.Name)
                    .Select(g => new BedTypeStatusVM
                    {
                        TypeName = g.Key,
                        Total = g.Count(),
                        Available = g.Count(b => b.Status == "Available"),
                        Occupied = g.Count(b => b.Status == "Occupied")
                    }).ToList()
            };

            return View(vm);
        }

        [Authorize]
        [HttpPost]
        public IActionResult ToggleHospital(int id)
        {
            var h = _db.Hospitals.Find(id);
            if (h == null) return NotFound();
            h.IsActive = !h.IsActive;
            _db.SaveChanges();
            return RedirectToAction("HospitalsList");
        }

      
        [Authorize]
        public IActionResult AddHospital()
        {
            return View(new AddHospitalVM());
        }

        [Authorize]
        [HttpPost]
        public IActionResult AddHospital(AddHospitalVM vm)
        {
            ModelState.Remove("HospitalBed");
            ModelState.Remove("HospitalReservation");
            ModelState.Remove("HospitalUser");

            if (!ModelState.IsValid)
                return View(vm);

            var hospital = new Hospital
            {
                Name = vm.Name,
                Address = vm.Address,
                City = vm.City,
                Phone = vm.Phone,
                Email = vm.Email ?? "",
                Description = vm.Description,
                Latitude = vm.Latitude,
                Longitude = vm.Longitude,
                IsActive = vm.IsActive,
                CreatedAt = DateTime.Now
            };

            _db.Hospitals.Add(hospital);
            _db.SaveChanges();

            var HospitalBedType = _db.HospitalBedTypes.ToList();
            int icuId = HospitalBedType.First(t => t.Name == "ICU").BedTypeId;
            int nicuId = HospitalBedType.First(t => t.Name == "NICU").BedTypeId;
            int cicuId = HospitalBedType.First(t => t.Name == "CICU").BedTypeId;
            int ventId = HospitalBedType.First(t => t.Name == "VENT").BedTypeId;

            var HospitalBed = new List<HospitalBed>();
            HospitalBed.AddRange(GenerateBeds("ICU", icuId, hospital.HospitalId, vm.IcuAvailable, vm.IcuOccupied));
            HospitalBed.AddRange(GenerateBeds("NICU", nicuId, hospital.HospitalId, vm.NicuAvailable, vm.NicuOccupied));
            HospitalBed.AddRange(GenerateBeds("CICU", cicuId, hospital.HospitalId, vm.CicuAvailable, vm.CicuOccupied));
            HospitalBed.AddRange(GenerateBeds("VENT", ventId, hospital.HospitalId, vm.VentAvailable, vm.VentOccupied));

            if (HospitalBed.Any())
            {
                _db.HospitalBeds.AddRange(HospitalBed);
                _db.SaveChanges();
            }

            return RedirectToAction("CreateHospitalAccount",
                new { hospitalId = hospital.HospitalId, email = vm.Email, name = vm.Name });
        }

        private List<HospitalBed> GenerateBeds(
            string prefix, int typeId, int hospitalId,
            int availableCount, int occupiedCount)
        {
            var HospitalBed = new List<HospitalBed>();
            int counter = 1;

            for (int i = 0; i < availableCount; i++)
                HospitalBed.Add(new HospitalBed
                {
                    BedNumber = $"{prefix}-{counter++:D2}",
                    Status = "Available",
                    HospitalId = hospitalId,
                    BedTypeId = typeId
                });

            for (int i = 0; i < occupiedCount; i++)
                HospitalBed.Add(new HospitalBed
                {
                    BedNumber = $"{prefix}-{counter++:D2}",
                    Status = "Occupied",
                    HospitalId = hospitalId,
                    BedTypeId = typeId
                });

            return HospitalBed;
        }

        
        [Authorize]
        public IActionResult CreateHospitalAccount(int hospitalId, string? email, string? name)
        {
            var vm = new CreateHospitalAccountVM
            {
                HospitalId = hospitalId,
                HospitalName = name ?? _db.Hospitals.Find(hospitalId)?.Name ?? "",
                Email = email ?? "",
                FullName = name ?? ""
            };
            return View(vm);
        }

        [Authorize]
        [HttpPost]
        public IActionResult CreateHospitalAccount(CreateHospitalAccountVM vm)
        {
            ModelState.Remove("HospitalName");

            if (!ModelState.IsValid)
                return View(vm);

            bool emailExists = _db.HospitalUsers.Any(u => u.Email == vm.Email);
            if (emailExists)
            {
                ModelState.AddModelError("Email", "This email is already registered");
                return View(vm);
            }

            var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<HospitalUser>();
            var user = new HospitalUser
            {
                FullName = vm.FullName,
                Email = vm.Email,
                HospitalId = vm.HospitalId,
                IsActive = true,
                CreatedAt = DateTime.Now
            };
            user.PasswordHash = hasher.HashPassword(user, vm.Password);

            _db.HospitalUsers.Add(user);
            _db.SaveChanges();

            TempData["AccountSuccess"] = $"✓ Account created for {vm.FullName}";
            return RedirectToAction("HospitalsList");
        }

        [Authorize]
        [HttpPost]
        public IActionResult SkipAccount()
        {
            return RedirectToAction("HospitalsList");
        }

       
        [Authorize]
        public IActionResult Accounts()
        {
            var users = _db.HospitalUsers
                .Include(u => u.Hospital)
                .Select(u => new AccountCardVM
                {
                    UserId = u.UserId,
                    FullName = u.FullName,
                    Email = u.Email,
                    HospitalName = u.Hospital != null ? u.Hospital.Name : "—",
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt
                }).ToList();

            return View(users);
        }

        [Authorize]
        public IActionResult ResetPassword(int id)
        {
            var user = _db.HospitalUsers.Find(id);
            if (user == null) return NotFound();

            var vm = new ResetPasswordVM
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email
            };
            return View(vm);
        }

        [Authorize]
        [HttpPost]
        public IActionResult ResetPassword(ResetPasswordVM vm)
        {
            ModelState.Remove("FullName");
            ModelState.Remove("Email");

            if (!ModelState.IsValid)
                return View(vm);

            var user = _db.HospitalUsers.Find(vm.UserId);
            if (user == null) return NotFound();

            var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<HospitalUser>();
            user.PasswordHash = hasher.HashPassword(user, vm.NewPassword);
            _db.SaveChanges();

            TempData["Success"] = $"✓ Password updated for {user.FullName}";
            return RedirectToAction("Accounts");
        }

        [Authorize]
        [HttpPost]
        public IActionResult ToggleUserActive(int id)
        {
            var user = _db.HospitalUsers.Find(id);
            if (user == null) return NotFound();

            user.IsActive = !user.IsActive;
            _db.SaveChanges();

            TempData["Success"] = $"{(user.IsActive ? "✓ Enabled" : "✓ Disabled")} — {user.FullName}";
            return RedirectToAction("Accounts");
        }

             [Authorize]
        public async Task<IActionResult> Settings()
        {
            var user = await _userManager.GetUserAsync(User);
            var admin = user as ApplicationAdmin;

            if (admin == null)
                return RedirectToAction("Login", "Auth");

            var vm = new SettingsVM
            {
                AdminId = admin.Id,
                FullName = admin.FullName,
                Email = admin.Email,
                IsActive = admin.IsActive,
                CreatedAt = admin.CreatedAt,
                LastLoginAt = admin.LastLoginAt
            };

            return View(vm);
        }



        
        public IActionResult Report()
        {
            ViewBag.Hospital = _db.Hospitals
                .Where(h => h.IsActive)
                .Select(h => h.Name)
                .ToList();

            return View(new ReportVM());
        }

       
        [HttpPost]
        public IActionResult Report(ReportVM vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Hospital = _db.Hospitals
                    .Where(h => h.IsActive)
                    .Select(h => h.Name)
                    .ToList();
                return View(vm);
            }

            var report = new HospitalReport
            {
                PatientName = vm.PatientName,
                PatientPhone = vm.PatientPhone,
                HospitalName = vm.HospitalName,
                Complaint = vm.Complaint,
                IsRead = false,
                CreatedAt = DateTime.Now
            };

            _db.HospitalReports.Add(report);
            _db.SaveChanges();

            TempData["ReportSuccess"] = "true";
            return RedirectToAction("ReportConfirm");
        }

       
        public IActionResult ReportConfirm()
        {
            return View();
        }

       
        [Authorize]
        public IActionResult HospitalReport()
        {
            var HospitalReport = _db.HospitalReports
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new ReportListVM
                {
                    ReportId = r.ReportId,
                    PatientName = r.PatientName,
                    PatientPhone = r.PatientPhone,
                    HospitalName = r.HospitalName,
                    Complaint = r.Complaint,
                    IsRead = r.IsRead,
                    CreatedAt = r.CreatedAt
                }).ToList();

            return View(HospitalReport);
        }

        [Authorize]
        [HttpPost]
        public IActionResult MarkReportRead(int id)
        {
            var report = _db.HospitalReports.Find(id);
            if (report != null)
            {
                report.IsRead = true;
                _db.SaveChanges();
            }
            return RedirectToAction("HospitalReport");
        }

               [Authorize]
        public IActionResult GetUnreadReports()
        {
            var unread = _db.HospitalReports
                .Where(r => !r.IsRead)
                .OrderByDescending(r => r.CreatedAt)
                .Take(5)
                .Select(r => new
                {
                    id = r.ReportId,
                    patientName = r.PatientName,
                    hospitalName = r.HospitalName,
                    createdAt = r.CreatedAt.ToString("MMM dd, hh:mm tt")
                }).ToList();

            return Json(new
            {
                count = _db.HospitalReports.Count(r => !r.IsRead),
                HospitalReport = unread
            });
        }

         





        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

        [HttpGet]
        public IActionResult GetUserReservations(string phone)
        {
            if (string.IsNullOrEmpty(phone))
            {
                return Json(new { success = false, message = "Phone number is required" });
            }

            var HospitalReservation = _db.HospitalReservations
                .Include(r => r.Hospital)
                .Include(r => r.BedType)
                .Where(r => r.PatientPhone == phone)
                .OrderByDescending(r => r.ReservedAt)
                .Select(r => new {
                    id = r.ReservationId,
                    serviceName = "مستشفى - حجز سرير " + (r.BedType != null ? r.BedType.Name : ""),
                    branchName = r.Hospital != null ? r.Hospital.Name : "",
                    appointmentDate = r.ReservedAt.ToString("yyyy-MM-dd"),
                    timeSlot = r.ReservedAt.ToString("HH:mm"),
                    status = r.Status,
                    queueNumber = r.ReservationId,
                    category = "Healthcare"
                })
                .ToList();

            return Json(new { success = true, data = HospitalReservation });
        }
    }
}
