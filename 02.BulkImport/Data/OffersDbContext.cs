using _02.BulkImport.Models;
using Microsoft.EntityFrameworkCore;

namespace _02.BulkImport.Data;

/// <summary>
/// Database context for the offers database.
/// Supports multiple database providers (SQLite, SQL Server, PostgreSQL).
/// </summary>
public class OffersDbContext : DbContext
{
    public DbSet<OfferEntity> Offers { get; set; } = null!;

    /// <summary>
    /// Constructor for dependency injection.
    /// </summary>
    public OffersDbContext(DbContextOptions<OffersDbContext> options) : base(options)
    {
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
                .HasPrecision(18, 2)  // Works for all providers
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
}

