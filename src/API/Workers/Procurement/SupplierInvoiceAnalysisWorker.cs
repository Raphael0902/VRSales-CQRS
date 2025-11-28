using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces.Services;
using Zeebe.Client;
using Zeebe.Client.Api.Responses;
using Zeebe.Client.Api.Worker;

namespace StorIA.Api.Workers.Procurement;

/// <summary>
/// Background worker that performs anomaly analysis on supplier invoices.
/// </summary>
/// <remarks>
/// <para>
/// This worker subscribes to 'supplier-invoice-analysis' jobs from Zeebe.
/// It invokes the <see cref="ISupplierInvoiceAnalysisService"/> to check for anomalies (e.g., price spikes, duplicate items)
/// and reports the result back to the workflow engine.
/// </para>
/// </remarks>
public class SupplierInvoiceAnalysisWorker : BackgroundService
{
    private readonly IZeebeClient _zeebeClient;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<SupplierInvoiceAnalysisWorker> _logger;
    private IJobWorker? _worker;

    /// <summary>
    /// Initializes a new instance of the <see cref="SupplierInvoiceAnalysisWorker"/> class.
    /// </summary>
    /// <param name="zeebeClient">The Zeebe client.</param>
    /// <param name="serviceProvider">The service provider.</param>
    /// <param name="logger">The logger instance.</param>
    public SupplierInvoiceAnalysisWorker(IZeebeClient zeebeClient, IServiceProvider serviceProvider, ILogger<SupplierInvoiceAnalysisWorker> logger)
    {
        _zeebeClient = zeebeClient;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    /// <summary>
    /// Starts the worker.
    /// </summary>
    /// <param name="stoppingToken">Cancellation token.</param>
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Supplier Invoice Analysis Worker starting...");

        // REGISTER WORKER:
        // We create the worker here in ExecuteAsync to ensure the service is fully started.
        _worker = _zeebeClient.NewWorker()
            .JobType("supplier-invoice-analysis")
            .Handler(HandleJob)
            .MaxJobsActive(5)
            .Name(nameof(SupplierInvoiceAnalysisWorker))
            .PollInterval(TimeSpan.FromSeconds(10))
            .Timeout(TimeSpan.FromMinutes(1))
            .Open();

        stoppingToken.Register(() =>
        {
            _logger.LogInformation("Supplier Invoice Analysis Worker stopping...");
            _worker?.Dispose();
        });

        return Task.CompletedTask;
    }

    /// <summary>
    /// Handles the job execution.
    /// </summary>
    private async Task HandleJob(IJobClient jobClient, IJob job)
    {
        _logger.LogInformation("Received job '{JobKey}' of type '{JobType}'.", job.Key, job.Type);

        try
        {
            // SCOPE: Create scope for domain services.
            using var scope = _serviceProvider.CreateScope();
            var analysisService = scope.ServiceProvider.GetRequiredService<ISupplierInvoiceAnalysisService>();

            // DESERIALIZE:
            var invoiceData = JsonSerializer.Deserialize<SupplierInvoiceDto>(job.Variables);
            if (invoiceData == null)
            {
                _logger.LogError("Job '{JobKey}' variables could not be deserialized into SupplierInvoiceDto.", job.Key);
                // FAIL: Fatal error, do not retry (Retries = 0).
                await jobClient.NewFailCommand(job.Key).Retries(0).ErrorMessage("Failed to deserialize job variables.").Send();
                return;
            }

            // ANALYZE:
            var analysisResult = await analysisService.AnalyzeForAnomaliesAsync(invoiceData);
            _logger.LogInformation("Analysis for job '{JobKey}' completed. Anomaly detected: {IsAnomaly}", job.Key, analysisResult.IsAnomaly);

            // COMPLETE:
            var resultVariables = new
            {
                isAnomaly = analysisResult.IsAnomaly,
                anomalyConfidenceScore = analysisResult.ConfidenceScore,
                anomalyDetails = analysisResult.Details
            };

            await jobClient.NewCompleteJobCommand(job.Key)
                .Variables(JsonSerializer.Serialize(resultVariables))
                .Send();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while handling job '{JobKey}'.", job.Key);

            // RETRY: Decrement retries and return to queue.
            await jobClient.NewFailCommand(job.Key).Retries(job.Retries - 1).ErrorMessage(ex.Message).Send();
        }
    }

    /// <summary>
    /// Disposes resources.
    /// </summary>
    public override void Dispose()
    {
        _worker?.Dispose();
        base.Dispose();
        GC.SuppressFinalize(this);
    }
}
