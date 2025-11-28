using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

using Microsoft.Extensions.Configuration;

using StorIA.Core.Application.Interfaces;

namespace StorIA.Infrastructure.Zeebe
{
    /// <summary>
    /// A lightweight client for interacting with the Camunda Zeebe Workflow Engine via its REST API.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Rationale:</b>
    /// Used instead of the official gRPC client to avoid complex dependency conflicts with .NET versions
    /// and to provide a simpler integration surface for basic operations like starting processes.
    /// </para>
    /// </remarks>
    public class ZeebeRestClient : IZeebeClient
    {
        private readonly HttpClient _httpClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="ZeebeRestClient"/>.
        /// </summary>
        /// <param name="httpClientFactory">Factory to create named clients.</param>
        /// <param name="configuration">Configuration to retrieve the Zeebe URL.</param>
        /// <exception cref="System.Exception">Thrown if 'Zeebe:RestApiUrl' is missing.</exception>
        public ZeebeRestClient(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClient = httpClientFactory.CreateClient("Zeebe");
            var zeebeRestApiUrl = configuration.GetValue<string>("Zeebe:RestApiUrl");
            if (string.IsNullOrEmpty(zeebeRestApiUrl))
            {
                throw new System.Exception("Zeebe:RestApiUrl is not configured.");
            }
            _httpClient.BaseAddress = new System.Uri(zeebeRestApiUrl);
        }

        /// <summary>
        /// Starts a new instance of a BPMN process.
        /// </summary>
        /// <param name="bpmnProcessId">The ID of the process definition (e.g., "Process_OrderProcessing").</param>
        /// <param name="variables">Process variables to initialize.</param>
        /// <returns>The unique key of the started process instance.</returns>
        public async Task<string> StartWorkflowInstance(string bpmnProcessId, object variables)
        {
            var payload = new { bpmnProcessId, variables };
            var jsonPayload = JsonSerializer.Serialize(payload);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("v1/process-instances", content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(responseContent);
            return result.GetProperty("processInstanceKey").GetString() ?? throw new System.Exception("Failed to extract processInstanceKey from Zeebe response.");
        }

        /// <summary>
        /// Retrieves the state of a process instance.
        /// </summary>
        /// <param name="processInstanceId">The unique key of the instance.</param>
        /// <returns>A DTO containing instance details.</returns>
        public async Task<ZeebeProcessInstanceDto> GetProcessInstance(string processInstanceId)
        {
            var response = await _httpClient.GetAsync($"v1/process-instances/{processInstanceId}");
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ZeebeProcessInstanceDto>(responseContent) ?? throw new System.Exception("Failed to deserialize Zeebe process instance response.");
        }
    }
}
