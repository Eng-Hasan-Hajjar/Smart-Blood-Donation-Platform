namespace SmartBloodBank.Models
{
    public class Hospital
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string Phone { get; set; } = null!;

        public bool IsActive { get; set; } = true;

        public ICollection<HospitalDepartment> Departments { get; set; } = new List<HospitalDepartment>();
    }

}
