namespace _02.BulkImport.Configuration;

/// <summary>
/// Configuration settings for the CSV import process.
/// </summary>
public class ImportConfiguration
{
    /// <summary>
    /// Number of records to insert in each batch.
    /// Default: 1000 rows per batch for optimal performance.
    /// </summary>
    public int BatchSize { get; set; } = 1000;

    /// <summary>
    /// Path to the CSV file to import.
    /// </summary>
    public string CsvFilePath { get; set; } = "offers.csv";

    /// <summary>
    /// SQLite database file path.
    /// </summary>
    public string DatabasePath { get; set; } = "offers.db";

    /// <summary>
    /// Gets the SQLite connection string.
    /// </summary>
    public string ConnectionString => $"Data Source={DatabasePath}";

    /// <summary>
    /// CSV delimiter character.
    /// </summary>
    public char CsvDelimiter { get; set; } = ';';

    /// <summary>
    /// Whether to log detailed progress information.
    /// </summary>
    public bool VerboseLogging { get; set; } = true;
}

