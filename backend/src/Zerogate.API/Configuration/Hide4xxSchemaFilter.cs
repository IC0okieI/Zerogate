using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Zerogate.API.Configuration
{
    /// <summary>
    /// Schema filter to hide 4xx response schemas in Swagger documentation.
    /// </summary>
    public class Hide4xxSchemaFilter : IOperationFilter
    {
        /// <summary>
        /// Applies the filter to hide 4xx response schemas.
        /// </summary>
        /// <param name="operation"></param>
        /// <param name="context"></param>
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            // List the 4xx codes you want to hide in Swagger
            var codesToHide = new[] { "400", "401", "403", "404", "409" };

            foreach (var code in codesToHide)
            {
                if (operation.Responses != null && operation.Responses.ContainsKey(code))
                {
                    // Clear the schema so SwaggerUI only shows the status code
                    var response = operation.Responses[code];
                    if (response?.Content != null)
                    {
                        response.Content.Clear();
                    }
                }
            }
        }
    }    
}

