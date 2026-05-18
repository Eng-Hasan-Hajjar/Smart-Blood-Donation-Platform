// ==========================================================
// 📁 FOLDER : Controllers/
// 📄 FILE   : DonationsController.cs
// ✅ استبدل القسم الخاص بـ DonationsController في AllControllers.cs
//    أو إذا كان ملفاً منفصلاً استبدله كاملاً
// ==========================================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBloodBank.Models;
using SmartBloodBank.ViewModels;

namespace SmartBloodBank.Controllers
{
    public class DonationsController : Controller
    {
        private readonly SmartBloodBankDbContext _db;

        public DonationsController(SmartBloodBankDbContext db) => _db = db;

        // ── GET /Donations ──────────────────────────────────────
        public async Task<IActionResult> Index(string? status, int page = 1)
        {
            const int pageSize = 15;

            var q = _db.Donations
                .Include(d => d.Donor)
                .Include(d => d.Session)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
                q = q.Where(d => d.Status == status);

            var total = await q.CountAsync();
            var items = await q
                .OrderByDescending(d => d.DonationDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewData["Title"] = "التبرعات | Donations";
            ViewBag.Total = total;
            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);
            ViewBag.Status = status ?? "";

            return View(items);
        }

        // ── GET /Donations/Create ───────────────────────────────
        public async Task<IActionResult> Create(int? donorId)
        {
            var vm = new DonationCreateVm
            {
                DonationDate = DateTime.Today,
                VolumeMl = 450,
            };

            if (donorId.HasValue)
            {
                var donor = await _db.Donors.FindAsync(donorId.Value);
                if (donor != null)
                {
                    vm.DonorId = donor.Id;
                    vm.DonorName = donor.FullName;
                }
            }

            ViewBag.Donors = await _db.Donors
                .Where(d => d.IsActive)
                .OrderBy(d => d.FullName)
                .ToListAsync();

            ViewBag.Sessions = await _db.DonationSessions
                .Where(s => s.SessionDate >= DateTime.Today.AddDays(-1))
                .OrderByDescending(s => s.SessionDate)
                .ToListAsync();

            ViewData["Title"] = "تسجيل تبرع | Record Donation";
            ViewData["Breadcrumb"] = "<a href='/Donations'>التبرعات</a> <span class='breadcrumb-sep'>›</span> تسجيل جديد";

            return View(vm);
        }

        // ── POST /Donations/Create ──────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DonationCreateVm vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Donors = await _db.Donors.Where(d => d.IsActive).OrderBy(d => d.FullName).ToListAsync();
                ViewBag.Sessions = await _db.DonationSessions.ToListAsync();
                return View(vm);
            }

            // ── الحصول على ID المستخدم الحالي ──
            int? currentUserId = HttpContext.Session.GetInt32("UserId");
            if (currentUserId == null || currentUserId <= 0)
            {
                string? userName = User?.Identity?.Name;
                if (!string.IsNullOrEmpty(userName))
                {
                    var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == userName);
                    currentUserId = user?.Id;
                }
            }
            if (currentUserId == null || currentUserId <= 0)
            {
                var firstUser = await _db.Users.FirstOrDefaultAsync();
                currentUserId = firstUser?.Id ?? 1;
            }

            var donation = new Donation
            {
                DonorId = vm.DonorId,
                SessionId = vm.SessionId,
                DonationDate = vm.DonationDate,
                DonationType = vm.DonationType,
                VolumeMl = vm.VolumeMl,
                Hemoglobin = vm.Hemoglobin,
                Status = "PendingTests",
                Notes = vm.Notes,
                CreatedByUserId = currentUserId.Value,
            };

            _db.Donations.Add(donation);

            // تحديث تاريخ آخر تبرع للمتبرع
            var donor = await _db.Donors.FindAsync(vm.DonorId);
            if (donor != null)
                donor.LastDonationDate = vm.DonationDate;

            await _db.SaveChangesAsync();

            TempData["Success"] = "تم تسجيل التبرع بنجاح | Donation recorded successfully";
            return RedirectToAction(nameof(Index));
        }

        // ── POST /Donations/UpdateStatus ────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var donation = await _db.Donations.FindAsync(id);
            if (donation == null) return NotFound();

            donation.Status = status;
            await _db.SaveChangesAsync();

            TempData["Success"] = "تم تحديث الحالة | Status updated";
            return RedirectToAction(nameof(Index));
        }
    }
}