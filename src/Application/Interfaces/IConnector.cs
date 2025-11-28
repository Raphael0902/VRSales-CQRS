using System.Threading.Tasks;

namespace StorIA.Core.Application.Interfaces
{
    /// <summary>
    /// Defines the contract for a dynamically loadable connector plugin.
    /// </summary>
    public interface IConnector
    {
        string Name { get; }
        string Version { get; }
        string Description { get; }
        bool IsActive { get; }
        Task StartAsync();
        Task StopAsync();
        Task<HealthCheckResult> CheckHealthAsync();
    }

    public class HealthCheckResult
    {
        public bool IsHealthy { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
