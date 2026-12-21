using Zerogate.Core.Settings;

public static class S3Setup
{
    public static IServiceCollection AddZerogateS3(this IServiceCollection services, IConfiguration configuration)
    {
        var logger = services.BuildServiceProvider().GetRequiredService<ILogger<Program>>();
        var settings = new S3Settings();

        var url = Environment.GetEnvironmentVariable("S3_URL");
        if (!string.IsNullOrEmpty(url))
        {
            settings.Url = url;
        }
        else
        {
            logger.LogWarning("S3_URL environment variable is not set. Using default value.");
            settings.Enabled = false;

            return services;
        }

        var clientId = Environment.GetEnvironmentVariable("S3_CLIENT_ID");
        if (!string.IsNullOrEmpty(clientId))
        {
            settings.ClientId = clientId;
        }
        else
        {
            logger.LogWarning("S3_CLIENT_ID environment variable is not set. Using default value.");
            settings.Enabled = false;

            return services;
        }

        var clientSecret = Environment.GetEnvironmentVariable("S3_CLIENT_SECRET");
        if (!string.IsNullOrEmpty(clientSecret))
        {
            settings.ClientSecret = clientSecret;
        }
        else
        {
            logger.LogWarning("S3_CLIENT_SECRET environment variable is not set. Using default value.");
            settings.Enabled = false;

            return services;
        }

        settings.Enabled = true;

        services.AddSingleton(settings);

        return services;
    }
}