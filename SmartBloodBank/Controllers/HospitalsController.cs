// ==========================================================
// ملف: Controllers/HospitalsController.cs
// المجلد: SmartBloodBank/Controllers/
// ⚠ احذف المحتوى القديم والصق هذا كاملاً
// ==========================================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBloodBank.Models;
using SmartBloodBank.ViewModels;

namespace SmartBloodBank.Controllers
{
    public class HospitalsController : Controller
    {
        private readonly SmartBloodBankDbContext _db;
        public HospitalsController(SmartBloodBankDbContext db) => _db = db;

        public async Task<IActionResult> Index(string? search)
        {
            var q = _db.Hospitals.Include(h => h.Departments).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(h => h.Name.Contains(search) || h.City.Contains(search));

            ViewData["Title"] = "المستشفيات | Hospitals";
            ViewBag.Search = search ?? "";
            return View(await q.OrderBy(h => h.Name).ToListAsync());
        }

        public IActionResult Create()
        {
            ViewData["Title"] = "إضافة مستشفى | Add Hospital";
            ViewData["Breadcrumb"] = "<a href='/Hospitals'>المستشفيات</a> <span class='breadcrumb-sep'>›</span> إضافة جديد";
            return View(new HospitalCreateVm { IsActive = true });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HospitalCreateVm vm)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "إضافة مستشفى | Add Hospital";
                return View(vm);
            }

            var h = new Hospital
            {
                Name = vm.Name,
                City = vm.City,
                Address = vm.Address,
                Phone = vm.Phone,
                IsActive = vm.IsActive,
            };

            _db.Hospitals.Add(h);
            await _db.SaveChangesAsync();
            TempData["Success"] = "تمت إضافة المستشفى بنجاح | Hospital added successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var h = await _db.Hospitals
                .Include(x => x.Departments)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (h == null) return NotFound();

            var requests = await _db.BloodRequests
                .Include(r => r.Items).ThenInclude(i => i.BloodComponent)
                .Where(r => r.HospitalId == id)
                .OrderByDescending(r => r.RequestDate)
                .Take(10)
                .ToListAsync();

            ViewData["Title"] = h.Name;
            ViewData["Breadcrumb"] = $"<a href='/Hospitals'>المستشفيات</a> <span class='breadcrumb-sep'>›</span> {h.Name}";
            ViewBag.Requests = requests;
            return View(h);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDepartment(int hospitalId, string name, string? phone)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                _db.HospitalDepartments.Add(new HospitalDepartment
                {
                    HospitalId = hospitalId,
                    Name = name,
                    Phone = phone,
                });
                await _db.SaveChangesAsync();
                TempData["Success"] = "تمت إضافة القسم | Department added";
            }
            return RedirectToAction(nameof(Details), new { id = hospitalId });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var h = await _db.Hospitals.FindAsync(id);
            if (h == null) return NotFound();
            h.IsActive = !h.IsActive;
            await _db.SaveChangesAsync();
            TempData["Success"] = "تم تحديث الحالة | Status updated";
            return RedirectToAction(nameof(Index));
        }
    }
}
