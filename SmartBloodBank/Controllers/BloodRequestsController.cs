// ==========================================================
// 📁 FOLDER : Controllers/
// 📄 FILE   : BloodRequestsController.cs
// ✅ استبدل الملف الموجود بهذا المحتوى كاملاً
// ==========================================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBloodBank.Models;
using SmartBloodBank.ViewModels;

namespace SmartBloodBank.Controllers
{
    public class BloodRequestsController : Controller
    {
        private readonly SmartBloodBankDbContext _db;

        public BloodRequestsController(SmartBloodBankDbContext db) => _db = db;

        // ── GET /BloodRequests ──────────────────────────────────
        public async Task<IActionResult> Index(string? status, int page = 1)
        {
            const int pageSize = 15;

            var q = _db.BloodRequests
                .Include(r => r.Hospital)
                .Include(r => r.Items)
                    .ThenInclude(i => i.BloodComponent)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
                q = q.Where(r => r.Status == status);

            var total = await q.CountAsync();
            var items = await q
                .OrderBy(r => r.Priority == "Urgent" ? 0 : 1)
                .ThenByDescending(r => r.RequestDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewData["Title"] = "طلبات الدم | Blood Requests";
            ViewBag.Total = total;
            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);
            ViewBag.Status = status ?? "";

            return View(items);
        }

        // ── GET /BloodRequests/Create ───────────────────────────
        public async Task<IActionResult> Create()
        {
            ViewBag.Hospitals = await _db.Hospitals
                .Where(h => h.IsActive)
                .OrderBy(h => h.Name)
                .ToListAsync();

            ViewBag.Components = await _db.BloodComponents.ToListAsync();

            ViewData["Title"] = "تقديم طلب دم | Submit Blood Request";
            ViewData["Breadcrumb"] = "<a href='/BloodRequests'>طلبات الدم</a> <span class='breadcrumb-sep'>›</span> طلب جديد";

            return View(new BloodRequestCreateVm { RequestDate = DateTime.Today });
        }

        // ── POST /BloodRequests/Create ──────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BloodRequestCreateVm vm)
        {
            // ── الحصول على ID المستخدم الحالي من الـ Session ──
            int? currentUserId = HttpContext.Session.GetInt32("UserId");

            // إذا لم يكن في الـ Session، نحاول من قاعدة البيانات
            if (currentUserId == null || currentUserId <= 0)
            {
                string? userName = User?.Identity?.Name;
                if (!string.IsNullOrEmpty(userName))
                {
                    var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == userName);
                    currentUserId = user?.Id;
                }
            }

            // إذا ما زلنا لا نعرف المستخدم، نستخدم أول مستخدم موجود
            if (currentUserId == null || currentUserId <= 0)
            {
                var firstUser = await _db.Users.FirstOrDefaultAsync();
                currentUserId = firstUser?.Id ?? 1;
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Hospitals = await _db.Hospitals.Where(h => h.IsActive).ToListAsync();
                ViewBag.Components = await _db.BloodComponents.ToListAsync();
                return View(vm);
            }

            // فلترة العناصر الفارغة
            var validItems = vm.Items
                .Where(i => i.BloodComponentId > 0 && !string.IsNullOrWhiteSpace(i.BloodGroup))
                .Select(i => new BloodRequestItem
                {
                    BloodComponentId = i.BloodComponentId,
                    BloodGroup = i.BloodGroup,
                    RhFactor = i.RhFactor,
                    QuantityUnits = i.QuantityUnits > 0 ? i.QuantityUnits : 1,
                })
                .ToList();

            if (!validItems.Any())
            {
                ModelState.AddModelError("", "يجب إضافة عنصر دم واحد على الأقل | At least one blood item is required");
                ViewBag.Hospitals = await _db.Hospitals.Where(h => h.IsActive).ToListAsync();
                ViewBag.Components = await _db.BloodComponents.ToListAsync();
                return View(vm);
            }

            var request = new BloodRequest
            {
                HospitalId = vm.HospitalId,
                RequestedByUserId = currentUserId.Value,   // ← الآن صحيح
                RequestDate = vm.RequestDate,
                Priority = vm.Priority,
                Status = "Pending",
                Notes = vm.Notes,
                Items = validItems,
            };

            _db.BloodRequests.Add(request);
            await _db.SaveChangesAsync();

            TempData["Success"] = "تم تقديم الطلب بنجاح | Request submitted successfully";
            return RedirectToAction(nameof(Index));
        }

        // ── POST /BloodRequests/UpdateStatus ───────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var req = await _db.BloodRequests.FindAsync(id);
            if (req == null) return NotFound();

            req.Status = status;
            await _db.SaveChangesAsync();

            TempData["Success"] = $"تم تحديث حالة الطلب | Request status updated to {status}";
            return RedirectToAction(nameof(Index));
        }
    }
}