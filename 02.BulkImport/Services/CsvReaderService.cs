using System.Globalization;
using _02.BulkImport.Models;
using CsvHelper;
using CsvHelper.Configuration;

namespace _02.BulkImport.Services;

/// <summary>
/// Service for reading and parsing CSV files containing offer data.
/// Handles European CSV format (semicolon delimiter, comma decimal separator).
/// </summary>
public class CsvReaderService : ICsvReaderService
{
    /// <summary>
    /// Reads offers from a CSV file asynchronously using streaming.
    /// Skips empty lines and handles parsing errors gracefully.
    /// </summary>
    /// <param name="filePath">Path to the CSV file.</param>
    /// <param name="delimiter">CSV delimiter character.</param>
    /// <returns>Async enumerable of offer entities.</returns>
    public async IAsyncEnumerable<OfferEntity> ReadOffersAsync(string filePath, char delimiter)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"CSV file not found: {filePath}");
        }

        var csvConfig = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = delimiter.ToString(),
            HasHeaderRecord = true,
            TrimOptions = TrimOptions.Trim,
            BadDataFound = null, 
            MissingFieldFound = null, 
            ShouldSkipRecord = args => args.Row.Parser.Record?.All(string.IsNullOrWhiteSpace) ?? true 
        };

        await using var fileStream = new FileStream(
            filePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 4096,
            useAsync: true);

        using var streamReader = new StreamReader(fileStream);
        using var csv = new CsvReader(streamReader, csvConfig);

        await csv.ReadAsync();
        csv.ReadHeader();

        while (await csv.ReadAsync())
        {
            OfferEntity? offer = null;

            try
            {
                offer = ParseOfferFromCsv(csv);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CSV Parser] Error parsing row {csv.Parser.Row}: {ex.Message}");
            }

            if (offer != null)
            {
                yield return offer;
            }
        }
    }

    /// <summary>
    /// Parses a single CSV row into an OfferEntity.
    /// Handles European decimal format (comma as decimal separator).
    /// </summary>
    /// <param name="csv">CSV reader positioned at the current row.</param>
    /// <returns>Parsed offer entity, or null if parsing fails.</returns>
    private OfferEntity? ParseOfferFromCsv(CsvReader csv)
    {
        try
        {
            var offerId = csv.GetField<int>(0);

            var monthlyFeeString = csv.GetField<string>(1) ?? "0";
            var monthlyFee = decimal.Parse(
                monthlyFeeString.Replace(',', '.'),
                CultureInfo.InvariantCulture);

            var newContracts = csv.GetField<int>(2);
            var sameContracts = csv.GetField<int>(3);
            var cancelledContracts = csv.GetField<int>(4);

            return new OfferEntity
            {
                OfferId = offerId,
                MonthlyFee = monthlyFee,
                NewContractsForMonth = newContracts,
                SameContractsForMonth = sameContracts,
                CancelledContractsForMonth = cancelledContracts
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[CSV Parser] Error parsing CSV fields: {ex.Message}");
            return null;
        }
    }
}

