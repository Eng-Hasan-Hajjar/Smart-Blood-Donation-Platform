namespace SmartBloodBank.Models
{
    public class BloodComponent
    {
        public int Id { get; set; }

        public string Code { get; set; } = null!; // RBC, Plasma, Platelets
        public string Name { get; set; } = null!;

        public int DefaultShelfLifeDays { get; set; }
    }

}
