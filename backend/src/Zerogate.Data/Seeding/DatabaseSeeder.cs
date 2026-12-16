using Microsoft.Extensions.Logging;
using Zerogate.Data.EntityFramework;

namespace Zerogate.Data.Seeding;

public class DatabaseSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DatabaseSeeder> _logger;


    public DatabaseSeeder(
        ApplicationDbContext context,
        ILogger<DatabaseSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }


    public async Task SeedAsync()
    {
        _logger.LogInformation("Starting database seeding...");

        // Add your seeding logic here.
        // For example, you can check if certain tables are empty and insert default data.

        await _context.SaveChangesAsync();

        _logger.LogInformation("Database seeding completed.");
    }
}