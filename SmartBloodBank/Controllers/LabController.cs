

// =====================================================================
// FILE LOCATION: Controllers/LabController.cs
// CREATE this file in the Controllers folder
// =====================================================================
namespace SmartBloodBank.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using SmartBloodBank.Models;
    using SmartBloodBank.ViewModels;

    public class LabController : Controller
    {
        private readonly SmartBloodBankDbContext _db;
        public LabController(SmartBloodBankDbContext db) => _db = db;

        // GET /Lab – Pending donations list
        public async Task<IActionResult> Index()
        {
            var pending = await _db.Donations
                .Include(d => d.Donor)
                .Where(d => d.Status == "PendingTests")
                .OrderBy(d => d.DonationDate)
                .ToListAsync();

            ViewData["Title"] = "المختبر | Laboratory";
            return View(pending);
        }

        // GET /Lab/EnterResults/5
        public async Task<IActionResult> EnterResults(int id)
        {
            var donation = await _db.Donations.Include(d => d.Donor).FirstOrDefaultAsync(d => d.Id == id);
            if (donation == null) return NotFound();

            var tests = await _db.TestCatalogs.ToListAsync();
            var existing = await _db.DonationTestResults.Where(r => r.DonationId == id).ToListAsync();

            var vm = new LabTestVm
            {
                DonationId = id,
                DonorName = donation.Donor.FullName,
                Results = tests.Select(t => new TestResultEntryVm
                {
                    TestCatalogId = t.Id,
                    TestName = t.TestName,
                    IsRequired = t.IsRequired,
                    Result = existing.FirstOrDefault(r => r.TestCatalogId == t.Id)?.Result ?? "Negative",
                    ResultValue = existing.FirstOrDefault(r => r.TestCatalogId == t.Id)?.ResultValue,
                    TestDate = DateTime.Today,
                }).ToList(),
            };

            ViewData["Title"] = $"نتائج فحوصات | {donation.Donor.FullName}";
            ViewData["Breadcrumb"] = $"<a href='/Lab'>المختبر</a> <span class='breadcrumb-sep'>›</span> {donation.Donor.FullName}";
            return View(vm);
        }

        // POST /Lab/SaveResults
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveResults(LabTestVm vm)
        {
            // Remove existing results
            var old = _db.DonationTestResults.Where(r => r.DonationId == vm.DonationId);
            _db.DonationTestResults.RemoveRange(old);

            // Add new results
            foreach (var r in vm.Results)
            {
                _db.DonationTestResults.Add(new DonationTestResult
                {
                    DonationId = vm.DonationId,
                    TestCatalogId = r.TestCatalogId,
                    Result = r.Result,
                    ResultValue = r.ResultValue,
                    Notes = r.Notes,
                    TestDate = r.TestDate,
                    LabUserId = r.LabUserId,
                });
            }

            // Determine final donation status
            var hasPositive = vm.Results.Any(r => r.IsRequired && r.Result == "Positive");
            var donation = await _db.Donations.FindAsync(vm.DonationId);
            if (donation != null) donation.Status = hasPositive ? "Rejected" : "Approved";

            await _db.SaveChangesAsync();
            TempData["Success"] = hasPositive
                ? "تبرع مرفوض – نتائج إيجابية | Donation Rejected"
                : "تبرع مقبول – جميع النتائج سلبية | Donation Approved";
            return RedirectToAction(nameof(Index));
        }
    }
}
