namespace iPalmsAccess.ApiGateway.Services
{
    public interface IHealthCheckService
    {
        Task<ServiceHealthStatus> CheckServiceHealthAsync(string serviceName, string serviceUrl);
        Task<Dictionary<string, ServiceHealthStatus>> CheckAllServicesHealthAsync();
    }

    public class ServiceHealthStatus
    {
        public string ServiceName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public TimeSpan ResponseTime { get; set; }
        public DateTime CheckedAt { get; set; } = DateTime.UtcNow;
        public Dictionary<string, object> AdditionalData { get; set; } = new();
    }
}