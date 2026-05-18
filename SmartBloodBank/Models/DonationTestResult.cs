namespace SmartBloodBank.Models
{
    public class DonationTestResult
    {
        public int Id { get; set; }

        public int DonationId { get; set; }
        public Donation Donation { get; set; } = null!;

        public int TestCatalogId { get; set; }
        public TestCatalog TestCatalog { get; set; } = null!;

        public string Result { get; set; } = null!; // Negative / Positive
        public string? ResultValue { get; set; }

        public DateTime TestDate { get; set; }

        public int LabUserId { get; set; }
        public User LabUser { get; set; } = null!;

        public string? Notes { get; set; }

    }
}
