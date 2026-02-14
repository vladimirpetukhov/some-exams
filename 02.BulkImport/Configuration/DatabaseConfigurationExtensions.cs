using _02.BulkImport.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace _02.BulkImport.Configuration;

/// <summary>
/// Extension methods for configuring database providers.
/// </summary>
public static class DatabaseConfigurationExtensions
{
    /// <summary>
    /// Configures the DbContext based on the selected database provider.
    /// </summary>
    public static IServiceCollection AddOffersDatabase(
        this IServiceCollection services,
        ImportConfiguration config)
    {
        services.AddDbContext<OffersDbContext>(options =>
        {
            options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);

            _ = config.Provider switch
            {
                DatabaseProvider.SQLite => options.UseSqlite(config.ConnectionString),
                DatabaseProvider.SqlServer => options.UseSqlServer(config.ConnectionString),
                DatabaseProvider.PostgreSQL => options.UseNpgsql(config.ConnectionString),
                _ => throw new NotSupportedException($"Database provider '{config.Provider}' is not supported.")
            };
        });

        services.AddScoped<IOfferRepository, OfferRepository>();

        return services;
    }
    //TODO: use separate pattern for connections string creation by db provider
    /// <summary>
    /// Gets a sample connection string for the specified provider.
    /// </summary>
    public static string GetSampleConnectionString(DatabaseProvider provider)
    {
        return provider switch
        {
            DatabaseProvider.SQLite => "Data Source=offers.db",
            DatabaseProvider.SqlServer => "Server=localhost;Database=OffersDB;Trusted_Connection=True;TrustServerCertificate=True;",
            DatabaseProvider.PostgreSQL => "Host=localhost;Database=offersdb;Username=postgres;Password=postgres",
            _ => throw new NotSupportedException($"Database provider '{provider}' is not supported.")
        };
    }
}

