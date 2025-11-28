using System;

namespace StorIA.Core.Application.DTOs;

/// <summary>
/// Represents a Data Transfer Object for a supplier invoice, typically used for financial analysis and record-keeping.
/// </summary>
/// <remarks>
/// This DTO provides a simplified view of a supplier invoice, capturing the essential information
/// needed for analytics, such as tracking spending with a particular supplier.
/// </remarks>
public class SupplierInvoiceDto
{
    /// <summary>Gets or sets the unique identifier of the invoice record.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the identifier of the supplier who issued the invoice.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the supplier's invoice number or reference code.</summary>
    public string InvoiceNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the date the invoice was issued.</summary>
    public DateTime InvoiceDate { get; set; }

    /// <summary>Gets or sets the total amount of the invoice.</summary>
    public decimal TotalAmount { get; set; }
}
