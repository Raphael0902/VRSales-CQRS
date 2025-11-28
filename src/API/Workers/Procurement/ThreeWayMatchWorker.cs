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
using StorIA.Core.Application.Interfaces.Repositories;
using StorIA.Core.Domain.ReadModels;
using Zeebe.Client;
using Zeebe.Client.Api.Responses;
using Zeebe.Client.Api.Worker;

namespace StorIA.Api.Workers.Procurement;

/// <summary>
/// Worker responsible for performing the "Three-Way Match" validation between Purchase Order, Goods Receipt, and Invoice.
/// </summary>
/// <remarks>
/// <para>
/// This worker verifies if the invoice details match the purchase order terms and if the goods have been received.
/// </para>
/// <para>
/// <b>Validation Rules:</b>
/// <list type="bullet">
/// <item>The total amount on the invoice matches the purchase order total.</item>
/// <item>All line items on the purchase order have been fully received (QuantityReceived >= QuantityOrdered).</item>
/// </list>
/// </para>
/// </remarks>
public class ThreeWayMatchWorker : IConsumer<IJob>
{
    private readonly IZeebeClient _zeebeClient;
    private readonly IReadModelRepository<PurchaseOrderReadModel> _poRepository;
    private readonly IReadModelRepository<SupplierInvoiceReadModel> _invoiceRepository;

    /// <summary>
    /// Initializes a new instance of the <see cref="ThreeWayMatchWorker"/> class.
    /// </summary>
    /// <param name="zeebeClient">The Zeebe client.</param>
    /// <param name="poRepository">Repository for Purchase Order read models.</param>
    /// <param name="invoiceRepository">Repository for Supplier Invoice read models.</param>
    public ThreeWayMatchWorker(
        IZeebeClient zeebeClient,
        IReadModelRepository<PurchaseOrderReadModel> poRepository,
        IReadModelRepository<SupplierInvoiceReadModel> invoiceRepository)
    {
        _zeebeClient = zeebeClient;
        _poRepository = poRepository;
        _invoiceRepository = invoiceRepository;
    }

    /// <summary>
    /// Consumes the job, performs the match validation, and returns the result.
    /// </summary>
    /// <param name="context">The consumer context.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task Consume(ConsumeContext<IJob> context)
    {
        var job = context.Message;

        // VARIABLES:
        var variables = JsonSerializer.Deserialize<Dictionary<string, object>>(job.Variables);
        if (variables == null || !variables.ContainsKey("purchaseOrderId"))
        {
             // Fail gracefully or handle error
             return;
        }

        var purchaseOrderId = Guid.Parse(variables["purchaseOrderId"].ToString()!);

        // DATA FETCHING:
        var purchaseOrder = await _poRepository.GetByIdAsync(purchaseOrderId);
        // Assuming a 1:1 or 1:N relationship where we pick the invoice related to this PO logic.
        // In a real scenario, the InvoiceId might also be passed in variables.
        var invoices = await _invoiceRepository.FindAsync(i => i.PurchaseOrderId == purchaseOrderId);
        var invoice = invoices.FirstOrDefault();

        // VALIDATION LOGIC:
        bool matchSuccess = false;
        if (purchaseOrder != null && invoice != null)
        {
            // CHECK 1: Financial Match
            bool amountsMatch = purchaseOrder.TotalAmount == invoice.TotalAmount;

            // CHECK 2: Goods Receipt Match
            // Verify that for every line item, we have received at least the ordered quantity.
            bool quantitiesMatch = purchaseOrder.LineItems.All(li => li.QuantityReceived >= li.Quantity);

            matchSuccess = amountsMatch && quantitiesMatch;
        }

        // RESULT:
        var resultVariables = new { matchSuccess };

        // COMPLETION:
        await _zeebeClient.NewCompleteJobCommand(job.Key)
            .Variables(JsonSerializer.Serialize(resultVariables))
            .Send();
    }
}
