namespace SmartBloodBank.Models
{
    public class InventoryUnit
    {
        public int Id { get; set; }

        public string UnitNumber { get; set; } = null!;

        public int DonationId { get; set; }
        public Donation Donation { get; set; } = null!;

        public int BloodComponentId { get; set; }
        public BloodComponent BloodComponent { get; set; } = null!;

        public string BloodGroup { get; set; } = null!;
        public string RhFactor { get; set; } = null!;

        public int VolumeMl { get; set; }

        public DateTime CollectedDate { get; set; }
        public DateTime ExpiryDate { get; set; }

        public string Status { get; set; } = null!; // Available, Issued, Expired

        public string? StorageLocation { get; set; }
        public string? DiscardReason { get; set; }
    }

}
