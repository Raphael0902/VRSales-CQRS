/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System.Text.Json;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;
using Zeebe.Client;
using Zeebe.Client.Api.Responses;
using StorIA.Core.Domain.ReadModels;

namespace StorIA.Api.Workers.HRM
{
    /// <summary>
    /// Worker responsible for fetching active employees for a specific tenant.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This worker is implemented as a MassTransit consumer, which likely means the application uses
    /// an adapter to bridge Zeebe jobs to MassTransit consumers, or this is a direct message consumer.
    /// </para>
    /// <para>
    /// It queries the read model for active employees and updates the workflow variables with the list of IDs.
    /// </para>
    /// </remarks>
    public class FetchEmployeesWorker : IConsumer<IJob>
    {
        private readonly AppDbContext _dbContext;
        private readonly IZeebeClient _zeebeClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="FetchEmployeesWorker"/> class.
        /// </summary>
        /// <param name="dbContext">The database context for querying read models.</param>
        /// <param name="zeebeClient">The Zeebe client for completing the job.</param>
        public FetchEmployeesWorker(AppDbContext dbContext, IZeebeClient zeebeClient)
        {
            _dbContext = dbContext;
            _zeebeClient = zeebeClient;
        }

        /// <summary>
        /// Consumes the job message, fetches active employees, and completes the job.
        /// </summary>
        /// <param name="context">The consumption context containing the job.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task Consume(ConsumeContext<IJob> context)
        {
            var job = context.Message;

            // DESERIALIZE:
            // Extract the tenant ID from the job variables.
            var jobVariables = JsonSerializer.Deserialize<JobVariables>(job.Variables);

            if (jobVariables == null)
            {
                // Note: In a real scenario, we should probably fail the job here.
                return;
            }

            // QUERY:
            // Fetch all active employee IDs for the given tenant.
            // Using AsNoTracking for performance as this is a read-only operation.
            var activeEmployees = await _dbContext.Set<EmployeeReadModel>()
                .AsNoTracking()
                .Where(e => e.TenantId == jobVariables.TenantId && e.IsActive)
                .Select(e => e.Id)
                .ToListAsync(context.CancellationToken);

            // VARIABLES:
            // Prepare the variables to update in the workflow instance.
            var resultVariables = new { employeeIds = activeEmployees };

            // COMPLETION:
            // Signal completion to the Zeebe broker.
            await _zeebeClient.NewCompleteJobCommand(job.Key)
                .Variables(JsonSerializer.Serialize(resultVariables))
                .Send(context.CancellationToken);
        }

        /// <summary>
        /// DTO for job input variables.
        /// </summary>
        private class JobVariables
        {
            public Guid TenantId { get; set; }
        }
    }
}
