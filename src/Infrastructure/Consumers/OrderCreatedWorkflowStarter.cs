using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

using StorIA.Core.Domain.Events.Sales;

namespace StorIA.Infrastructure.Consumers
{
    /// <summary>
    /// Listens for the <see cref="OrderCreatedEvent"/> and instantiates a new business process in the Workflow Engine (Camunda Zeebe).
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Integration Pattern:</b>
    /// Uses the "Process Manager" / "Saga" starter pattern. When an order is created, it kicks off the long-running
    /// order fulfillment process.
    /// </para>
    /// </remarks>
    public class OrderCreatedWorkflowStarter : INotificationHandler<OrderCreatedEvent>
    {
        private const string ProcessId = "Process_OrderProcessing";
        private readonly ILogger<OrderCreatedWorkflowStarter> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string? _zeebeRestApiUrl;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderCreatedWorkflowStarter"/>.
        /// </summary>
        public OrderCreatedWorkflowStarter(ILogger<OrderCreatedWorkflowStarter> logger, IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _zeebeRestApiUrl = configuration.GetValue<string>("Zeebe:RestApiUrl");
        }

        /// <summary>
        /// Starts the workflow instance.
        /// </summary>
        public async Task Handle(OrderCreatedEvent notification, CancellationToken cancellationToken)
        {
            // Fail-safe: If workflow engine is not configured, skip gracefully.
            if (string.IsNullOrEmpty(_zeebeRestApiUrl))
            {
                _logger.LogWarning("Zeebe:RestApiUrl is not configured. Cannot start workflow for OrderCreatedEvent.");
                return;
            }

            _logger.LogInformation("Handling OrderCreatedEvent for OrderId: {OrderId}. Starting workflow.", notification.OrderId);

            var variables = new
            {
                orderId = notification.OrderId,
                orderTotal = notification.OrderTotal,
                customerTier = notification.CustomerTier
            };

            try
            {
                var client = _httpClientFactory.CreateClient("Zeebe");
                var payload = new { bpmnProcessId = ProcessId, variables };
                var jsonPayload = JsonSerializer.Serialize(payload);
                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                // Call Zeebe REST API
                var response = await client.PostAsync("v1/process-instances", content, cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
                    _logger.LogInformation("Successfully started workflow instance for process {ProcessId}. Response: {Response}", ProcessId, responseContent);
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync(cancellationToken);
                    _logger.LogError("Failed to start instance of process {ProcessId}. Status: {StatusCode}, Error: {Error}", ProcessId, response.StatusCode, error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while starting instance of process {ProcessId} for OrderId {OrderId}", ProcessId, notification.OrderId);
            }
        }
    }
}
