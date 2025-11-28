/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System.Text.Json;
using MassTransit;
using MediatR;
using StorIA.Core.Application.Features.Manufacturing.WorkOrders.Queries;
using Zeebe.Client;
using Zeebe.Client.Api.Responses;

namespace StorIA.Api.Workers.Manufacturing
{
    /// <summary>
    /// Worker responsible for checking if sufficient raw materials exist for a production run.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This worker sends a <see cref="GetMaterialAvailabilityQuery"/> to the application layer to check stock levels.
    /// </para>
    /// <para>
    /// It updates the workflow variables with the result (<c>materialsAvailable</c>, <c>missingMaterials</c>),
    /// allowing the process to branch based on availability.
    /// </para>
    /// </remarks>
    public class CheckMaterialAvailabilityWorker : IConsumer<IJob>
    {
        private readonly IMediator _mediator;
        private readonly IZeebeClient _zeebeClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="CheckMaterialAvailabilityWorker"/> class.
        /// </summary>
        /// <param name="mediator">The MediatR instance.</param>
        /// <param name="zeebeClient">The Zeebe client.</param>
        public CheckMaterialAvailabilityWorker(IMediator mediator, IZeebeClient zeebeClient)
        {
            _mediator = mediator;
            _zeebeClient = zeebeClient;
        }

        /// <summary>
        /// Consumes the job, executes the availability query, and returns the result.
        /// </summary>
        /// <param name="context">The consumer context.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task Consume(ConsumeContext<IJob> context)
        {
            var job = context.Message;
            var jobVariables = JsonSerializer.Deserialize<JobVariables>(job.Variables);

            if (jobVariables == null) { return; }

            // QUERY:
            var query = new GetMaterialAvailabilityQuery
            {
                BOMId = jobVariables.BomId,
                QuantityToProduce = jobVariables.QuantityToProduce
            };

            // EXECUTION:
            var result = await _mediator.Send(query, context.CancellationToken);

            // OUTPUT:
            var resultVariables = new { materialsAvailable = result.CanProceed, missingMaterials = result.MissingMaterials };

            // COMPLETION:
            await _zeebeClient.NewCompleteJobCommand(job.Key)
                .Variables(JsonSerializer.Serialize(resultVariables))
                .Send(context.CancellationToken);
        }

        private class JobVariables
        {
            public Guid BomId { get; set; }
            public decimal QuantityToProduce { get; set; }
        }
    }
}
