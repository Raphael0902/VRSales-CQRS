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
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StorIA.Core.Application.Features.Procurement.Commands;
using StorIA.Core.Application.Features.Procurement.Queries;
using StorIA.Core.Domain.Entities;
using StorIA.Infrastructure.Security;

namespace StorIA.Api.Controllers;

/// <summary>
/// Controller for managing the procurement lifecycle (Source-to-Pay).
/// </summary>
/// <remarks>
/// <para>
/// Covers functionality for:
/// - Supplier Management
/// - Purchase Orders (PO)
/// - Goods Receipt
/// - Supplier Invoicing
/// </para>
/// </remarks>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/procurement")]
[Authorize]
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

    // --- Suppliers ---

    /// <summary>
    /// Registers a new supplier in the system.
    /// </summary>
    /// <param name="command">The supplier details.</param>
    /// <returns>The supplier ID.</returns>
    [HttpPost("suppliers")]
    [HasPermission("procurement.suppliers.write")]
    public async Task<IActionResult> CreateSupplier([FromBody] CreateSupplierCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetSupplierById), new { id = result }, result);
    }

    /// <summary>
    /// Retrieves supplier details by ID.
    /// </summary>
    /// <param name="id">The supplier ID.</param>
    /// <returns>The supplier details.</returns>
    [HttpGet("suppliers/{id:guid}")]
    [HasPermission("procurement.suppliers.read")]
    public async Task<IActionResult> GetSupplierById(Guid id)
    {
        var query = new GetSupplierByIdQuery(id);
        var result = await _mediator.Send(query);
        return result != null ? Ok(result) : NotFound();
    }

    // --- Purchase Orders ---

    /// <summary>
    /// Creates a new Purchase Order (PO).
    /// </summary>
    /// <param name="command">The PO details including line items.</param>
    /// <returns>The PO ID.</returns>
    [HttpPost("purchase-orders")]
    [HasPermission("procurement.purchaseorders.write")]
    public async Task<IActionResult> CreatePurchaseOrder([FromBody] CreatePurchaseOrderCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetPurchaseOrderById), new { id = result }, result);
    }

    /// <summary>
    /// Approves a Purchase Order, changing its status to 'Approved' or 'Sent'.
    /// </summary>
    /// <param name="id">The PO ID.</param>
    /// <returns>No Content.</returns>
    [HttpPost("purchase-orders/{id:guid}/approve")]
    [HasPermission("procurement.purchaseorders.approve")]
    public async Task<IActionResult> ApprovePurchaseOrder(Guid id)
    {
        var command = new ApprovePurchaseOrderCommand(id);
        await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Retrieves a Purchase Order by ID.
    /// </summary>
    /// <param name="id">The PO ID.</param>
    /// <returns>The PO details.</returns>
    [HttpGet("purchase-orders/{id:guid}")]
    [HasPermission("procurement.purchaseorders.read")]
    public async Task<IActionResult> GetPurchaseOrderById(Guid id)
    {
        var query = new GetPurchaseOrderByIdQuery(id);
        var result = await _mediator.Send(query);
        return result != null ? Ok(result) : NotFound();
    }

    /// <summary>
    /// Retrieves the audit history for a Purchase Order.
    /// </summary>
    /// <param name="id">The PO ID.</param>
    /// <returns>A list of historical events.</returns>
    [HttpGet("purchase-orders/{id:guid}/history")]
    [HasPermission("procurement.purchaseorders.read")]
    public async Task<IActionResult> GetPurchaseOrderHistory(Guid id)
    {
        var query = new GetPurchaseOrderHistoryQuery(id);
        var result = await _mediator.Send(query);
        return result != null ? Ok(result) : NotFound();
    }

    // --- Goods Receipt ---

    /// <summary>
    /// Registers the receipt of goods against a Purchase Order.
    /// </summary>
    /// <param name="command">The goods receipt details.</param>
    /// <returns>The Receipt ID.</returns>
    [HttpPost("goods-receipts")]
    [HasPermission("procurement.goodsreceipts.write")]
    public async Task<IActionResult> RegisterGoodsReceipt([FromBody] RegisterGoodsReceiptCommand command)
    {
        var result = await _mediator.Send(command);
        // Note: Ideally points to GetGoodsReceiptById
        return CreatedAtAction(null, new { id = result }, result);
    }

    // --- Supplier Invoices ---

    /// <summary>
    /// Registers an incoming invoice from a supplier.
    /// </summary>
    /// <param name="command">The invoice details.</param>
    /// <returns>The Invoice ID.</returns>
    [HttpPost("supplier-invoices")]
    [HasPermission("procurement.supplierinvoices.write")]
    public async Task<IActionResult> RegisterSupplierInvoice([FromBody] RegisterSupplierInvoiceCommand command)
    {
        var result = await _mediator.Send(command);
        // Note: Ideally points to GetSupplierInvoiceById
        return CreatedAtAction(null, new { id = result }, result);
    }

    /// <summary>
    /// Lists all open payables (unpaid supplier invoices).
    /// </summary>
    /// <returns>A list of open payables.</returns>
    [HttpGet("payables/open")]
    [HasPermission("procurement.payables.read")]
    public async Task<IActionResult> GetOpenPayables()
    {
        var query = new GetOpenPayablesQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}
