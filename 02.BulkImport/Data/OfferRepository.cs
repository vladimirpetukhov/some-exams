using _02.BulkImport.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace _02.BulkImport.Data;

/// <summary>
/// Repository implementation for offer data operations.
/// Works with any database provider configured in DbContext.
/// </summary>
public class OfferRepository : IOfferRepository
{
    private readonly OffersDbContext _context;
    private IDbContextTransaction? _transaction;

    public OfferRepository(OffersDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task EnsureDatabaseCreatedAsync()
    {
        await _context.Database.EnsureCreatedAsync();
    }

    /// <inheritdoc />
    public async Task RecreateDatabaseAsync()
    {
        await _context.Database.EnsureDeletedAsync();
        await _context.Database.EnsureCreatedAsync();
    }

    /// <inheritdoc />
    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    /// <inheritdoc />
    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    /// <inheritdoc />
    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    /// <inheritdoc />
    public async Task<int> InsertBatchAsync(IEnumerable<OfferEntity> offers)
    {
        await _context.Offers.AddRangeAsync(offers);
        var count = await _context.SaveChangesAsync();
        return count;
    }

    /// <inheritdoc />
    public async Task<int> UpsertBatchAsync(IEnumerable<OfferEntity> offers, bool forceUpdate = false)
    {
        var offersList = offers.ToList();
        var offerIds = offersList.Select(o => o.OfferId).ToList();

        var existingOffers = await _context.Offers
            .AsTracking()
            .Where(o => offerIds.Contains(o.OfferId))
            .ToDictionaryAsync(o => o.OfferId);

        var toInsert = new List<OfferEntity>();
        var updatedCount = 0;

        foreach (var offer in offersList)
        {
            if (existingOffers.TryGetValue(offer.OfferId, out var existing))
            {
                existing.MonthlyFee = offer.MonthlyFee;
                existing.NewContractsForMonth = offer.NewContractsForMonth;
                existing.SameContractsForMonth = offer.SameContractsForMonth;
                existing.CancelledContractsForMonth = offer.CancelledContractsForMonth;

                if (forceUpdate)
                {
                    _context.Entry(existing).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                }

                updatedCount++;
            }
            else
            {
                toInsert.Add(offer);
            }
        }

        if (toInsert.Any())
        {
            await _context.Offers.AddRangeAsync(toInsert);
        }

        var dbAffected = await _context.SaveChangesAsync();

        var totalProcessed = updatedCount + toInsert.Count;

        if (forceUpdate)
        {
            return totalProcessed;  // Return total because all were processed
        }
        else
        {
            return dbAffected;  // Return only actual DB changes
        }
    }

    /// <inheritdoc />
    public void ClearChangeTracker()
    {
        _context.ChangeTracker.Clear();
    }

    /// <inheritdoc />
    public async Task<int> GetCountAsync()
    {
        return await _context.Offers.CountAsync();
    }
}

