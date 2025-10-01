using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace iPalmsAccess.ApiGateway.Middleware
{
    public class SwaggerFallbackMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<SwaggerFallbackMiddleware> _logger;

        public SwaggerFallbackMiddleware(RequestDelegate next, ILogger<SwaggerFallbackMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLowerInvariant();

            // Check if this is a swagger JSON request for microservices
            if (path != null && path.Contains("/swagger/v1/swagger.json"))
            {
                try
                {
                    await _next(context);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning("Swagger endpoint failed: {Path} - {Error}", path, ex.Message);
                    
                    // Return a basic swagger definition if service is not available
                    await HandleSwaggerFallback(context, path);
                }
            }
            else
            {
                await _next(context);
            }
        }

        private async Task HandleSwaggerFallback(HttpContext context, string path)
        {
            string serviceName = "Unknown Service";
            
            if (path.Contains("/api/auth/"))
                serviceName = "AuthService";
            else if (path.Contains("/api/map/"))
                serviceName = "MapService";

            var fallbackSwagger = new
            {
                openapi = "3.0.1",
                info = new
                {
                    title = $"{serviceName} API",
                    description = $"{serviceName} is currently unavailable",
                    version = "v1"
                },
                servers = new[] 
                {
                    new { url = "/" }
                },
                paths = new
                {
                    // Empty paths object
                },
                components = new
                {
                    // Empty components object
                }
            };

            context.Response.StatusCode = 200;
            context.Response.ContentType = "application/json";
            
            var json = JsonSerializer.Serialize(fallbackSwagger, new JsonSerializerOptions 
            { 
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            });
            
            _logger.LogInformation("Returned fallback swagger for {ServiceName}", serviceName);
            await context.Response.WriteAsync(json);
        }
    }
}
