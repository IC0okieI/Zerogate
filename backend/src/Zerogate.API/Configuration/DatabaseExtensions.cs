using Microsoft.EntityFrameworkCore;
using Zerogate.Data.EntityFramework;
using Zerogate.Data.Seeding;

namespace Zerogate.API.Configuration;

public static class DatabaseExtensions
{
    public static IServiceCollection AddZerogateDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var baseConnectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "DefaultConnection is not configured.");

        string mysqlHost = Environment.GetEnvironmentVariable("MYSQL_HOST") ?? throw new InvalidOperationException("MYSQL_HOST environment variable is not set.");
        baseConnectionString = baseConnectionString.Replace("<Host>", mysqlHost);

        string mysqlPort = Environment.GetEnvironmentVariable("MYSQL_PORT") ?? throw new InvalidOperationException("MYSQL_PORT environment variable is not set.");
        baseConnectionString = baseConnectionString.Replace("<Port>", mysqlPort);

        string mysqlDatabase = Environment.GetEnvironmentVariable("MYSQL_DATABASE") ?? throw new InvalidOperationException("MYSQL_DATABASE environment variable is not set.");
        baseConnectionString = baseConnectionString.Replace("<Database>", mysqlDatabase);

        string mysqlUsername = Environment.GetEnvironmentVariable("MYSQL_USERNAME") ?? throw new InvalidOperationException("MYSQL_USERNAME environment variable is not set.");
        baseConnectionString = baseConnectionString.Replace("<Username>", mysqlUsername);

        string mysqlPassword = Environment.GetEnvironmentVariable("MYSQL_PASSWORD") ?? throw new InvalidOperationException("MYSQL_PASSWORD environment variable is not set.");
        baseConnectionString = baseConnectionString.Replace("<Password>", mysqlPassword);

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySQL(
                baseConnectionString));

        return services;
    }

    public static async Task InitializeDatabaseAsync(
        this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var services = scope.ServiceProvider;

        var logger = services.GetRequiredService<
            ILogger<Program>>();

        try
        {
            var context = services.GetRequiredService<
                ApplicationDbContext>();

            var pending =
                await context.Database.GetPendingMigrationsAsync();

            logger.LogInformation(
                "Pending migrations: {Pending}",
                pending.Any()
                    ? string.Join(", ", pending)
                    : "(none)");

            await context.Database.MigrateAsync();

            logger.LogInformation(
                "Migrations applied successfully");

            var canConnect =
                await context.Database.CanConnectAsync();

            logger.LogInformation(
                "Can connect after migrations: {CanConnect}",
                canConnect);

            var seeder = new DatabaseSeeder(
                context,
                services.GetRequiredService<ILogger<DatabaseSeeder>>());

            await seeder.SeedAsync();

            logger.LogInformation(
                "Database initialization completed");
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Error during DB migration/initialization");
            throw;
        }
    }
}