using _02.BulkImport.Configuration;
using _02.BulkImport.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace _02.BulkImport;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║             CSV to Database Bulk Import                    ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
        Console.WriteLine();

        try
        {
            // ═══════════════════════════════════════════════════════════════
            // LOAD CONFIGURATION FROM appsettings.json
            // ═══════════════════════════════════════════════════════════════

            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .Build();

            var config = new ImportConfiguration();
            configuration.GetSection("ImportConfiguration").Bind(config);

            Console.WriteLine($"CSV File:         {config.CsvFilePath}");
            Console.WriteLine($"Database:         {config.Provider}");
            Console.WriteLine($"Connection:       {MaskConnectionString(config.ConnectionString)}");
            Console.WriteLine($"Batch Size:       {config.BatchSize} rows");
            Console.WriteLine($"Delimiter:        '{config.CsvDelimiter}'");
            Console.WriteLine();
            Console.WriteLine("Starting import...");
            Console.WriteLine();

            // ═══════════════════════════════════════════════════════════════
            // DEPENDENCY INJECTION SETUP
            // ═══════════════════════════════════════════════════════════════

            var services = new ServiceCollection();

            services.AddOffersDatabase(config);

            services.AddSingleton(config);

            services.AddScoped<ICsvReaderService, CsvReaderService>();

            services.AddScoped<CsvImportService>();

            var serviceProvider = services.BuildServiceProvider();

            // ═══════════════════════════════════════════════════════════════
            // EXECUTE IMPORT
            // ═══════════════════════════════════════════════════════════════

            using var scope = serviceProvider.CreateScope();
            var importService = scope.ServiceProvider.GetRequiredService<CsvImportService>();
            var result = await importService.ImportOffersAsync();

            result.PrintSummary();

            if (result.Success)
            {
                Console.WriteLine("\n Import completed successfully!");

                if (result.ExecutionTimeMs > 0)
                {
                    var rowsPerSecond = (result.SuccessfullyInserted / (result.ExecutionTimeMs / 1000.0));
                    Console.WriteLine($"Performance:      {rowsPerSecond:N0} rows/second");
                }
            }
            else
            {
                Console.WriteLine("\n Import failed!");
                Environment.ExitCode = 1;
            }
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"\n Error: {ex.Message}");
            Console.WriteLine("Please ensure the offers.csv file exists in the application directory.");
            Environment.ExitCode = 1;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n Unexpected Error: {ex.Message}");
            Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            Environment.ExitCode = 1;
        }

        Console.WriteLine("\n Press any key to exit...");

        if (!Console.IsInputRedirected)
        {
            Console.ReadKey();
        }
    }

    /// <summary>
    /// Masks sensitive information in connection strings for display.
    /// </summary>
    private static string MaskConnectionString(string connectionString)
    {
        if (connectionString.Contains("Password=", StringComparison.OrdinalIgnoreCase))
        {
            var parts = connectionString.Split(';');
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Trim().StartsWith("Password=", StringComparison.OrdinalIgnoreCase))
                {
                    parts[i] = "Password=***";
                }
            }
            return string.Join(";", parts);
        }
        
        return connectionString;
    }
}