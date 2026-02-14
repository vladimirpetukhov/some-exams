using _02.BulkImport.Models;

namespace _02.BulkImport.Services;

/// <summary>
/// Service interface for reading and parsing CSV files.
/// </summary>
public interface ICsvReaderService
{
    /// <summary>
    /// Reads offers from a CSV file asynchronously using streaming.
    /// </summary>
    /// <param name="filePath">Path to the CSV file.</param>
    /// <param name="delimiter">CSV delimiter character.</param>
    /// <returns>Async enumerable of offer entities.</returns>
    IAsyncEnumerable<OfferEntity> ReadOffersAsync(string filePath, char delimiter);
}

