namespace SmartBloodBank.Models
{
    public class Donation
    {
        public int Id { get; set; }

        public int DonorId { get; set; }
        public Donor Donor { get; set; } = null!;

        public int? SessionId { get; set; }
        public DonationSession? Session { get; set; }

        public DateTime DonationDate { get; set; }
        public string DonationType { get; set; } = null!; // WholeBlood / Apheresis

        public int VolumeMl { get; set; }
        public decimal? Hemoglobin { get; set; }

        public string Status { get; set; } = null!; // PendingTests / Approved / Rejected

        public int? CreatedByUserId { get; set; }
        public User? CreatedByUser { get; set; } = null!;

        public string? Notes { get; set; }

        public ICollection<DonationTestResult> TestResults { get; set; } = new List<DonationTestResult>();
        public ICollection<InventoryUnit> InventoryUnits { get; set; } = new List<InventoryUnit>();


    }
}
