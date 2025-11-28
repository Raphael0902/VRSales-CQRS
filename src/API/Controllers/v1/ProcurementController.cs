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
using MediatR;
using Microsoft.AspNetCore.Mvc;
using StorIA.Core.Application.Features.Procurement.Commands;
using StorIA.Core.Application.Features.Procurement.Queries;

namespace StorIA.Api.Controllers.v1;

/// <summary>
/// V1 Controller for Procurement operations.
/// </summary>
/// <remarks>
/// <para>
/// Handles Suppliers, Purchase Orders, Goods Receipts, and Supplier Invoices.
/// </para>
/// </remarks>
[ApiController]
[Route("api/v1/[controller]")]
public class ProcurementController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProcurementController"/> class.
    /// </summary>
    /// <param name="mediator">The MediatR instance.</param>
    public ProcurementController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // Suppliers

    /// <summary>
    /// Creates a new supplier.
    /// </summary>
    /// <param name="command">The supplier details.</param>
    /// <returns>The ID of the new supplier.</returns>
    [HttpPost("suppliers")]
    public async Task<IActionResult> CreateSupplier([FromBody] CreateSupplierCommand command)
    {
        var supplierId = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetSupplier), new { id = supplierId }, null);
    }

    /// <summary>
    /// Retrieves a supplier by ID.
    /// </summary>
    /// <param name="id">The supplier ID.</param>
    /// <returns>The supplier details.</returns>
    [HttpGet("suppliers/{id}")]
    public async Task<IActionResult> GetSupplier(Guid id)
    {
        var supplier = await _mediator.Send(new GetSupplierByIdQuery(id));
        return supplier != null ? Ok(supplier) : NotFound();
    }

    // Purchase Orders

    /// <summary>
    /// Creates a new Purchase Order.
    /// </summary>
    /// <param name="command">The PO details.</param>
    /// <returns>The ID of the new PO.</returns>
    [HttpPost("purchase-orders")]
    public async Task<IActionResult> CreatePurchaseOrder([FromBody] CreatePurchaseOrderCommand command)
    {
        var purchaseOrderId = await _mediator.Send(command);
        return Ok(new { Id = purchaseOrderId });
    }

    /// <summary>
    /// Approves a Purchase Order.
    /// </summary>
    /// <param name="id">The PO ID.</param>
    /// <returns>No Content.</returns>
    [HttpPost("purchase-orders/{id}/approve")]
    public async Task<IActionResult> ApprovePurchaseOrder(Guid id)
    {
        await _mediator.Send(new ApprovePurchaseOrderCommand(id));
        return NoContent();
    }

    /// <summary>
    /// Retrieves the history of a Purchase Order.
    /// </summary>
    /// <param name="id">The PO ID.</param>
    /// <returns>The PO history.</returns>
    [HttpGet("purchase-orders/{id}/history")]
    public async Task<IActionResult> GetPurchaseOrderHistory(Guid id)
    {
        var history = await _mediator.Send(new GetPurchaseOrderHistoryQuery(id));
        return Ok(history);
    }

    // Goods Receipts

    /// <summary>
    /// Registers a Goods Receipt.
    /// </summary>
    /// <param name="command">The receipt details.</param>
    /// <returns>The ID of the created receipt.</returns>
    [HttpPost("goods-receipts")]
    public async Task<IActionResult> RegisterGoodsReceipt([FromBody] RegisterGoodsReceiptCommand command)
    {
        var goodsReceiptId = await _mediator.Send(command);
        return Ok(new { Id = goodsReceiptId });
    }

    // Supplier Invoices

    /// <summary>
    /// Registers a Supplier Invoice.
    /// </summary>
    /// <param name="command">The invoice details.</param>
    /// <returns>The ID of the created invoice.</returns>
    [HttpPost("supplier-invoices")]
    public async Task<IActionResult> RegisterSupplierInvoice([FromBody] RegisterSupplierInvoiceCommand command)
    {
        var supplierInvoiceId = await _mediator.Send(command);
        return Ok(new { Id = supplierInvoiceId });
    }

    /// <summary>
    /// Retrieves open payables.
    /// </summary>
    /// <returns>A list of unpaid invoices.</returns>
    [HttpGet("supplier-invoices/open-payables")]
    public async Task<IActionResult> GetOpenPayables()
    {
        var payables = await _mediator.Send(new GetOpenPayablesQuery());
        return Ok(payables);
    }
}
