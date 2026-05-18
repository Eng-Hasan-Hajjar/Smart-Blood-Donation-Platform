// =====================================================================
// FILE LOCATION: Controllers/DashboardController.cs
// CREATE this file in the Controllers folder
// =====================================================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBloodBank.Models;
using SmartBloodBank.ViewModels;

namespace SmartBloodBank.Controllers
{
    public class DashboardController : Controller
    {
        private readonly SmartBloodBankDbContext _db;
        public DashboardController(SmartBloodBankDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var expiryWarning = today.AddDays(7);

            var vm = new DashboardViewModel
            {
                TotalDonors = await _db.Donors.CountAsync(d => d.IsActive),
                TotalDonations = await _db.Donations.CountAsync(),
                AvailableUnits = await _db.InventoryUnits.CountAsync(u => u.Status == "Available"),
                PendingRequests = await _db.BloodRequests.CountAsync(r => r.Status == "Pending"),
                UrgentRequests = await _db.BloodRequests.CountAsync(r => r.Status == "Pending" && r.Priority == "Urgent"),
                ExpiringUnits = await _db.InventoryUnits.CountAsync(u => u.Status == "Available" && u.ExpiryDate <= expiryWarning),
                DonationsThisMonth = await _db.Donations.CountAsync(d => d.DonationDate.Month == today.Month && d.DonationDate.Year == today.Year),

                RecentDonations = await _db.Donations
                    .Include(d => d.Donor)
                    .OrderByDescending(d => d.DonationDate)
                    .Take(8)
                    .Select(d => new RecentDonationDto
                    {
                        Id = d.Id,
                        DonorName = d.Donor.FullName,
                        BloodGroup = d.Donor.BloodGroup + d.Donor.RhFactor,
                        DonationType = d.DonationType,
                        VolumeMl = d.VolumeMl,
                        Status = d.Status,
                        DonationDate = d.DonationDate,
                    })
                    .ToListAsync(),

                PendingRequestsList = await _db.BloodRequests
                    .Include(r => r.Hospital)
                    .Include(r => r.Items)
                    .Where(r => r.Status == "Pending")
                    .OrderBy(r => r.Priority == "Urgent" ? 0 : 1)
                    .ThenBy(r => r.RequestDate)
                    .Take(5)
                    .ToListAsync(),

                BloodGroupInventory = await _db.InventoryUnits
                    .Where(u => u.Status == "Available")
                    .GroupBy(u => u.BloodGroup + u.RhFactor)
                    .Select(g => new BloodGroupStat { BloodGroup = g.Key, Count = g.Count() })
                    .OrderBy(x => x.BloodGroup)
                    .ToListAsync(),
            };

            ViewData["Title"] = "لوحة التحكم | Dashboard";
            return View(vm);
        }
    }
}