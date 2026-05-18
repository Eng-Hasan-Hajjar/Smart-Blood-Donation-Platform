namespace SmartBloodBank.Models
{
    public class Issue
    {
        public int Id { get; set; }

        public int BloodRequestId { get; set; }
        public BloodRequest BloodRequest { get; set; } = null!;

        public int? IssuedByUserId { get; set; }
        public User? IssuedByUser { get; set; } = null!;

        public DateTime IssueDate { get; set; }

        public string? Notes { get; set; }

        public ICollection<IssueItem> Items { get; set; } = new List<IssueItem>();
    }

}
