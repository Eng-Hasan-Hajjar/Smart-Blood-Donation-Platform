namespace SmartBloodBank.Models
{
    public class DonationSession
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;
        public string Location { get; set; } = null!;
        public DateTime SessionDate { get; set; }

        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }

        public int ManagedByUserId { get; set; }
        public User ManagedByUser { get; set; } = null!;

        public string? Notes { get; set; }

        public ICollection<Donation> Donations { get; set; } = new List<Donation>();


    }
}
