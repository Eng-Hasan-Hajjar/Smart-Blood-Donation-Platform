namespace SmartBloodBank.Models
{
    public class BloodRequestItem
    {
        public int Id { get; set; }

        public int BloodRequestId { get; set; }
        public BloodRequest BloodRequest { get; set; } = null!;

        public int BloodComponentId { get; set; }
        public BloodComponent BloodComponent { get; set; } = null!;

        public string BloodGroup { get; set; } = null!;
        public string RhFactor { get; set; } = null!;

        public int QuantityUnits { get; set; }
    }

}
