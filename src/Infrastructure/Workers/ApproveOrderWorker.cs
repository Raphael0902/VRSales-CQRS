using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Features.Sales.Commands;

namespace StorIA.Infrastructure.Workers;

/// <summary>
/// A background worker that subscribes to 'approve-order' jobs from the Zeebe workflow engine.
/// This worker implements the "Worker-to-Command" pattern.
/// </summary>
public class ApproveOrderWorker : BackgroundService
{
    private readonly ILogger<ApproveOrderWorker> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IServiceProvider _serviceProvider;
    private readonly string? _zeebeRestApiUrl;

    private const string WorkerId = "approve-order-worker";
    private const string JobType = "approve-order";

    public ApproveOrderWorker(ILogger<ApproveOrderWorker> logger, IHttpClientFactory httpClientFactory, IServiceProvider serviceProvider, IConfiguration configuration)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
        _serviceProvider = serviceProvider;
        _zeebeRestApiUrl = configuration.GetValue<string>("Zeebe:RestApiUrl");
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (string.IsNullOrEmpty(_zeebeRestApiUrl))
        {
            _logger.LogWarning("Zeebe:RestApiUrl is not configured. The ApproveOrderWorker will not run.");
            return;
        }

        _logger.LogInformation("ApproveOrderWorker started. Subscribing to job type '{JobType}'", JobType);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var jobs = await ActivateJobsAsync(stoppingToken);
                foreach (var job in jobs)
                {
                    await ProcessJobAsync(job, stoppingToken);
                }
            }
            catch (OperationCanceledException)
            {
                // This is expected when the service is stopping.
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred in the ApproveOrderWorker loop. Retrying in 10 seconds.");
                await Task.Delay(10000, stoppingToken);
            }
        }

        _logger.LogInformation("ApproveOrderWorker stopped.");
    }

    private async Task ProcessJobAsync(ZeebeJob job, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Processing job {JobKey} for process instance {ProcessInstanceKey}", job.key, job.processInstanceKey);

        try
        {
            if (!job.variables.TryGetProperty("orderId", out var orderIdElement) || !orderIdElement.TryGetGuid(out var orderId))
            {
                throw new InvalidOperationException("Job variables did not contain a valid 'orderId'.");
            }

            // --- The "Worker-to-Command" Pattern ---
            // Create a new DI scope to resolve scoped services like MediatR.
            await using var scope = _serviceProvider.CreateAsyncScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            // Create and send the command.
            var command = new ApproveOrderCommand { OrderId = orderId };
            await mediator.Send(command, cancellationToken);

            _logger.LogInformation("Successfully sent ApproveOrderCommand for OrderId {OrderId}", orderId);

            // Mark the job as complete in Zeebe.
            await CompleteJobAsync(job.key, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process job {JobKey}. Marking as failed.", job.key);
            await FailJobAsync(job.key, ex.Message, cancellationToken);
        }
    }

    // --- Zeebe Interaction Methods (boilerplate) ---

    private async Task<ZeebeJob[]> ActivateJobsAsync(CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient("Zeebe");
        var payload = new
        {
            type = JobType,
            worker = WorkerId,
            maxJobsToActivate = 5,
            timeout = "PT1M" // 1 minute
        };
        var response = await client.PostAsJsonAsync("v1/jobs/activations", payload, cancellationToken);
        response.EnsureSuccessStatusCode();
        var activatedJobs = await response.Content.ReadFromJsonAsync<ActivatedJobsResponse>(cancellationToken: cancellationToken);
        return activatedJobs?.jobs ?? Array.Empty<ZeebeJob>();
    }

    private async Task CompleteJobAsync(long jobKey, CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient("Zeebe");
        var response = await client.PostAsJsonAsync($"v1/jobs/{jobKey}/completions", new { }, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private async Task FailJobAsync(long jobKey, string errorMessage, CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient("Zeebe");
        var payload = new { errorMessage, retries = 0 }; // Fail permanently
        await client.PostAsJsonAsync($"v1/jobs/{jobKey}/failures", payload, cancellationToken);
    }

}
