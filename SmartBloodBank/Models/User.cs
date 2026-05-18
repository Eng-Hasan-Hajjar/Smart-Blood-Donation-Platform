namespace SmartBloodBank.Models
{
    public class User
    {

        public int Id { get; set; }

        public string FullName { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;

        public string Role { get; set; } = null!; // Admin, Staff, Lab, HospitalUser

        public DateTime CreatedAt { get; set; } = DateTime.Now;



        public ICollection<Issue> Issues { get; set; } = new List<Issue>();
    }
}
