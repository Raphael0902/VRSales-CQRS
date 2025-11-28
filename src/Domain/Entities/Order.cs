using System;
using System.Collections.Generic;
using StorIA.Core.Domain.Events;

namespace StorIA.Core.Domain.Entities;

/// <summary>
/// Represents a simplified customer order entity.
/// </summary>
/// <remarks>
/// <b>Note:</b> This is a legacy entity. For full sales capabilities, use <see cref="SalesOrder"/>.
/// </remarks>
public class Order : AggregateRoot
{
    /// <summary>
    /// Foreign key referencing the customer.
    /// </summary>
    public Guid CustomerId { get; private set; }

    /// <summary>
    /// Date of the order.
    /// </summary>
    public DateTime OrderDate { get; private set; }

    /// <summary>
    /// Total order value.
    /// </summary>
    public decimal OrderTotal { get; private set; }

    /// <summary>
    /// Order status (e.g., "Pending", "Approved").
    /// </summary>
    public string Status { get; private set; }

    /// <summary>
    /// Internal collection of order lines.
    /// </summary>
    private readonly List<OrderLine> _orderLines = new();

    /// <summary>
    /// Collection of line items.
    /// </summary>
    public IReadOnlyCollection<OrderLine> OrderLines => _orderLines;

    /// <summary>
    /// Required for ORM.
    /// </summary>
#pragma warning disable CS8618
    public Order() { }
#pragma warning restore CS8618

    /// <summary>
    /// Approves the order.
    /// </summary>
    public void Approve()
    {
        if (Status != "Pending")
        {
            // In a real implementation, this would throw a domain exception.
            return;
        }

        // Apply the change by raising a new domain event.
        ApplyChange(new Events.Sales.OrderApprovedEvent(this.Id));
    }

    /// <summary>
    /// Flags the order for manual review.
    /// </summary>
    public void FlagForManualReview()
    {
        if (Status != "Pending")
        {
            return;
        }

        ApplyChange(new Events.Sales.OrderFlaggedForManualReviewEvent(this.Id));
    }

    // --- Abstract Method Implementations ---

    /// <inheritdoc />
    protected override void When(IDomainEvent @event)
    {
        switch (@event)
        {
            case Events.Sales.OrderApprovedEvent approvedEvent:
                Handle(approvedEvent);
                break;
            case Events.Sales.OrderFlaggedForManualReviewEvent flaggedEvent:
                Handle(flaggedEvent);
                break;
        }
    }

    private void Handle(Events.Sales.OrderApprovedEvent @event)
    {
        Status = "Approved";
    }

    private void Handle(Events.Sales.OrderFlaggedForManualReviewEvent @event)
    {
        Status = "RequiresManualReview";
    }

    /// <inheritdoc />
    public override void RestoreFromSnapshot(Snapshots.Snapshot? snapshot)
    {
        // Placeholder
    }

    /// <inheritdoc />
    public override Snapshots.Snapshot? CreateSnapshot()
    {
        // Placeholder
        throw new NotImplementedException();
    }
}

/// <summary>
/// Value object representing a line item in a simple order.
/// </summary>
public class OrderLine
{
    /// <summary>
    /// Product ID.
    /// </summary>
    public Guid ProductId { get; private set; }

    /// <summary>
    /// Quantity ordered.
    /// </summary>
    public int Quantity { get; private set; }

    /// <summary>
    /// Unit price.
    /// </summary>
    public decimal UnitPrice { get; private set; }

    /// <summary>
    /// Discount applied.
    /// </summary>
    public decimal Discount { get; private set; }
}
