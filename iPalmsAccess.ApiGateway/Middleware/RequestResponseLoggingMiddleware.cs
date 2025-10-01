using System.Text;

namespace iPalmsAccess.ApiGateway.Middleware
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

        public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Log request
            await LogRequest(context);

            // Capture original response body stream
            var originalBodyStream = context.Response.Body;

            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            try
            {
                await _next(context);
            }
            finally
            {
                // Log response
                await LogResponse(context);

                // Copy response back to original stream
                await responseBody.CopyToAsync(originalBodyStream);
            }
        }

        private async Task LogRequest(HttpContext context)
        {
            try
            {
                var request = context.Request;
                var requestBody = string.Empty;

                if (request.ContentLength > 0 && request.ContentType?.Contains("application/json") == true)
                {
                    request.EnableBuffering();
                    using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
                    requestBody = await reader.ReadToEndAsync();
                    request.Body.Position = 0;
                }

                _logger.LogInformation("HTTP Request: {Method} {Path} {QueryString} - Body: {Body}",
                    request.Method,
                    request.Path,
                    request.QueryString,
                    string.IsNullOrEmpty(requestBody) ? "N/A" : requestBody);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging request");
            }
        }

        private async Task LogResponse(HttpContext context)
        {
            try
            {
                var response = context.Response;
                response.Body.Seek(0, SeekOrigin.Begin);
                
                var responseBody = string.Empty;
                if (response.ContentType?.Contains("application/json") == true)
                {
                    using var reader = new StreamReader(response.Body, Encoding.UTF8, leaveOpen: true);
                    responseBody = await reader.ReadToEndAsync();
                    response.Body.Seek(0, SeekOrigin.Begin);
                }

                _logger.LogInformation("HTTP Response: {StatusCode} - Body: {Body}",
                    response.StatusCode,
                    string.IsNullOrEmpty(responseBody) ? "N/A" : responseBody);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging response");
            }
        }
    }
}