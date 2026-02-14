using System.Diagnostics;
using _02.BulkImport.Configuration;
using _02.BulkImport.Data;
using _02.BulkImport.Models;

namespace _02.BulkImport.Services;

/// <summary>
/// Service responsible for importing CSV data into database using EF Core.
/// Supports multiple database providers (SQLite, SQL Server, PostgreSQL).
/// Implements streaming, batching, and transaction handling for efficient bulk imports.
/// </summary>
public class CsvImportService(
    ImportConfiguration config,
    IOfferRepository repository,
    ICsvReaderService csvReader)
{
    /// <summary>
    /// Imports offers from CSV file into the database.
    /// Uses streaming to avoid loading entire file into memory.
    /// Uses batching for efficient inserts.
    /// Uses transactions for data integrity.
    /// </summary>
    public async Task<ImportResult> ImportOffersAsync()
    {
        var stopwatch = Stopwatch.StartNew();
        var result = new ImportResult();

        if (!File.Exists(config.CsvFilePath))
        {
            throw new FileNotFoundException($"CSV file not found: {config.CsvFilePath}");
        }

        await repository.EnsureDatabaseCreatedAsync();
        Log($"Database initialized successfully ({config.Provider}).");

        await repository.BeginTransactionAsync();

        try
        {
            await ProcessCsvInBatchesAsync(result);

            await repository.CommitTransactionAsync();
            Log("Transaction committed successfully.");

            result.Success = true;
        }
        catch (Exception ex)
        {
            await repository.RollbackTransactionAsync();
            Log($"Transaction rolled back due to error: {ex.Message}");
            result.Success = false;
            result.ErrorMessage = ex.Message;
            throw;
        }
        finally
        {
            stopwatch.Stop();
            result.ExecutionTimeMs = stopwatch.ElapsedMilliseconds;
        }

        

        return result;
    }

    /// <summary>
    /// Processes CSV file in batches using streaming to minimize memory usage.
    /// </summary>
    private async Task ProcessCsvInBatchesAsync(ImportResult result)
    {
        var batch = new List<OfferEntity>(config.BatchSize);
        var batchNumber = 0;

        await foreach (var offer in csvReader.ReadOffersAsync(config.CsvFilePath, config.CsvDelimiter))
        {
            batch.Add(offer);
            result.TotalRowsProcessed++;

            if (batch.Count >= config.BatchSize)
            {
                await InsertBatchAsync(batch, ++batchNumber, result);
                batch.Clear();
            }
        }

        if (batch.Count > 0)
        {
            await InsertBatchAsync(batch, ++batchNumber, result);
        }
    }

    /// <summary>
    /// Inserts or updates a batch of offers into the database.
    /// </summary>
    private async Task InsertBatchAsync(List<OfferEntity> batch, int batchNumber, ImportResult result)
    {
        try
        {
            int affected;

            if (config.UseUpsert)
            {
                affected = await repository.UpsertBatchAsync(batch, config.ForceUpdateOnUpsert);
                Log($"Batch {batchNumber}: Upserted {affected} records. Total: {result.SuccessfullyInserted + affected}");
            }
            else
            {
                affected = await repository.InsertBatchAsync(batch);
                Log($"Batch {batchNumber}: Inserted {affected} records. Total: {result.SuccessfullyInserted + affected}");
            }

            result.SuccessfullyInserted += affected;

            repository.ClearChangeTracker();
        }
        catch (Exception ex)
        {
            result.FailedRows += batch.Count;

            var errorMessage = ex.Message;
            var innerEx = ex.InnerException;
            var depth = 1;

            while (innerEx != null && depth <= 3)
            {
                errorMessage += $"\n  Inner Exception {depth}: {innerEx.Message}";
                innerEx = innerEx.InnerException;
                depth++;
            }

            Log($"Error processing batch {batchNumber}: {errorMessage}");
            throw;
        }
    }

    /// <summary>
    /// Logs a message to the console if verbose logging is enabled.
    /// </summary>
    private void Log(string message)
    {
        if (config.VerboseLogging)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");
        }
    }
}

/// <summary>
/// Result of the import operation.
/// </summary>
public class ImportResult
{
    public bool Success { get; set; }
    public int TotalRowsProcessed { get; set; }
    public int SuccessfullyInserted { get; set; }
    public int FailedRows { get; set; }
    public long ExecutionTimeMs { get; set; }
    public string? ErrorMessage { get; set; }

    public void PrintSummary()
    {
        Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                   Import Summary                           ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
        Console.WriteLine($"Status:              {(Success ? "SUCCESS" : "FAILED")}");
        Console.WriteLine($"Total Rows:          {TotalRowsProcessed:N0}");
        Console.WriteLine($"Successfully Inserted: {SuccessfullyInserted:N0}");
        Console.WriteLine($"Failed Rows:         {FailedRows:N0}");
        Console.WriteLine($"Execution Time:      {ExecutionTimeMs:N0} ms ({ExecutionTimeMs / 1000.0:F2} seconds)");

        if (!string.IsNullOrEmpty(ErrorMessage))
        {
            Console.WriteLine($"Error:               {ErrorMessage}");
        }

        Console.WriteLine("════════════════════════════════════════════════════════════");
    }
}

