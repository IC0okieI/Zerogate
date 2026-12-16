namespace Zerogate.API.Configuration;

public static class ApplicationConfigurationExtensions
{
    public static IServiceCollection AddZerogateApplicationConfiguration(
        this IServiceCollection services,
        IHostEnvironment environment)
    {
        // CORS
        services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend", policy =>
            {
                policy
                    .WithOrigins("http://localhost:4200")
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        return services;
    }
}