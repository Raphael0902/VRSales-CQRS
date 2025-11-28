/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 * Original File Author: Pedro Henrique (phkaiser13)
 *
 * License:
 *   Licensed under the Apache License, Version 2.0 (the "License");
 *   you may not use this file except in compliance with the License.
 *   You may obtain a copy of the License at:
 *       http://www.apache.org/licenses/LICENSE-2.0
 *   This software is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS
 *   OF ANY KIND, either express or implied. See the License for the specific language
 *   governing permissions and limitations under the License.
 *
 * Distribution & Contribution:
 *   This project is open-source and contributions are welcome. Please visit
 *   https://github.com/phkaiser13/Storia-LITE for documentation, issue tracking, and contribution guidelines.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System.Text.Json;
using MassTransit;
using MediatR;
using StorIA.Core.Application.Features.Procurement.Commands;
using Zeebe.Client;
using Zeebe.Client.Api.Responses;
using Zeebe.Client.Api.Worker;

namespace StorIA.Api.Workers.Procurement;

/// <summary>
/// Worker responsible for executing the payment approval command for a supplier invoice.
/// </summary>
/// <remarks>
/// <para>
/// This worker consumes a job from the workflow engine (or message bus adapter) containing a
/// <c>supplierInvoiceId</c>. It dispatches an <see cref="ApproveSupplierInvoiceCommand"/> to the application layer
/// to finalize the approval process.
/// </para>
/// </remarks>
public class ApprovePaymentWorker : IConsumer<IJob>
{
    private readonly IMediator _mediator;
    private readonly IZeebeClient _zeebeClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="ApprovePaymentWorker"/> class.
    /// </summary>
    /// <param name="mediator">The MediatR instance for sending commands.</param>
    /// <param name="zeebeClient">The Zeebe client for job completion.</param>
    public ApprovePaymentWorker(IMediator mediator, IZeebeClient zeebeClient)
    {
        _mediator = mediator;
        _zeebeClient = zeebeClient;
    }

    /// <summary>
    /// Consumes the job, triggers the approval command, and signals completion.
    /// </summary>
    /// <param name="context">The consumer context containing the job message.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task Consume(ConsumeContext<IJob> context)
    {
        var job = context.Message;

        // DESERIALIZE:
        // Extract the target invoice ID from the workflow variables.
        var variables = JsonSerializer.Deserialize<Dictionary<string, object>>(job.Variables);
        if (variables == null || !variables.ContainsKey("supplierInvoiceId"))
        {
            // Note: Should handle missing variable error gracefully or fail the job.
            // For now, assuming valid input as per existing logic.
            return;
        }

        var supplierInvoiceId = Guid.Parse(variables["supplierInvoiceId"].ToString()!);

        // ACTION:
        // Execute the domain logic to approve the invoice.
        await _mediator.Send(new ApproveSupplierInvoiceCommand(supplierInvoiceId));

        // COMPLETION:
        // Notify the workflow engine that the step is done.
        await _zeebeClient.NewCompleteJobCommand(job.Key).Send();
    }
}
