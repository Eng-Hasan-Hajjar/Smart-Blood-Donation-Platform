// ==========================================================
// 📁 FOLDER : Controllers/
// 📄 FILE   : InventoryController.cs
// ✅ استبدل الملف الموجود بهذا المحتوى كاملاً
// السبب: إضافة using Microsoft.EntityFrameworkCore المفقود
// ==========================================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;          // ← هذا كان مفقوداً!
using SmartBloodBank.Models;
using SmartBloodBank.ViewModels;

namespace SmartBloodBank.Controllers
{
    public class InventoryController : Controller
    {
        private readonly SmartBloodBankDbContext _db;

        public InventoryController(SmartBloodBankDbContext db) => _db = db;

        // GET /Inventory
        public async Task<IActionResult> Index(
            string? search,
            string? bloodGroup,
            string? component,
            string? status,
            int page = 1)
        {
            const int pageSize = 20;
            var today = DateTime.Today;

            var q = _db.InventoryUnits
                .Include(u => u.BloodComponent)
                .Include(u => u.Donation)
                    .ThenInclude(d => d!.Donor)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(u => u.UnitNumber.Contains(search));

            if (!string.IsNullOrWhiteSpace(bloodGroup))
                q = q.Where(u => u.BloodGroup == bloodGroup);

            if (!string.IsNullOrWhiteSpace(component))
                q = q.Where(u => u.BloodComponent!.Code == component);

            if (!string.IsNullOrWhiteSpace(status))
                q = q.Where(u => u.Status == status);

            var total = await q.CountAsync();
            var available = await _db.InventoryUnits.CountAsync(u => u.Status == "Available");
            var expiring = await _db.InventoryUnits.CountAsync(
                                u => u.Status == "Available" && u.ExpiryDate <= today.AddDays(7));

            var byGroup = await _db.InventoryUnits
                .Where(u => u.Status == "Available")
                .GroupBy(u => new { u.BloodGroup, u.RhFactor })
                .Select(g => new BloodGroupStat
                {
                    BloodGroup = g.Key.BloodGroup + (g.Key.RhFactor == "Positive" ? "+" : "-"),
                    Count = g.Count()
                })
                .OrderBy(x => x.BloodGroup)
                .ToListAsync();

            var units = await q
                .OrderBy(u => u.ExpiryDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var vm = new InventoryIndexVm
            {
                Units = units,
                Total = total,
                AvailableCount = available,
                ExpiringCount = expiring,
                BloodGroupFilter = bloodGroup,
                ComponentFilter = component,
                StatusFilter = status,
                SearchTerm = search,
                ByGroup = byGroup,
            };

            ViewData["Title"] = "مخزون الدم | Blood Inventory";
            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);
            ViewBag.Components = await _db.BloodComponents.ToListAsync();

            return View(vm);
        }

        // POST /Inventory/Discard
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Discard(int id, string reason)
        {
            var unit = await _db.InventoryUnits.FindAsync(id);
            if (unit == null) return NotFound();

            unit.Status = "Expired";
            unit.DiscardReason = reason;
            await _db.SaveChangesAsync();

            TempData["Success"] = "تم حذف الوحدة | Unit discarded";
            return RedirectToAction(nameof(Index));
        }
    }
}