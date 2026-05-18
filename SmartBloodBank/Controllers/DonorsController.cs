// =====================================================================
// FILE LOCATION: Controllers/DonorsController.cs
// CREATE this file in the Controllers folder
// =====================================================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBloodBank.Models;
using SmartBloodBank.ViewModels;

namespace SmartBloodBank.Controllers
{
    public class DonorsController : Controller
    {
        private readonly SmartBloodBankDbContext _db;
        public DonorsController(SmartBloodBankDbContext db) => _db = db;

        // GET /Donors
        public async Task<IActionResult> Index(string? search, string? bloodGroup, string? status, int page = 1)
        {
            const int pageSize = 15;
            var q = _db.Donors.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(d => d.FullName.Contains(search) || (d.NationalId != null && d.NationalId.Contains(search)) || d.Phone.Contains(search));

            if (!string.IsNullOrWhiteSpace(bloodGroup))
                q = q.Where(d => d.BloodGroup == bloodGroup);

            if (status == "active") q = q.Where(d => d.IsActive);
            if (status == "inactive") q = q.Where(d => !d.IsActive);

            var total = await q.CountAsync();
            var donors = await q.OrderBy(d => d.FullName)
                                .Skip((page - 1) * pageSize)
                                .Take(pageSize)
                                .ToListAsync();

            ViewData["Title"] = "المتبرعون | Donors";
            ViewData["Search"] = search;
            ViewData["BloodGroup"] = bloodGroup;
            ViewData["Status"] = status;
            ViewBag.Total = total;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);

            return View(donors);
        }

        // GET /Donors/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var donor = await _db.Donors
                .Include(d => d.Donations.OrderByDescending(x => x.DonationDate))
                .FirstOrDefaultAsync(d => d.Id == id);

            if (donor == null) return NotFound();

            var deferrals = await _db.DonorDeferrals
                .Where(dd => dd.DonorId == id)
                .OrderByDescending(dd => dd.StartDate)
                .ToListAsync();

            ViewData["Title"] = donor.FullName;
            ViewData["Breadcrumb"] = $"<a href='/Donors'>المتبرعون</a> <span class='breadcrumb-sep'>›</span> {donor.FullName}";
            ViewBag.Deferrals = deferrals;
            return View(donor);
        }

        // GET /Donors/Create
        public IActionResult Create()
        {
            ViewData["Title"] = "تسجيل متبرع جديد | Register Donor";
            ViewData["Breadcrumb"] = "<a href='/Donors'>المتبرعون</a> <span class='breadcrumb-sep'>›</span> تسجيل جديد";
            return View(new DonorCreateVm());
        }

        // POST /Donors/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DonorCreateVm vm)
        {
            // Check unique national ID
            if (!string.IsNullOrWhiteSpace(vm.NationalId))
            {
                var exists = await _db.Donors.AnyAsync(d => d.NationalId == vm.NationalId);
                if (exists) ModelState.AddModelError("NationalId", "رقم الهوية مستخدم مسبقاً. National ID already exists.");
            }

            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "تسجيل متبرع جديد | Register Donor";
                return View(vm);
            }

            var donor = new Donor
            {
                FullName = vm.FullName,
                NationalId = vm.NationalId,
                Gender = vm.Gender,
                BirthDate = vm.BirthDate,
                Phone = vm.Phone,
                Address = vm.Address,
                BloodGroup = vm.BloodGroup,
                RhFactor = vm.RhFactor,
                WeightKg = vm.WeightKg,
                IsActive = true,
                Notes = vm.Notes,
            };

            _db.Donors.Add(donor);
            await _db.SaveChangesAsync();
            TempData["Success"] = "تم تسجيل المتبرع بنجاح | Donor registered successfully";
            return RedirectToAction(nameof(Details), new { id = donor.Id });
        }

        // GET /Donors/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var donor = await _db.Donors.FindAsync(id);
            if (donor == null) return NotFound();

            var vm = new DonorCreateVm
            {
                FullName = donor.FullName,
                NationalId = donor.NationalId,
                Gender = donor.Gender,
                BirthDate = donor.BirthDate,
                Phone = donor.Phone,
                Address = donor.Address,
                BloodGroup = donor.BloodGroup,
                RhFactor = donor.RhFactor,
                WeightKg = donor.WeightKg,
                Notes = donor.Notes,
            };

            ViewData["Title"] = $"تعديل: {donor.FullName}";
            ViewData["Breadcrumb"] = $"<a href='/Donors'>المتبرعون</a> <span class='breadcrumb-sep'>›</span> <a href='/Donors/Details/{id}'>{donor.FullName}</a> <span class='breadcrumb-sep'>›</span> تعديل";
            ViewBag.DonorId = id;
            return View(vm);
        }

        // POST /Donors/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DonorCreateVm vm)
        {
            if (!ModelState.IsValid) { ViewBag.DonorId = id; return View(vm); }

            var donor = await _db.Donors.FindAsync(id);
            if (donor == null) return NotFound();

            donor.FullName = vm.FullName; donor.NationalId = vm.NationalId;
            donor.Gender = vm.Gender; donor.BirthDate = vm.BirthDate;
            donor.Phone = vm.Phone; donor.Address = vm.Address;
            donor.BloodGroup = vm.BloodGroup; donor.RhFactor = vm.RhFactor;
            donor.WeightKg = vm.WeightKg; donor.Notes = vm.Notes;

            await _db.SaveChangesAsync();
            TempData["Success"] = "تم تحديث بيانات المتبرع | Donor updated successfully";
            return RedirectToAction(nameof(Details), new { id });
        }

        // POST /Donors/Delete/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var donor = await _db.Donors.FindAsync(id);
            if (donor == null) return NotFound();
            donor.IsActive = false; // Soft delete
            await _db.SaveChangesAsync();
            TempData["Success"] = "تم إلغاء تفعيل المتبرع | Donor deactivated";
            return RedirectToAction(nameof(Index));
        }

        // POST /Donors/RecordDeferral
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> RecordDeferral(DonorDeferral model)
        {
            if (ModelState.IsValid)
            {
                _db.DonorDeferrals.Add(model);
                if (model.DeferralType == "Permanent")
                {
                    var donor = await _db.Donors.FindAsync(model.DonorId);
                    if (donor != null) donor.IsActive = false;
                }
                await _db.SaveChangesAsync();
                TempData["Success"] = "تم تسجيل الإرجاء | Deferral recorded";
            }
            return RedirectToAction(nameof(Details), new { id = model.DonorId });
        }
    }
}