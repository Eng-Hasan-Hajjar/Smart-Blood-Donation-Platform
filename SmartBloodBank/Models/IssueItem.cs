namespace SmartBloodBank.Models
{
    public class IssueItem
    {
        public int Id { get; set; }

        public int IssueId { get; set; }
        public Issue Issue { get; set; } = null!;

        public int InventoryUnitId { get; set; }
        public InventoryUnit InventoryUnit { get; set; } = null!;
    }

}
