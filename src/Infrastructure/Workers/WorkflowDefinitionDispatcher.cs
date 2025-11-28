using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using MassTransit;

using MediatR;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Events.Sales;

namespace StorIA.Infrastructure.Workers
{
    /// <summary>
    /// A background service responsible for the automated deployment of BPMN/DMN workflow definitions
    /// to the Zeebe engine upon application startup.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Design:</b>
    /// Scans a configured directory (`Workflows`) for standard BPMN 2.0 XML files and DMN decision tables.
    /// Uses the Zeebe REST API to deploy them.
    /// </para>
    /// <para>
    /// <b>Operational Impact:</b>
    /// Ensures that the execution engine is always synchronized with the latest process definitions
    /// bundled with the application version.
    /// </para>
    /// </remarks>
    public class WorkflowDefinitionDispatcher : BackgroundService
    {
        private const string WorkflowDirectory = "Workflows";
        private readonly ILogger<WorkflowDefinitionDispatcher> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IServiceProvider _serviceProvider;
        private readonly string? _zeebeRestApiUrl;

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkflowDefinitionDispatcher"/>.
        /// </summary>
        public WorkflowDefinitionDispatcher(
            ILogger<WorkflowDefinitionDispatcher> logger,
            IHttpClientFactory httpClientFactory,
            IServiceProvider serviceProvider,
            IConfiguration configuration)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _serviceProvider = serviceProvider;
            _zeebeRestApiUrl = configuration.GetValue<string>("Zeebe:RestApiUrl");
        }

        /// <summary>
        /// Executes the deployment logic.
        /// </summary>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (string.IsNullOrEmpty(_zeebeRestApiUrl))
            {
                _logger.LogWarning("Zeebe:RestApiUrl is not configured. Workflow definitions will not be deployed.");
                return;
            }

            if (!Directory.Exists(WorkflowDirectory))
            {
                _logger.LogWarning("'{WorkflowDirectory}' directory not found. No workflows to deploy.", WorkflowDirectory);
                return;
            }

            _logger.LogInformation("WorkflowDefinitionDispatcher is starting.");

            await DeployWorkflows(stoppingToken);

            _logger.LogInformation("Initial workflow deployment complete.");
        }

        private async Task DeployWorkflows(CancellationToken cancellationToken)
        {
            var zeebeClient = _httpClientFactory.CreateClient("Zeebe");

            var workflowFiles = Directory.EnumerateFiles(WorkflowDirectory, "*.*", SearchOption.AllDirectories)
                .Where(f => f.EndsWith(".bpmn") || f.EndsWith(".dmn"));

            foreach (var file in workflowFiles)
            {
                try
                {
                    var fileBytes = await File.ReadAllBytesAsync(file, cancellationToken);
                    var multipartContent = new MultipartFormDataContent
                    {
                        { new ByteArrayContent(fileBytes), "resource", Path.GetFileName(file) }
                    };

                    var response = await zeebeClient.PostAsync("v1/deployments", multipartContent, cancellationToken);

                    if (response.IsSuccessStatusCode)
                    {
                        _logger.LogInformation("Successfully deployed workflow definition: {FileName}", Path.GetFileName(file));
                    }
                    else
                    {
                        var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                        _logger.LogError("Failed to deploy workflow {FileName}. Status: {StatusCode}. Reason: {ErrorContent}",
                            Path.GetFileName(file), response.StatusCode, errorContent);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while deploying workflow file {FileName}", Path.GetFileName(file));
                }
            }
        }
    }
}
