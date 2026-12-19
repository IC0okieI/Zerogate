using System.Reflection;
using Swashbuckle.AspNetCore.Annotations;

namespace Zerogate.API.Configuration
{
    public static class SwaggerExtensions
    {
        public static IServiceCollection AddZerogateSwagger(
            this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(options =>
            {
                var xmlFile =
                    $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";

                var xmlPath = Path.Combine(
                    AppContext.BaseDirectory,
                    xmlFile);

                if (File.Exists(xmlPath))
                    options.IncludeXmlComments(xmlPath);

                options.SwaggerDoc(
                    "v1",
                    new()
                    {
                        Title = "Zerogate API",
                        Version = "v1"
                    });

                options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.OpenApiSecurityScheme
                {
                    Type = Microsoft.OpenApi.SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Enter the access token returned by POST /api/auth/login."
                });
                options.AddSecurityRequirement(document => new Microsoft.OpenApi.OpenApiSecurityRequirement
                {
                    [new Microsoft.OpenApi.OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
                });
                options.OperationFilter<AnonymousSecurityOperationFilter>();
                options.EnableAnnotations();

                options.OperationFilter<Hide4xxSchemaFilter>();

                // Use tags from SwaggerOperation attributes.
                options.TagActionsBy(api =>
                {
                    var customTags = api.ActionDescriptor.EndpointMetadata
                        .OfType<SwaggerOperationAttribute>()
                        .SelectMany(attribute => attribute.Tags)
                        .Where(tag => !string.IsNullOrWhiteSpace(tag))
                        .ToArray();

                    return customTags.Length > 0
                        ? customTags
                        : new[] { "Misc" };
                });
            });

            return services;
        }
    }
}