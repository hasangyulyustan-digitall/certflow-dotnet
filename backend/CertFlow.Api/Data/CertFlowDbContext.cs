using CertFlow.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CertFlow.Api.Data;

public class CertFlowDbContext(DbContextOptions<CertFlowDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Certificate> Certificates => Set<Certificate>();
    public DbSet<EmployeeCertification> EmployeeCertifications => Set<EmployeeCertification>();
    public DbSet<Claim> Claims => Set<Claim>();
    public DbSet<Evidence> Evidence => Set<Evidence>();
    public DbSet<ApprovalStep> ApprovalSteps => Set<ApprovalStep>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<AppUser>().HasIndex(x => x.Email).IsUnique();
        builder.Entity<Certificate>().Property(x => x.DefaultExamCost).HasPrecision(12, 2);
        builder.Entity<Certificate>().Property(x => x.BonusAmount).HasPrecision(12, 2);
        builder.Entity<Claim>().Property(x => x.Amount).HasPrecision(12, 2);
        builder.Entity<Claim>().HasMany(x => x.Evidence).WithOne(x => x.Claim).HasForeignKey(x => x.ClaimId);
        builder.Entity<Claim>().HasMany(x => x.ApprovalSteps).WithOne(x => x.Claim).HasForeignKey(x => x.ClaimId);
        builder.Entity<EmployeeCertification>()
            .HasOne(x => x.Employee).WithMany().HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
    }
}
