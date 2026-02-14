using _02.BulkImport.Models;

namespace _02.BulkImport.Data;

/// <summary>
/// Repository interface for offer data operations.
/// Abstracts database operations to support multiple database providers.
/// </summary>
public interface IOfferRepository
{
    /// <summary>
    /// Ensures the database and tables are created.
    /// </summary>
    Task EnsureDatabaseCreatedAsync();

    /// <summary>
    /// Begins a new database transaction.
    /// </summary>
    Task BeginTransactionAsync();

    /// <summary>
    /// Commits the current transaction.
    /// </summary>
    Task CommitTransactionAsync();

    /// <summary>
    /// Rolls back the current transaction.
    /// </summary>
    Task RollbackTransactionAsync();

    /// <summary>
    /// Inserts a batch of offers into the database.
    /// </summary>
    /// <param name="offers">Collection of offers to insert.</param>
    /// <returns>Number of records inserted.</returns>
    Task<int> InsertBatchAsync(IEnumerable<OfferEntity> offers);

    /// <summary>
    /// Upserts a batch of offers (updates existing, inserts new).
    /// </summary>
    /// <param name="offers">Collection of offers to upsert.</param>
    /// <param name="forceUpdate">If true, forces UPDATE even when values haven't changed.</param>
    /// <returns>Number of records affected.</returns>
    Task<int> UpsertBatchAsync(IEnumerable<OfferEntity> offers, bool forceUpdate = false);

    /// <summary>
    /// Clears the change tracker to free memory.
    /// </summary>
    void ClearChangeTracker();
}

