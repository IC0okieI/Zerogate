using Zerogate.Core.Settings;

public static class WebDAVSetup
{
    public static IServiceCollection AddZerogateWebDAV(this IServiceCollection services, IConfiguration configuration)
    {
        var logger = services.BuildServiceProvider().GetRequiredService<ILogger<Program>>();
        var settings = new WebDAVSettings();

        var username = Environment.GetEnvironmentVariable("WEBDAV_USERNAME");
        if (!string.IsNullOrEmpty(username))
        {
            settings.Username = username;
        }
        else
        {
            logger.LogWarning("WEBDAV_USERNAME environment variable is not set. Using default value.");
            settings.Enabled = false;

            return services;
        }

        var password = Environment.GetEnvironmentVariable("WEBDAV_PASSWORD");
        if (!string.IsNullOrEmpty(password))
        {
            settings.Password = password;
        }
        else
        {
            logger.LogWarning("WEBDAV_PASSWORD environment variable is not set. Using default value.");
            settings.Enabled = false;

            return services;
        }

        var url = Environment.GetEnvironmentVariable("WEBDAV_URL");
        if (!string.IsNullOrEmpty(url))
        {
            settings.Url = url;
        }
        else
        {
            logger.LogWarning("WEBDAV_URL environment variable is not set. Using default value.");
            settings.Enabled = false;

            return services;
        }

        var basePath = Environment.GetEnvironmentVariable("WEBDAV_BASE_PATH");
        if (!string.IsNullOrEmpty(basePath))
        {
            settings.BasePath = basePath;
        }
        else
        {
            logger.LogWarning("WEBDAV_BASE_PATH environment variable is not set. Using default value.");
            settings.Enabled = false;

            return services;
        }

        settings.Enabled = true;
        services.AddSingleton(settings);

        return services;
    }
}