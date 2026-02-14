namespace _02.BulkImport.Configuration;

/// <summary>
/// Database provider types supported by the application.
/// </summary>
public enum DatabaseProvider
{
    SQLite,
    SqlServer,
    PostgreSQL
}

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
    /// Database provider to use (SQLite, SqlServer, PostgreSQL).
    /// </summary>
    public DatabaseProvider Provider { get; set; } = DatabaseProvider.SQLite;

    /// <summary>
    /// Connection string for the database.
    /// For SQLite: "Data Source=offers.db"
    /// For SQL Server: "Server=localhost;Database=OffersDB;Trusted_Connection=True;TrustServerCertificate=True"
    /// For PostgreSQL: "Host=localhost;Database=offersdb;Username=postgres;Password=postgres"
    /// </summary>
    public string ConnectionString { get; set; } = "Data Source=offers.db";

    /// <summary>
    /// CSV delimiter character.
    /// </summary>
    public char CsvDelimiter { get; set; } = ';';

    /// <summary>
    /// Whether to log detailed progress information.
    /// </summary>
    public bool VerboseLogging { get; set; } = true;

    /// <summary>
    /// Whether to use UPSERT logic (update existing records, insert new ones).
    /// If false, will only insert new records and skip duplicates.
    /// </summary>
    public bool UseUpsert { get; set; } = true;

    /// <summary>
    /// Whether to force updates even when values haven't changed.
    /// If true: Always UPDATE existing records (slower, but guarantees sync).
    /// If false: Only UPDATE when values actually changed (faster, more efficient).
    /// </summary>
    public bool ForceUpdateOnUpsert { get; set; } = false;
}

