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
/// A background worker that subscribes to 'manual-review' jobs from the Zeebe workflow engine.
/// This worker implements the "Worker-to-Command" pattern for the exception path.
/// </summary>
public class ManualReviewWorker : BackgroundService
{
    private readonly ILogger<ManualReviewWorker> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IServiceProvider _serviceProvider;
    private readonly string? _zeebeRestApiUrl;

    private const string WorkerId = "manual-review-worker";
    private const string JobType = "manual-review";

    public ManualReviewWorker(ILogger<ManualReviewWorker> logger, IHttpClientFactory httpClientFactory, IServiceProvider serviceProvider, IConfiguration configuration)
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
            _logger.LogWarning("Zeebe:RestApiUrl is not configured. The ManualReviewWorker will not run.");
            return;
        }

        _logger.LogInformation("ManualReviewWorker started. Subscribing to job type '{JobType}'", JobType);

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
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred in the ManualReviewWorker loop. Retrying in 10 seconds.");
                await Task.Delay(10000, stoppingToken);
            }
        }

        _logger.LogInformation("ManualReviewWorker stopped.");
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

            await using var scope = _serviceProvider.CreateAsyncScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var command = new FlagOrderForManualReviewCommand { OrderId = orderId };
            await mediator.Send(command, cancellationToken);

            _logger.LogInformation("Successfully sent FlagOrderForManualReviewCommand for OrderId {OrderId}", orderId);

            await CompleteJobAsync(job.key, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process job {JobKey}. Marking as failed.", job.key);
            await FailJobAsync(job.key, ex.Message, cancellationToken);
        }
    }

    private async Task<ZeebeJob[]> ActivateJobsAsync(CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient("Zeebe");
        var payload = new
        {
            type = JobType,
            worker = WorkerId,
            maxJobsToActivate = 5,
            timeout = "PT1M"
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
        var payload = new { errorMessage, retries = 0 };
        await client.PostAsJsonAsync($"v1/jobs/{jobKey}/failures", payload, cancellationToken);
    }
}
