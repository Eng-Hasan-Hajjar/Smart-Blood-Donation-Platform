namespace SmartBloodBank.Models
{
    public class TestCatalog
    {
        public int Id { get; set; }

        public string TestCode { get; set; } = null!;
        public string TestName { get; set; } = null!;

        public bool IsRequired { get; set; }

    }
}
