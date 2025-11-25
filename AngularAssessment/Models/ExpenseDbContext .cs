using AngularAssessment.Models;
using Microsoft.EntityFrameworkCore;

namespace AngularAssessment.Models
{
    public class ExpenseDbContext : DbContext
    {
        public ExpenseDbContext(DbContextOptions<ExpenseDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Claim> Claims { get; set; }
        public DbSet<Approval> Approvals { get; set; }
        public DbSet<Reimbursement> Reimbursements { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Claim>()
                .HasOne(c => c.User)
                .WithMany(u => u.Claims)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Approval>()
                .HasOne(a => a.Claim)
                .WithOne(c => c.Approval)
                .HasForeignKey<Approval>(a => a.ClaimId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Approval>()
                .HasOne(a => a.ApprovedByUser)
                .WithMany(u => u.Approvals)
                .HasForeignKey(a => a.ApprovedBy)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reimbursement>()
                .HasOne(r => r.Claim)
                .WithOne(c => c.Reimbursement)
                .HasForeignKey<Reimbursement>(r => r.ClaimId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Reimbursement>()
                .HasOne(r => r.ProcessedByUser)
                .WithMany(u => u.Reimbursements)
                .HasForeignKey(r => r.ProcessedBy)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Claim>()
                .Property(c => c.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Reimbursement>()
                .Property(r => r.Amount)
                .HasPrecision(18, 2);
        }

    }

}
