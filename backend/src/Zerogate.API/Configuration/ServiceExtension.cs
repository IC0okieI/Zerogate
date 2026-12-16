using System.Reflection;

namespace Zerogate.API.Configuration;

public static class ServiceExtensions
{
    public static IServiceCollection AddZerogateServices(this IServiceCollection services)
    {
        // controllers
        services.AddControllers();

        return services;
    }
}