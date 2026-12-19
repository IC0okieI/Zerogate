using Zerogate.Core.Interfaces;
using Zerogate.Core.Services;
using Zerogate.Data.Interfaces;
using Zerogate.Data.Repositories;

namespace Zerogate.API.Configuration;

public static class ServiceExtensions
{
    public static IServiceCollection AddZerogateServices(this IServiceCollection services)
    {
        // controllers
        services.AddControllers();

        // repositories
        services.AddScoped<IPermissionRepository, PermissionRepository>();

        // services
        services.AddScoped<IPermissionService, PermissionService>();

        return services;
    }
}