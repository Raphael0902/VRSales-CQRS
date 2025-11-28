using System;

namespace Storia.Analytics.Processor.Models;

/// <summary>
/// Represents a denormalized record in the 'fact_sales' table within the analytics data warehouse.
/// This model is optimized for fast OLAP queries and aggregations (e.g., Sum, Count, Average).
/// </summary>
public class FactSale
{
    // --- Dimension Keys ---

    /// <summary>
    /// Gets or sets the foreign key to the Customer dimension.
    /// </summary>
    public Guid CustomerId { get; set; }

    /// <summary>
    /// Gets or sets the foreign key to the Product dimension.
    /// </summary>
    public Guid ProductId { get; set; }

    // --- Degenerate Dimensions ---

    /// <summary>
    /// Gets or sets the original Order ID.
    /// Acts as a degenerate dimension allowing drill-through to the source transaction.
    /// </summary>
    public Guid OrderId { get; set; }

    // --- Measures ---

    /// <summary>
    /// Gets or sets the price per unit at the time of sale.
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Gets or sets the quantity of items sold.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Gets or sets the total line item amount (typically UnitPrice * Quantity - Discount).
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Gets or sets the discount amount applied to this line item.
    /// </summary>
    public decimal DiscountAmount { get; set; }

    // --- Timestamps ---

    /// <summary>
    /// Gets or sets the timestamp when the sale transaction was completed.
    /// This is the primary time dimension for sales analysis.
    /// </summary>
    public DateTime SaleDate { get; set; }

    /// <summary>
    /// Gets or sets the UTC timestamp when this record was inserted into the warehouse.
    /// Used for audit and ETL lag monitoring.
    /// </summary>
    public DateTime IngestedAt { get; set; } = DateTime.UtcNow;
}
