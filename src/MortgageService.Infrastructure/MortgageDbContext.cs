using Microsoft.EntityFrameworkCore;
using MortgageService.Domain.Entities;

namespace MortgageService.Infrastructure;

public class MortgageDbContext : DbContext
{
    public MortgageDbContext(DbContextOptions<MortgageDbContext> options) : base(options) { }
    public DbSet<MortgageApplication> Applications => Set<MortgageApplication>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<MortgageApplication>(e =>
        {
            e.ToTable("MortgageApplications");
            e.HasKey(x => x.Id);
            e.Property(x => x.ApplicantFullName).HasMaxLength(120).IsRequired();
            e.Property(x => x.IncomeAnnual).HasColumnType("decimal(18,2)");
            e.Property(x => x.PropertyValue).HasColumnType("decimal(18,2)");
            e.Property(x => x.DownPayment).HasColumnType("decimal(18,2)");
            e.Property(x => x.InterestRate).HasColumnType("decimal(6,4)");
            e.Property(x => x.Status).HasConversion<int>();
        });
    }
}
