using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Zerogate.Core.Interfaces;
using Zerogate.Core.Services;
using Zerogate.Core.Settings;

namespace Zerogate.API.Configuration;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddZerogateAuthentication(this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration.GetSection("JwtSettings").Get<JwtSettings>() ?? new();

        settings.Secret = configuration["JWT_SECRET"] ??
            Environment.GetEnvironmentVariable("JWT_SECRET") ?? string.Empty;

        if (Encoding.UTF8.GetByteCount(settings.Secret) < 32 || string.IsNullOrWhiteSpace(settings.Issuer) ||
            string.IsNullOrWhiteSpace(settings.Audience) || settings.AccessTokenExpiryMinutes <= 0)
            throw new InvalidOperationException("JWT_SECRET must contain at least 32 UTF-8 bytes; issuer, audience and positive token expiry are required.");

        services.AddSingleton(settings);
        services.AddSingleton<Microsoft.Extensions.Options.IOptions<JwtSettings>>(
            Microsoft.Extensions.Options.Options.Create(settings));
        services.AddSingleton<IJwtService, JwtService>();
        services.AddAuthorization(options => options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new()
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Secret)),
                ValidateIssuer = true,
                ValidIssuer = settings.Issuer,
                ValidateAudience = true,
                ValidAudience = settings.Audience,
                ValidateLifetime = true,
                RequireExpirationTime = true,
                RequireSignedTokens = true,
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                NameClaimType = "sub",
                RoleClaimType = "role",
                ClockSkew = TimeSpan.Zero
            };
            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = async context =>
                {
                    if (!Guid.TryParse(context.Principal?.FindFirst("sub")?.Value, out var id))
                    {
                        context.Fail("Invalid account claims.");
                        return;
                    }

                    if (context.Principal?.FindFirst(JwtService.TokenTypeClaim)?.Value != JwtService.AccessTokenType)
                    {
                        context.Fail("Invalid token type.");
                        return;
                    }
                },
                OnChallenge = async context =>
                {
                    context.HandleResponse();
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.ContentType = "application/json";
                    context.Response.Headers.WWWAuthenticate = "Bearer";
                    await context.Response.WriteAsync(JsonSerializer.Serialize(new { success = false, message = "Unauthorized" }));
                },
                OnMessageReceived = context =>
                {
                    if (context.Request.Cookies.TryGetValue("jwt_access", out var accessToken))
                        context.Token = accessToken;

                    return Task.CompletedTask;
                }
            };
        });

        return services;
    }
}
