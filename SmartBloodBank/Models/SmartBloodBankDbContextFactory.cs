using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SmartBloodBank.Models
{
    public class SmartBloodBankDbContextFactory
        : IDesignTimeDbContextFactory<SmartBloodBankDbContext>
    {
        public SmartBloodBankDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder =
                new DbContextOptionsBuilder<SmartBloodBankDbContext>();

            optionsBuilder.UseSqlServer(
                "Server=.;Database=SmartBloodBankDB;Trusted_Connection=True;TrustServerCertificate=True"
            );

            return new SmartBloodBankDbContext(optionsBuilder.Options);
        }
    }
}
