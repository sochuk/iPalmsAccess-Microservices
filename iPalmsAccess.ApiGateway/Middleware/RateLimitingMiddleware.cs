using System.Collections.Concurrent;
using System.Net;

namespace iPalmsAccess.ApiGateway.Middleware
{
    public class RateLimitingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RateLimitingMiddleware> _logger;
        private readonly IConfiguration _configuration;
        private static readonly ConcurrentDictionary<string, ClientRequestInfo> _clients = new();

        public RateLimitingMiddleware(RequestDelegate next, ILogger<RateLimitingMiddleware> logger, IConfiguration configuration)
        {
            _next = next;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var clientId = GetClientIdentifier(context);
            var endpoint = context.Request.Path.ToString();

            if (await IsRateLimited(clientId, endpoint))
            {
                _logger.LogWarning("Rate limit exceeded for client {ClientId} on endpoint {Endpoint}", clientId, endpoint);
                
                context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;
                context.Response.ContentType = "application/json";
                
                var response = new
                {
                    error = "Rate limit exceeded",
                    message = "Too many requests. Please try again later.",
                    retryAfter = 60
                };

                await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response));
                return;
            }

            await _next(context);
        }

        private string GetClientIdentifier(HttpContext context)
        {
            // Try to get client ID from header first
            if (context.Request.Headers.TryGetValue("X-ClientId", out var clientId))
            {
                return clientId.ToString();
            }

            // Fall back to IP address
            var ipAddress = context.Connection.RemoteIpAddress?.ToString();
            if (!string.IsNullOrEmpty(ipAddress))
            {
                return ipAddress;
            }

            // Last resort - use a default identifier
            return "unknown";
        }

        private async Task<bool> IsRateLimited(string clientId, string endpoint)
        {
            var rateLimitRules = _configuration.GetSection("RateLimiting:GeneralRules").Get<List<RateLimitRule>>() ?? new List<RateLimitRule>();
            
            foreach (var rule in rateLimitRules)
            {
                if (IsEndpointMatch(endpoint, rule.Endpoint))
                {
                    var key = $"{clientId}:{rule.Endpoint}";
                    var clientInfo = _clients.GetOrAdd(key, _ => new ClientRequestInfo());

                    lock (clientInfo)
                    {
                        var now = DateTime.UtcNow;
                        var periodInSeconds = ParsePeriod(rule.Period);
                        
                        // Clean old requests
                        clientInfo.RequestTimes.RemoveAll(time => (now - time).TotalSeconds > periodInSeconds);
                        
                        // Check if limit exceeded
                        if (clientInfo.RequestTimes.Count >= rule.Limit)
                        {
                            return true;
                        }
                        
                        // Add current request
                        clientInfo.RequestTimes.Add(now);
                    }
                }
            }

            return false;
        }

        private bool IsEndpointMatch(string requestPath, string ruleEndpoint)
        {
            if (ruleEndpoint == "*")
                return true;

            if (ruleEndpoint.EndsWith("*"))
            {
                var prefix = ruleEndpoint.TrimEnd('*');
                return requestPath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
            }

            return string.Equals(requestPath, ruleEndpoint, StringComparison.OrdinalIgnoreCase);
        }

        private int ParsePeriod(string period)
        {
            if (period.EndsWith("s"))
                return int.Parse(period.TrimEnd('s'));
            if (period.EndsWith("m"))
                return int.Parse(period.TrimEnd('m')) * 60;
            if (period.EndsWith("h"))
                return int.Parse(period.TrimEnd('h')) * 3600;
            if (period.EndsWith("d"))
                return int.Parse(period.TrimEnd('d')) * 86400;

            return int.Parse(period); // Default to seconds
        }
    }

    public class ClientRequestInfo
    {
        public List<DateTime> RequestTimes { get; set; } = new();
    }

    public class RateLimitRule
    {
        public string Endpoint { get; set; } = string.Empty;
        public string Period { get; set; } = string.Empty;
        public int Limit { get; set; }
    }
}