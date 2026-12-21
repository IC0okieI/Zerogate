using Zerogate.API.Middleware.Auth;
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

        // HTTP context access (used by UserContext)
        services.AddHttpContextAccessor();

        // repositories
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAssetRepository, AssetRepository>();

        // services
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IWebDavService, WebDavService>();
        services.AddScoped<IS3Service, S3Service>();
        services.AddScoped<IUserContext, UserContext>();

        // SignalR
        services.AddSignalR();

        // Mediator (generated handlers; scoped lifetime for scoped DbContext/services)
        services.AddMediator(options =>
            options.ServiceLifetime = ServiceLifetime.Scoped);

        return services;
    }
}