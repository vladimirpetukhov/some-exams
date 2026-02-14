using _02.BulkImport.Models;
using Microsoft.EntityFrameworkCore;

namespace _02.BulkImport.Data;

/// <summary>
/// Database context for the offers database.
/// Configures SQLite connection and entity mappings.
/// </summary>
public class OffersDbContext : DbContext
{
    private readonly string _connectionString;

    public DbSet<OfferEntity> Offers { get; set; } = null!;

    public OffersDbContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite(_connectionString);
        
        // Disable change tracking for better performance during bulk inserts
        optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<OfferEntity>(entity =>
        {
            entity.ToTable("offers");
            
            entity.HasKey(e => e.OfferId);
            
            entity.Property(e => e.OfferId)
                .HasColumnName("offerId")
                .IsRequired();

            entity.Property(e => e.MonthlyFee)
                .HasColumnName("monthlyFee")
                .HasColumnType("REAL")
                .IsRequired();

            entity.Property(e => e.NewContractsForMonth)
                .HasColumnName("newContractsForMonth")
                .IsRequired();

            entity.Property(e => e.SameContractsForMonth)
                .HasColumnName("sameContractsForMonth")
                .IsRequired();

            entity.Property(e => e.CancelledContractsForMonth)
                .HasColumnName("CancelledContractsForMonth")
                .IsRequired();
        });
    }

    /// <summary>
    /// Ensures the database and tables are created.
    /// </summary>
    public async Task EnsureDatabaseCreatedAsync()
    {
        await Database.EnsureCreatedAsync();
    }
}

