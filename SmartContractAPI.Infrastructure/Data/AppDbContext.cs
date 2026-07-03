using Microsoft.EntityFrameworkCore;
using SmartContractAPI.Core.Entities;

namespace SmartContractAPI.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // SQL'de oluşturulacak tablolarımız
    public DbSet<Company> Companies { get; set; }
    public DbSet<B2bDocument> Documents { get; set; }
    public DbSet<FinancialHealthScore> FinancialScores { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Tablo ilişkileri ve kısıtlamalar (Fluent API)
        modelBuilder.Entity<Company>()
            .HasMany(c => c.Documents)
            .WithOne(d => d.Company)
            .HasForeignKey(d => d.CompanyId);

        modelBuilder.Entity<Company>()
            .HasMany(c => c.FinancialScores)
            .WithOne(f => f.Company)
            .HasForeignKey(f => f.CompanyId);
            
        // Finansal skorlar için hassasiyet ayarı (Örn: 99.99)
        modelBuilder.Entity<FinancialHealthScore>()
            .Property(f => f.AltmanZScore)
            .HasColumnType("decimal(18,2)");
            
        modelBuilder.Entity<FinancialHealthScore>()
            .Property(f => f.SpringateScore)
            .HasColumnType("decimal(18,2)");
            
        modelBuilder.Entity<FinancialHealthScore>()
            .Property(f => f.EsgPerformanceScore)
            .HasColumnType("decimal(18,2)");
    }
}