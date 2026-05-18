namespace SmartBloodBank.Models
{
    public class BloodRequest
    {
        public int Id { get; set; }

        public int HospitalId { get; set; }
        public Hospital Hospital { get; set; } = null!;

        public int RequestedByUserId { get; set; }
        public User RequestedByUser { get; set; } = null!;

        public DateTime RequestDate { get; set; }

        public string Priority { get; set; } = null!; // Normal / Urgent
        public string Status { get; set; } = null!;

        public string? Notes { get; set; }

        public ICollection<BloodRequestItem> Items { get; set; } = new List<BloodRequestItem>();
    }

}
