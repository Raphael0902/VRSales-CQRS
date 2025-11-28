using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Financials.Commands;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Zeebe.Client.Api.Responses;
using Zeebe.Client.Api.Worker;
using IZeebeClient = Zeebe.Client.IZeebeClient;

namespace StorIA.Api.Workers.HRM
{
    /// <summary>
    /// Background worker that creates financial journal entries for payroll runs.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This worker handles the "CreatePayrollJournalEntryWorker" job in the payroll workflow.
    /// </para>
    /// <para>
    /// It resolves the necessary GL accounts (Salary Expense, Cash, Taxes Payable) and issues a
    /// <see cref="CreateJournalEntryCommand"/> via MediatR to record the transaction.
    /// </para>
    /// </remarks>
    public class CreatePayrollJournalEntryWorker : BackgroundService
    {
        private readonly IZeebeClient _zeebeClient;
        private readonly ILogger<CreatePayrollJournalEntryWorker> _logger;
        private readonly IServiceProvider _serviceProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePayrollJournalEntryWorker"/> class.
        /// </summary>
        /// <param name="zeebeClient">The Zeebe client.</param>
        /// <param name="logger">The logger instance.</param>
        /// <param name="serviceProvider">The service provider for resolving scoped services.</param>
        public CreatePayrollJournalEntryWorker(IZeebeClient zeebeClient, ILogger<CreatePayrollJournalEntryWorker> logger, IServiceProvider serviceProvider)
        {
            _zeebeClient = zeebeClient;
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// Starts the worker polling loop.
        /// </summary>
        /// <param name="stoppingToken">Cancellation token.</param>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var scope = _zeebeClient.NewWorker()
                .JobType("CreatePayrollJournalEntryWorker")
                .Handler(HandleJob)
                .MaxJobsActive(5)
                .Name(nameof(CreatePayrollJournalEntryWorker))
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
            _logger.LogInformation("Handling job for CreatePayrollJournalEntryWorker (JobKey: {JobKey})...", job.Key);

            // SCOPE: Create a new scope for MediatR and other scoped services.
            using var scope = _serviceProvider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            var userResolver = scope.ServiceProvider.GetRequiredService<IUserResolverService>();
            var accountConfigService = scope.ServiceProvider.GetRequiredService<IAccountConfigurationService>();

            try
            {
                var variables = JsonSerializer.Deserialize<PayrollRunVariables>(job.Variables);
                if (variables == null) throw new ArgumentException("Job variables null");

                // ACCOUNT RESOLUTION:
                // Dynamic resolution of GL accounts based on configuration.
                var salaryExpenseAccountId = await accountConfigService.GetAccountIdForAsync("SalaryExpense");
                var cashAccountId = await accountConfigService.GetAccountIdForAsync("CashAsset");
                var taxesPayableAccountId = await accountConfigService.GetAccountIdForAsync("TaxesPayable");

                // COMMAND CREATION:
                // Construct the double-entry journal command.
                var command = new CreateJournalEntryCommand(
                    userResolver.GetTenantId(),
                    DateTime.UtcNow,
                    $"Payroll for employee {variables.EmployeeId} in run {variables.PayrollRunId}",
                    new List<CreateJournalEntryCommand.TransactionLine>
                    {
                        // DEBIT Salary Expense
                        new(salaryExpenseAccountId, variables.GrossPay, 0),
                        // CREDIT Cash (Net Pay)
                        new(cashAccountId, 0, variables.NetPay),
                        // CREDIT Taxes Payable
                        new(taxesPayableAccountId, 0, variables.IncomeTax)
                    }
                ) { CorrelationId = variables.PayrollRunId };

                // DISPATCH:
                await mediator.Send(command);

                // COMPLETE:
                await client.NewCompleteJobCommand(job.Key).Send();

                _logger.LogInformation("Successfully processed journal entry for payroll run {PayrollRunId}", variables.PayrollRunId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to handle job for CreatePayrollJournalEntryWorker (JobKey: {JobKey})", job.Key);
                await client.NewFailCommand(job.Key)
                    .Retries(job.Retries - 1)
                    .ErrorMessage(ex.Message)
                    .Send();
            }
        }
    }
}
