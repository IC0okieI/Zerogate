using Zerogate.API.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Load environment variables before configuring services.
EnvironmentConfiguration.Load(builder.Configuration);

// Register application services and infrastructure.
builder.Services.AddZerogateServices();
builder.Services.AddZerogateAuthentication(builder.Configuration);
builder.Services.AddZerogateDatabase(builder.Configuration);
builder.Services.AddZerogateSwagger();
builder.Services.AddZerogateApplicationConfiguration(builder.Environment);
builder.Services.AddZerogateWebDAV(builder.Configuration);
builder.Services.AddZerogateS3(builder.Configuration);
// builder.Services.AddZerogateRateLimiting(); // TODO: Add rate limiting


// Build application.
var app = builder.Build();

// Configure HTTP pipeline.
app.UseExceptionHandler(handler => handler.Run(async context =>
{
    var exception = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
    context.Response.StatusCode = exception is Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException ? 409 : 500;
    await context.Response.WriteAsJsonAsync(new
    {
        success = false,
        message = context.Response.StatusCode == 409
        ? "Account changed concurrently. Please retry." : "An internal server error occurred."
    });
}));
app.UseHttpsRedirection();

// Swagger UI in development.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "Zerogate API V1");
    });
}

app.UseRouting();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
// app.UseRateLimiter(); // TODO: enable after implementing rate limiting

// API endpoints.
app.MapControllers();

// Apply migrations and seed the database.
await app.InitializeDatabaseAsync();

app.MapHub<GeneralHub>(GeneralHub.BaseUrl);

app.Run();
