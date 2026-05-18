using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
using SmartBloodBank.Models;
namespace SmartBloodBank.Models
{

    public class SmartBloodBankDbContext : DbContext
    {
        public SmartBloodBankDbContext(
             DbContextOptions<SmartBloodBankDbContext> options
         ) : base(options)
        {
        }


        public DbSet<User> Users => Set<User>();
        public DbSet<Donor> Donors => Set<Donor>();
        public DbSet<DonorDeferral> DonorDeferrals => Set<DonorDeferral>();
        public DbSet<DonationSession> DonationSessions => Set<DonationSession>();
        public DbSet<Donation> Donations => Set<Donation>();
        public DbSet<TestCatalog> TestCatalogs => Set<TestCatalog>();
        public DbSet<DonationTestResult> DonationTestResults => Set<DonationTestResult>();
        public DbSet<BloodComponent> BloodComponents => Set<BloodComponent>();
        public DbSet<InventoryUnit> InventoryUnits => Set<InventoryUnit>();
        public DbSet<Hospital> Hospitals => Set<Hospital>();
        public DbSet<HospitalDepartment> HospitalDepartments => Set<HospitalDepartment>();
        public DbSet<BloodRequest> BloodRequests => Set<BloodRequest>();
        public DbSet<BloodRequestItem> BloodRequestItems => Set<BloodRequestItem>();
        public DbSet<Issue> Issues => Set<Issue>();
        public DbSet<IssueItem> IssueItems => Set<IssueItem>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== User =====
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // ===== Donor =====
            modelBuilder.Entity<Donor>()
                .HasMany(d => d.Donations)
                .WithOne(dn => dn.Donor)
                .HasForeignKey(dn => dn.DonorId)
                .OnDelete(DeleteBehavior.Cascade);

            // ===== Donor Deferral =====
            modelBuilder.Entity<DonorDeferral>()
                .HasOne(dd => dd.Donor)
                .WithMany()
                .HasForeignKey(dd => dd.DonorId);

            modelBuilder.Entity<DonorDeferral>()
                .HasOne(dd => dd.CreatedByUser)
                .WithMany()
                .HasForeignKey(dd => dd.CreatedByUserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ===== Donation Session =====
            modelBuilder.Entity<DonationSession>()
                .HasMany(ds => ds.Donations)
                .WithOne(d => d.Session)
                .HasForeignKey(d => d.SessionId)
                .OnDelete(DeleteBehavior.SetNull);

            // ===== Donation =====
            modelBuilder.Entity<Donation>()
                .HasMany(d => d.TestResults)
                .WithOne(tr => tr.Donation)
                .HasForeignKey(tr => tr.DonationId);

            modelBuilder.Entity<Donation>()
                .HasMany(d => d.InventoryUnits)
                .WithOne(iu => iu.Donation)
                .HasForeignKey(iu => iu.DonationId);

            modelBuilder.Entity<Donation>()
                .Property(d => d.Hemoglobin)
                .HasPrecision(5, 2);

            modelBuilder.Entity<Donor>()
                .Property(d => d.WeightKg)
                .HasPrecision(6, 2);


            // ===== Donation - CreatedByUser =====
            modelBuilder.Entity<Donation>()
                .HasOne(d => d.CreatedByUser)
                .WithMany()                           // بدون collection في User إذا لم تكن موجودة
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.NoAction);   // ← الأهم هنا



            // ===== Test Results =====
            modelBuilder.Entity<DonationTestResult>()
                .HasOne(tr => tr.TestCatalog)
                .WithMany()
                .HasForeignKey(tr => tr.TestCatalogId);

            // ===== Inventory Unit =====
            modelBuilder.Entity<InventoryUnit>()
                .HasIndex(i => i.UnitNumber)
                .IsUnique();

            modelBuilder.Entity<InventoryUnit>()
                .HasOne(i => i.BloodComponent)
                .WithMany()
                .HasForeignKey(i => i.BloodComponentId);

            // ===== Hospital =====
            modelBuilder.Entity<Hospital>()
                .HasMany(h => h.Departments)
                .WithOne(d => d.Hospital)
                .HasForeignKey(d => d.HospitalId);

            // ===== Blood Request =====
            modelBuilder.Entity<BloodRequest>()
                .HasMany(br => br.Items)
                .WithOne(i => i.BloodRequest)
                .HasForeignKey(i => i.BloodRequestId);

            modelBuilder.Entity<BloodRequest>()
                .HasOne(br => br.Hospital)
                .WithMany()
                .HasForeignKey(br => br.HospitalId);

            // ===== Request Items =====
            modelBuilder.Entity<BloodRequestItem>()
                .HasOne(i => i.BloodComponent)
                .WithMany()
                .HasForeignKey(i => i.BloodComponentId);

            // ===== Issue =====
            modelBuilder.Entity<Issue>()
                .HasOne(i => i.BloodRequest)
                .WithMany()                             // ← بدون (br => br.Issues)
                .HasForeignKey(i => i.BloodRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Issue>()
                .HasOne(i => i.IssuedByUser)
                .WithMany()                             // ← بدون (u => u.Issues)
                .HasForeignKey(i => i.IssuedByUserId)
                .OnDelete(DeleteBehavior.Restrict);     // أو NoAction



            // ===== Issue Item =====
            modelBuilder.Entity<IssueItem>()
                .HasOne(ii => ii.InventoryUnit)
                .WithMany()
                .HasForeignKey(ii => ii.InventoryUnitId);

            // ===== Notification =====
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId);

            // ===== Audit Log =====
            modelBuilder.Entity<AuditLog>()
                .HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.UserId);
        }
    }
}
