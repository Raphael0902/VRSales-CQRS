using System;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StorIA.Core.Domain.Events.Sales;
using StorIA.Core.Domain.ReadModels;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;
using Zeebe.Client;
using Zeebe.Client.Api.Responses;

namespace StorIA.Api.Workers.Manufacturing;

/// <summary>
/// Event handler that triggers the Material Requirements Planning (MRP) workflow in response to sales order approvals.
/// </summary>
/// <remarks>
/// <para>
/// This handler listens for the <see cref="SalesOrderApproved"/> domain event.
/// </para>
/// <para>
/// For each line item in the approved order, it checks if there is a valid Bill of Materials (BOM).
/// If so, it starts a new "mrp-production" process instance in the Zeebe engine to manage the manufacturing lifecycle.
/// </para>
/// </remarks>
public class MRPWorkflowStarter : INotificationHandler<SalesOrderApproved>
{
    private readonly IZeebeClient _zeebeClient;
    private readonly AppDbContext _dbContext;
    private readonly ILogger<MRPWorkflowStarter> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="MRPWorkflowStarter"/> class.
    /// </summary>
    /// <param name="zeebeClient">The Zeebe client.</param>
    /// <param name="dbContext">The database context.</param>
    /// <param name="logger">The logger instance.</param>
    public MRPWorkflowStarter(IZeebeClient zeebeClient, AppDbContext dbContext, ILogger<MRPWorkflowStarter> logger)
    {
        _zeebeClient = zeebeClient;
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Handles the <see cref="SalesOrderApproved"/> event.
    /// </summary>
    /// <param name="notification">The event notification containing the order ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task Handle(SalesOrderApproved notification, CancellationToken cancellationToken)
    {
        // DATA ACCESS:
        // Query the Sales Order Read Model to get line items.
        // TODO: Refactor to use a dedicated IReadModelRepository for better decoupling.
        var salesOrder = await _dbContext.Set<SalesOrderReadModel>()
            .Include(so => so.LineItems)
            .AsNoTracking()
            .FirstOrDefaultAsync(so => so.Id == notification.AggregateId, cancellationToken);

        if (salesOrder == null)
        {
            _logger.LogWarning("Sales Order with ID {SalesOrderId} not found when starting MRP workflow.", notification.AggregateId);
            return;
        }

        // ITERATION:
        // Start a workflow for each manufactured item in the order.
        foreach (var lineItem in salesOrder.LineItems)
        {
            // BOM CHECK:
            // Determine if the item has a defined Bill of Materials (BOM), implying it is a manufactured good.
            var defaultBom = await _dbContext.Set<BillOfMaterialsReadModel>()
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.FinishedGoodId == lineItem.ItemId && b.IsActive, cancellationToken);

            if (defaultBom != null)
            {
                // VARIABLES:
                // Prepare process variables for the workflow engine.
                var variables = new
                {
                    salesOrderId = salesOrder.Id,
                    bomId = defaultBom.Id,
                    quantityToProduce = lineItem.Quantity,
                    dueDate = salesOrder.OrderDate.AddDays(14) // Placeholder: Default lead time of 2 weeks.
                };

                var variablesJson = JsonSerializer.Serialize(variables);

                try
                {
                    _logger.LogInformation("Starting 'mrp-production' workflow for Sales Order {SalesOrderId} and BOM {BomId}.", salesOrder.Id, defaultBom.Id);

                    // WORKFLOW INSTANTIATION:
                    // Create a new process instance in Zeebe.
                    await _zeebeClient.NewCreateProcessInstanceCommand()
                        .BpmnProcessId("mrp-production")
                        .LatestVersion()
                        .Variables(variablesJson)
                        .Send(cancellationToken);

                    _logger.LogInformation("Successfully started 'mrp-production' workflow.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to start 'mrp-production' workflow for Sales Order {SalesOrderId}.", salesOrder.Id);
                    // RESILIENCE:
                    // In production, this failure should trigger an alert or be queued for retry via an Outbox pattern.
                }
            }
        }
    }
}
