using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StorIA.Core.Application.Common.Interfaces;
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Zeebe.Client;
using Zeebe.Client.Api.Responses;
using Zeebe.Client.Api.Worker;

namespace StorIA.Api.Workers.HRM
{
    /// <summary>
    /// Background worker responsible for calculating the net pay of an employee during a payroll run.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This worker subscribes to the "CalculateNetPayWorker" job type in the Zeebe workflow engine.
    /// </para>
    /// <para>
    /// It calculates income tax and net pay based on gross pay and updates the workflow variables.
    /// </para>
    /// </remarks>
    public class CalculateNetPayWorker : BackgroundService
    {
        private readonly IZeebeClient _zeebeClient;
        private readonly ILogger<CalculateNetPayWorker> _logger;
        private readonly IServiceProvider _serviceProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="CalculateNetPayWorker"/> class.
        /// </summary>
        /// <param name="zeebeClient">The Zeebe client for interacting with the workflow engine.</param>
        /// <param name="logger">The logger instance.</param>
        /// <param name="serviceProvider">The service provider for resolving scoped dependencies.</param>
        public CalculateNetPayWorker(IZeebeClient zeebeClient, ILogger<CalculateNetPayWorker> logger, IServiceProvider serviceProvider)
        {
            _zeebeClient = zeebeClient;
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// Starts the worker and registers the job handler with Zeebe.
        /// </summary>
        /// <param name="stoppingToken">A token that indicates when the service is stopping.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // WORKER REGISTRATION:
            // Registers a new worker that polls for jobs of type "CalculateNetPayWorker".
            using var scope = _zeebeClient.NewWorker()
                .JobType("CalculateNetPayWorker")
                .Handler(HandleJob)
                .MaxJobsActive(5) // Backpressure control: process at most 5 jobs concurrently per instance.
                .Name(nameof(CalculateNetPayWorker))
                .PollInterval(TimeSpan.FromSeconds(10))
                .PollingTimeout(TimeSpan.FromSeconds(30))
                .Timeout(TimeSpan.FromMinutes(2)) // Lock duration: prevents other workers from picking up the same job.
                .Open();

            // BLOCKING:
            // Keep the service alive until cancellation is requested.
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        /// <summary>
        /// Handles a specific job instance assigned by the Zeebe broker.
        /// </summary>
        /// <param name="client">The job client used to send completion or failure commands.</param>
        /// <param name="job">The job details, including variables and headers.</param>
        private async Task HandleJob(IJobClient client, IJob job)
        {
            _logger.LogInformation("Handling job for CalculateNetPayWorker (JobKey: {JobKey})...", job.Key);

            // SCOPE CREATION:
            // BackgroundService is a Singleton, but TaxService might be Scoped.
            // We must create a manual scope to resolve it.
            using var scope = _serviceProvider.CreateScope();
            var taxService = scope.ServiceProvider.GetRequiredService<ITaxService>();

            try
            {
                // DESERIALIZATION:
                // Extract workflow variables.
                var variables = JsonSerializer.Deserialize<PayrollRunVariables>(job.Variables);
                if (variables == null)
                {
                    throw new ArgumentException("Job variables could not be deserialized.");
                }

                // BUSINESS LOGIC:
                var incomeTax = await taxService.CalculateIncomeTaxAsync(variables.GrossPay);
                var netPay = variables.GrossPay - incomeTax;

                var updatedVariables = new
                {
                    NetPay = netPay,
                    IncomeTax = incomeTax
                };

                // COMPLETION:
                // Send the result back to Zeebe to advance the workflow.
                await client.NewCompleteJobCommand(job.Key)
                    .Variables(JsonSerializer.Serialize(updatedVariables))
                    .Send();

                _logger.LogInformation("Successfully calculated net pay for employee {EmployeeId}. Gross: {GrossPay}, Tax: {IncomeTax}, Net: {NetPay}", variables.EmployeeId, variables.GrossPay, incomeTax, netPay);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to handle job for CalculateNetPayWorker (JobKey: {JobKey})", job.Key);

                // FAILURE HANDLING:
                // Report failure to Zeebe, allowing for retries or incident creation.
                await client.NewFailCommand(job.Key)
                    .Retries(job.Retries - 1)
                    .ErrorMessage(ex.Message)
                    .Send();
            }
        }
    }

    /// <summary>
    /// DTO representing the workflow variables for a payroll run.
    /// </summary>
    public class PayrollRunVariables
    {
        /// <summary>Gets or sets the unique identifier of the payroll run.</summary>
        public Guid PayrollRunId { get; set; }

        /// <summary>Gets or sets the employee identifier.</summary>
        public Guid EmployeeId { get; set; }

        /// <summary>Gets or sets the gross pay amount.</summary>
        public decimal GrossPay { get; set; }

        /// <summary>Gets or sets the calculated net pay amount.</summary>
        public decimal NetPay { get; set; }

        /// <summary>Gets or sets the calculated income tax amount.</summary>
        public decimal IncomeTax { get; set; }
    }
}
