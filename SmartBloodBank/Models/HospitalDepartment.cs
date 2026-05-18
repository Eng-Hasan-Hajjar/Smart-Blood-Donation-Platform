namespace SmartBloodBank.Models
{
    public class HospitalDepartment
    {
        public int Id { get; set; }

        public int HospitalId { get; set; }
        public Hospital Hospital { get; set; } = null!;

        public string Name { get; set; } = null!;
        public string? Phone { get; set; }
    }

}
