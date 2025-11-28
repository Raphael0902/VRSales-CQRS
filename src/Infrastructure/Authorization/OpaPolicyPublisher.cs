using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Domain.Entities.Aggregates;

namespace StorIA.Infrastructure.Authorization;

/// <summary>
/// Implements the policy publisher for Open Policy Agent (OPA).
/// </summary>
public class OpaPolicyPublisher : IOpaPolicyPublisher
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<OpaPolicyPublisher> _logger;

    public OpaPolicyPublisher(IHttpClientFactory httpClientFactory, ILogger<OpaPolicyPublisher> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task PublishAsync(Policy policy, CancellationToken cancellationToken)
    {
        var httpClient = _httpClientFactory.CreateClient("OPA");

        var policyPath = $"storia/policies/{policy.TenantId}/{policy.Name}";

        var content = new StringContent(policy.Content, Encoding.UTF8, "text/plain");

        _logger.LogInformation("Publishing policy {PolicyName} version {PolicyVersion} to OPA at path: {OpaPath}",
            policy.Name, policy.Version, policyPath);

        var response = await httpClient.PutAsync($"/v1/policies/{policyPath}", content, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("Failed to publish policy {PolicyName} to OPA. Status: {StatusCode}. Response: {ErrorContent}",
                policy.Name, response.StatusCode, errorContent);

            throw new HttpRequestException($"Failed to publish policy to OPA: {response.StatusCode}");
        }

        _logger.LogInformation("Successfully published policy {PolicyName} to OPA.", policy.Name);
    }
}
