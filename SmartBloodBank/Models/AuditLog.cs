namespace SmartBloodBank.Models
{
    public class AuditLog
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public string Action { get; set; } = null!;
        public string EntityName { get; set; } = null!;
        public int EntityId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? Details { get; set; }
    }

}
