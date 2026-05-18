// =====================================================================
// FILE LOCATION: ViewModels/AllViewModels.cs
// CREATE this file in the ViewModels folder
// (You can also split into separate files if you prefer)
// =====================================================================
using System.ComponentModel.DataAnnotations;
using SmartBloodBank.Models;

namespace SmartBloodBank.ViewModels
{
    // ═════════════════════════════════════════════════════════════════
    // DASHBOARD
    // ═════════════════════════════════════════════════════════════════
    public class DashboardViewModel
    {
        public int TotalDonors { get; set; }
        public int TotalDonations { get; set; }
        public int AvailableUnits { get; set; }
        public int PendingRequests { get; set; }
        public int UrgentRequests { get; set; }
        public int ExpiringUnits { get; set; }
        public int DonationsThisMonth { get; set; }
        public List<RecentDonationDto> RecentDonations { get; set; } = new();
        public List<BloodRequest> PendingRequestsList { get; set; } = new();
        public List<BloodGroupStat> BloodGroupInventory { get; set; } = new();
    }

    public class RecentDonationDto
    {
        public int Id { get; set; }
        public string DonorName { get; set; } = "";
        public string BloodGroup { get; set; } = "";
        public string DonationType { get; set; } = "";
        public int VolumeMl { get; set; }
        public string Status { get; set; } = "";
        public DateTime DonationDate { get; set; }
    }

    public class BloodGroupStat
    {
        public string BloodGroup { get; set; } = "";
        public int Count { get; set; }
    }

    // ═════════════════════════════════════════════════════════════════
    // DONORS
    // ═════════════════════════════════════════════════════════════════
    public class DonorCreateVm
    {
        [Required(ErrorMessage = "الاسم مطلوب | Name is required")]
        [StringLength(100)]
        public string FullName { get; set; } = "";

        public string? NationalId { get; set; }

        [Required(ErrorMessage = "الجنس مطلوب")]
        public string Gender { get; set; } = "";

        [Required(ErrorMessage = "تاريخ الميلاد مطلوب")]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "الهاتف مطلوب")]
        [Phone]
        public string Phone { get; set; } = "";

        public string? Address { get; set; }

        [Required(ErrorMessage = "فصيلة الدم مطلوبة")]
        public string BloodGroup { get; set; } = "";

        [Required(ErrorMessage = "عامل ريسوس مطلوب")]
        public string RhFactor { get; set; } = "";

        [Required]
        [Range(30, 300, ErrorMessage = "الوزن يجب أن يكون بين 30 و 300 كجم")]
        public decimal WeightKg { get; set; }

        public string? Notes { get; set; }
    }

    // ═════════════════════════════════════════════════════════════════
    // DONATIONS
    // ═════════════════════════════════════════════════════════════════
    public class DonationCreateVm
    {
        [Required]
        public int DonorId { get; set; }

        public int? SessionId { get; set; }

        [Required]
        public DateTime DonationDate { get; set; } = DateTime.Today;

        [Required]
        public string DonationType { get; set; } = "WholeBlood";

        [Required]
        [Range(100, 1000)]
        public int VolumeMl { get; set; } = 450;

        public decimal? Hemoglobin { get; set; }

        public int? CreatedByUserId { get; set; }

        public string? Notes { get; set; }

        // For display only
        public string? DonorName { get; set; }
    }

    // ═════════════════════════════════════════════════════════════════
    // INVENTORY
    // ═════════════════════════════════════════════════════════════════
    public class InventoryIndexVm
    {
        public List<InventoryUnit> Units { get; set; } = new();
        public string? SearchTerm { get; set; }
        public string? BloodGroupFilter { get; set; }
        public string? ComponentFilter { get; set; }
        public string? StatusFilter { get; set; }
        public int Total { get; set; }
        public int AvailableCount { get; set; }
        public int ExpiringCount { get; set; }
        public List<BloodGroupStat> ByGroup { get; set; } = new();
    }

    // ═════════════════════════════════════════════════════════════════
    // BLOOD REQUESTS
    // ═════════════════════════════════════════════════════════════════
    public class BloodRequestCreateVm
    {
        [Required]
        public int HospitalId { get; set; }

        public int? DepartmentId { get; set; }

        [Required]
        public int RequestedByUserId { get; set; }

        [Required]
        public DateTime RequestDate { get; set; } = DateTime.Today;

        [Required]
        public string Priority { get; set; } = "Normal";

        public string? Notes { get; set; }

        // Items
        public List<BloodRequestItemVm> Items { get; set; } = new() { new BloodRequestItemVm() };
    }

    public class BloodRequestItemVm
    {
        public int BloodComponentId { get; set; }
        public string BloodGroup { get; set; } = "";
        public string RhFactor { get; set; } = "";
        public int QuantityUnits { get; set; } = 1;
    }

    // ═════════════════════════════════════════════════════════════════
    // LAB
    // ═════════════════════════════════════════════════════════════════
    public class LabTestVm
    {
        public int DonationId { get; set; }
        public string? DonorName { get; set; }
        public List<TestResultEntryVm> Results { get; set; } = new();
    }

    public class TestResultEntryVm
    {
        public int TestCatalogId { get; set; }
        public string TestName { get; set; } = "";
        public bool IsRequired { get; set; }

        [Required]
        public string Result { get; set; } = "Negative";
        public string? ResultValue { get; set; }
        public string? Notes { get; set; }
        public DateTime TestDate { get; set; } = DateTime.Today;
        public int LabUserId { get; set; }
    }

    // ═════════════════════════════════════════════════════════════════
    // HOSPITALS
    // ═════════════════════════════════════════════════════════════════
    public class HospitalCreateVm
    {
        [Required(ErrorMessage = "اسم المستشفى مطلوب")]
        public string Name { get; set; } = "";
        [Required]
        public string City { get; set; } = "";
        [Required]
        public string Address { get; set; } = "";
        [Required, Phone]
        public string Phone { get; set; } = "";
        public bool IsActive { get; set; } = true;
    }
}