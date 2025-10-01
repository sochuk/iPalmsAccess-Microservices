namespace iPalmsAccess.ApiGateway.Services
{
    public interface IConfigurationService
    {
        Task<OcelotConfiguration> GetConfigurationAsync();
        Task UpdateConfigurationAsync(OcelotConfiguration configuration);
        Task<bool> ValidateConfigurationAsync(OcelotConfiguration configuration);
        Task ReloadConfigurationAsync();
    }

    public class OcelotConfiguration
    {
        public List<RouteConfiguration> Routes { get; set; } = new();
        public GlobalConfiguration GlobalConfiguration { get; set; } = new();
    }

    public class RouteConfiguration
    {
        public string DownstreamPathTemplate { get; set; } = string.Empty;
        public string DownstreamScheme { get; set; } = string.Empty;
        public List<HostAndPort> DownstreamHostAndPorts { get; set; } = new();
        public string UpstreamPathTemplate { get; set; } = string.Empty;
        public List<string> UpstreamHttpMethod { get; set; } = new();
        public AuthenticationOptions? AuthenticationOptions { get; set; }
        public RateLimitOptions? RateLimitOptions { get; set; }
        public CacheOptions? FileCacheOptions { get; set; }
    }

    public class HostAndPort
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; }
    }

    public class GlobalConfiguration
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string RequestIdKey { get; set; } = string.Empty;
        public RateLimitOptions? RateLimitOptions { get; set; }
        public QoSOptions? QoSOptions { get; set; }
    }

    public class AuthenticationOptions
    {
        public string AuthenticationProviderKey { get; set; } = string.Empty;
        public List<string> AllowedScopes { get; set; } = new();
    }

    public class RateLimitOptions
    {
        public bool EnableRateLimiting { get; set; }
        public string Period { get; set; } = string.Empty;
        public int Limit { get; set; }
        public List<string> ClientWhitelist { get; set; } = new();
    }

    public class CacheOptions
    {
        public int TtlSeconds { get; set; }
        public string Region { get; set; } = string.Empty;
    }

    public class QoSOptions
    {
        public int ExceptionsAllowedBeforeBreaking { get; set; }
        public int DurationOfBreak { get; set; }
        public int TimeoutValue { get; set; }
    }
}