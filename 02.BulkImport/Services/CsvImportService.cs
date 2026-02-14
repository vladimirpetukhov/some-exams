using System.Diagnostics;
using System.Globalization;
using _02.BulkImport.Configuration;
using _02.BulkImport.Data;
using _02.BulkImport.Models;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;

namespace _02.BulkImport.Services;

/// <summary>
/// Service responsible for importing CSV data into SQLite database using EF Core.
/// Implements streaming, batching, and transaction handling for efficient bulk imports.
/// </summary>
public class CsvImportService
{
    private readonly ImportConfiguration _config;

    public CsvImportService(ImportConfiguration config)
    {
        _config = config;
    }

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

        // Validate file exists
        if (!File.Exists(_config.CsvFilePath))
        {
            throw new FileNotFoundException($"CSV file not found: {_config.CsvFilePath}");
        }

        await using var dbContext = new OffersDbContext(_config.ConnectionString);

        // Ensure database and tables are created
        await dbContext.EnsureDatabaseCreatedAsync();
        Log("Database initialized successfully.");

        // Begin transaction for entire import
        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        try
        {
            // Stream and process CSV file in batches
            await ProcessCsvInBatchesAsync(dbContext, result);

            // Commit transaction
            await transaction.CommitAsync();
            Log("Transaction committed successfully.");

            result.Success = true;
        }
        catch (Exception ex)
        {
            // Rollback on failure
            await transaction.RollbackAsync();
            Log($"Transaction rolled back due to error: {ex.Message}");
            result.Success = false;
            result.ErrorMessage = ex.Message;
            throw;
        }

        stopwatch.Stop();
        result.ExecutionTimeMs = stopwatch.ElapsedMilliseconds;

        return result;
    }

    /// <summary>
    /// Processes CSV file in batches using streaming to minimize memory usage.
    /// </summary>
    private async Task ProcessCsvInBatchesAsync(OffersDbContext dbContext, ImportResult result)
    {
        // Configure CSV reader for semicolon delimiter and European decimal format
        var csvConfig = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = _config.CsvDelimiter.ToString(),
            HasHeaderRecord = true,
            TrimOptions = TrimOptions.Trim,
            BadDataFound = null, // Ignore bad data
            MissingFieldFound = null // Ignore missing fields
        };

        await using var fileStream = new FileStream(_config.CsvFilePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.Asynchronous);
        using var streamReader = new StreamReader(fileStream);
        using var csv = new CsvReader(streamReader, csvConfig);

        // Read header
        await csv.ReadAsync();
        csv.ReadHeader();

        var batch = new List<OfferEntity>(_config.BatchSize);
        var batchNumber = 0;

        // Stream records one by one
        while (await csv.ReadAsync())
        {
            try
            {
                var offer = ParseOfferFromCsv(csv);
                if (offer != null)
                {
                    batch.Add(offer);
                    result.TotalRowsProcessed++;

                    // When batch is full, insert it
                    if (batch.Count >= _config.BatchSize)
                    {
                        await InsertBatchAsync(dbContext, batch, ++batchNumber, result);
                        batch.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                result.FailedRows++;
                Log($"Error parsing row {result.TotalRowsProcessed + 1}: {ex.Message}");
            }
        }

        // Insert remaining records
        if (batch.Count > 0)
        {
            await InsertBatchAsync(dbContext, batch, ++batchNumber, result);
        }
    }

    /// <summary>
    /// Inserts a batch of offers into the database.
    /// </summary>
    private async Task InsertBatchAsync(OffersDbContext dbContext, List<OfferEntity> batch, int batchNumber, ImportResult result)
    {
        try
        {
            // Use AddRangeAsync for batch insert
            await dbContext.Offers.AddRangeAsync(batch);

            // Save changes
            var inserted = await dbContext.SaveChangesAsync();

            result.SuccessfullyInserted += inserted;

            Log($"Batch {batchNumber}: Inserted {inserted} records. Total: {result.SuccessfullyInserted}");

            // Clear change tracker to free memory
            dbContext.ChangeTracker.Clear();
        }
        catch (Exception ex)
        {
            result.FailedRows += batch.Count;
            Log($"Error inserting batch {batchNumber}: {ex.Message}");
            throw;
        }
    }

