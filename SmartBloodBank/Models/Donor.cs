namespace SmartBloodBank.Models
{
    public class Donor
    {
        public int Id { get; set; }

        public string? NationalId { get; set; }
        public string FullName { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public DateTime BirthDate { get; set; }

        public string Phone { get; set; } = null!;
        public string? Address { get; set; }

        public string BloodGroup { get; set; } = null!; // A, B, AB, O
        public string RhFactor { get; set; } = null!;   // Positive, Negative

        public decimal WeightKg { get; set; }
        public DateTime? LastDonationDate { get; set; }

        public bool IsActive { get; set; } = true;
        public string? Notes { get; set; }

        public ICollection<Donation> Donations { get; set; } = new List<Donation>();
    }
}
