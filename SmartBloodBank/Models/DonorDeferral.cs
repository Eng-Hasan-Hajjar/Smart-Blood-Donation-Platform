namespace SmartBloodBank.Models
{
    public class DonorDeferral
    {
        public int Id { get; set; }

        public int DonorId { get; set; }
        public Donor Donor { get; set; } = null!;

        public string DeferralType { get; set; } = null!; // Temporary / Permanent
        public string Reason { get; set; } = null!;

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public int CreatedByUserId { get; set; }
        public User CreatedByUser { get; set; } = null!;
    }
}
