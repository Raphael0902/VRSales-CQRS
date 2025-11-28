using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Zeebe.Client.Api.Responses;
using Zeebe.Client.Api.Worker;
using IZeebeClient = Zeebe.Client.IZeebeClient;

namespace StorIA.Api.Workers.HRM
{
    /// <summary>
    /// Background worker that generates bank remittance files for payroll payments.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This worker listens for "GenerateBankFileWorker" jobs and appends payment details to a CSV file.
    /// </para>
    /// <para>
    /// <b>Thread Safety:</b> It uses a <see cref="SemaphoreSlim"/> to ensure that file writes are atomic
    /// and thread-safe, preventing data corruption when multiple jobs are processed concurrently.
    /// </para>
    /// </remarks>
    public class GenerateBankFileWorker : BackgroundService
    {
        private readonly IZeebeClient _zeebeClient;
        private readonly ILogger<GenerateBankFileWorker> _logger;

        // CONCURRENCY CONTROL:
        // Semaphore to synchronize file access across multiple threads within this instance.
        // Note: In a horizontal scaling scenario (multiple pods), a distributed lock (e.g., Redis) would be required.
        private static readonly SemaphoreSlim _fileLock = new(1, 1);

        /// <summary>
        /// Initializes a new instance of the <see cref="GenerateBankFileWorker"/> class.
        /// </summary>
        /// <param name="zeebeClient">The Zeebe client.</param>
        /// <param name="logger">The logger instance.</param>
        public GenerateBankFileWorker(IZeebeClient zeebeClient, ILogger<GenerateBankFileWorker> logger)
        {
            _zeebeClient = zeebeClient;
            _logger = logger;
        }

        /// <summary>
        /// Starts the worker polling loop.
        /// </summary>
        /// <param name="stoppingToken">Cancellation token.</param>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var scope = _zeebeClient.NewWorker()
                .JobType("GenerateBankFileWorker")
                .Handler(HandleJob)
                // SEQUENTIAL PROCESSING:
                // MaxJobsActive is set to 1 to minimize contention on the file lock,
                // though the semaphore handles safety.
                .MaxJobsActive(1)
                .Name(nameof(GenerateBankFileWorker))
                .PollInterval(TimeSpan.FromSeconds(10))
                .PollingTimeout(TimeSpan.FromSeconds(30))
                .Timeout(TimeSpan.FromMinutes(2))
                .Open();

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        /// <summary>
        /// Handles the job execution.
        /// </summary>
        private async Task HandleJob(IJobClient client, IJob job)
        {
            _logger.LogInformation("Handling job for GenerateBankFileWorker...");

            try
            {
                var variables = JsonSerializer.Deserialize<PayrollRunVariables>(job.Variables);
                if (variables == null) throw new ArgumentException("Variables null");

                var filePath = await CreateRemittanceFileAsync(variables);

                await client.NewCompleteJobCommand(job.Key).Send();

                _logger.LogInformation("Successfully generated bank remittance line for employee {EmployeeId} in file {FilePath}", variables.EmployeeId, filePath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to handle job for GenerateBankFileWorker");
                await client.NewFailCommand(job.Key)
                    .Retries(job.Retries - 1)
                    .ErrorMessage(ex.Message)
                    .Send();
            }
        }

        /// <summary>
        /// Appends the payment details to the daily remittance file.
        /// </summary>
        /// <param name="variables">The payroll variables containing payment info.</param>
        /// <returns>The path to the generated file.</returns>
        private async Task<string> CreateRemittanceFileAsync(PayrollRunVariables variables)
        {
            var outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output", "bank_files");
            Directory.CreateDirectory(outputDir);

            // FILE NAMING: One file per day.
            var fileName = $"payroll_remittance_{DateTime.UtcNow:yyyyMMdd}.csv";
            var filePath = Path.Combine(outputDir, fileName);

            // CONTENT FORMAT: EmployeeId,Amount,TransactionDateUTC
            var csvLine = $"{variables.EmployeeId},{variables.NetPay:F2},{DateTime.UtcNow:O}{Environment.NewLine}";

            // CRITICAL SECTION:
            // Acquire lock to write to file.
            await _fileLock.WaitAsync();
            try
            {
                if (!File.Exists(filePath))
                {
                    // HEADER:
                    await File.WriteAllTextAsync(filePath, $"EmployeeId,Amount,TransactionDateUTC{Environment.NewLine}");
                }

                // APPEND:
                await File.AppendAllTextAsync(filePath, csvLine, Encoding.UTF8);
            }
            finally
            {
                _fileLock.Release();
            }

            return filePath;
        }
    }
}
