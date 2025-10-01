using Microsoft.AspNetCore.Http;

namespace iPalmsAccess.ApiGateway.Middleware
{
    public class SwaggerCorsMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<SwaggerCorsMiddleware> _logger;

        public SwaggerCorsMiddleware(RequestDelegate next, ILogger<SwaggerCorsMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLowerInvariant();

            // Handle CORS for Swagger specific endpoints
            if (path != null && (path.Contains("/swagger") || path.Contains("/api/")))
            {
                // Set comprehensive CORS headers for Swagger
                context.Response.Headers.AccessControlAllowOrigin = "*";
                context.Response.Headers["Access-Control-Allow-Methods"] = "GET, POST, PUT, DELETE, OPTIONS, PATCH";
                context.Response.Headers["Access-Control-Allow-Headers"] = "Content-Type, Authorization, X-Requested-With, Accept, Origin, Access-Control-Request-Method, Access-Control-Request-Headers, X-ClientId";
                context.Response.Headers["Access-Control-Allow-Credentials"] = "false";
                context.Response.Headers["Access-Control-Max-Age"] = "86400";
                context.Response.Headers["Access-Control-Expose-Headers"] = "Content-Length, Content-Range, Content-Type";

                // Handle preflight requests specifically for Swagger
                if (context.Request.Method == "OPTIONS")
                {
                    _logger.LogInformation("Swagger CORS preflight request for: {Path}", path);
                    context.Response.StatusCode = 200;
                    await context.Response.WriteAsync("");
                    return;
                }

                _logger.LogDebug("Swagger CORS headers added for: {Path}", path);
            }

            await _next(context);
        }
    }
}
