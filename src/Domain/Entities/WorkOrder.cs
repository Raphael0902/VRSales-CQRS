/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;
using System.Collections.Generic;
using System.Linq;
using StorIA.Core.Domain.Enums;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Events.Manufacturing;
using StorIA.Core.Domain.Snapshots;

namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Represents a request to manufacture a quantity of a product.
    /// </summary>
    /// <remarks>
    /// Aggregate Root for production control.
    /// </remarks>
    public class WorkOrder : AggregateRoot
    {
        /// <summary>
        /// Identifier of the tenant.
        /// </summary>
        public Guid TenantId { get; private set; }

        /// <summary>
        /// Human-readable identifier for the work order.
        /// </summary>
        public string WorkOrderNumber { get; private set; }

        /// <summary>
        /// Foreign key referencing the BOM to use.
        /// </summary>
        public Guid BOMId { get; private set; }

        /// <summary>
        /// Foreign key referencing the item to produce.
        /// </summary>
        public Guid FinishedGoodId { get; private set; }

        /// <summary>
        /// Target quantity to manufacture.
        /// </summary>
        public decimal QuantityToProduce { get; private set; }

        /// <summary>
        /// Actual quantity produced so far.
        /// </summary>
        public decimal QuantityProduced { get; private set; }

        /// <summary>
        /// Target completion date.
        /// </summary>
        public DateTime DueDate { get; private set; }

        /// <summary>
        /// Current lifecycle status.
        /// </summary>
        public WorkOrderStatus Status { get; private set; }

        /// <summary>
        /// Optional foreign key referencing the sales order triggering this job.
        /// </summary>
        public Guid? SalesOrderId { get; private set; }

        /// <summary>
        /// Required for ORM.
        /// </summary>
        public WorkOrder()
        {
            WorkOrderNumber = string.Empty;
        }

        /// <summary>
        /// Creates a new work order.
        /// </summary>
        public static WorkOrder Create(
            Guid tenantId,
            string workOrderNumber,
            Guid bomId,
            Guid finishedGoodId,
            decimal quantityToProduce,
            DateTime dueDate,
            Guid? salesOrderId)
        {
            if (quantityToProduce <= 0)
                throw new InvalidOperationException("Quantity to produce must be positive.");

            var wo = new WorkOrder();
            var id = Guid.NewGuid();

            wo.ApplyChange(new WorkOrderCreated_v1(
                id,
                tenantId,
                workOrderNumber,
                bomId,
                finishedGoodId,
                quantityToProduce,
                dueDate,
                salesOrderId
            ));

            return wo;
        }

        /// <summary>
        /// Reserves inventory for this order.
        /// </summary>
        public void AllocateMaterials()
        {
            if (Status != WorkOrderStatus.Planned)
                throw new InvalidOperationException("Materials can only be allocated for 'Planned' work orders.");

            ApplyChange(new MaterialsAllocatedToWorkOrder_v1(Id));
        }

        /// <summary>
        /// Begins the production process.
        /// </summary>
        public void StartProduction()
        {
            if (Status != WorkOrderStatus.MaterialsAllocated)
                throw new InvalidOperationException("Production can only start when materials are allocated.");

            ApplyChange(new WorkOrderStatusChanged_v1(Id, WorkOrderStatus.InProgress));
        }

        /// <summary>
        /// Records consumption of raw materials.
        /// </summary>
        public void ConsumeRawMaterials(List<ConsumedMaterial> materials, Guid userId)
        {
            if (Status != WorkOrderStatus.InProgress)
                throw new InvalidOperationException("Materials can only be consumed when production is in progress.");

            var consumedMaterials = materials.Select(m => new Events.Manufacturing.ConsumedMaterial(m.ItemId, m.Quantity, "default_unit")).ToList();
            ApplyChange(new RawMaterialsConsumed_v1(Id, TenantId, consumedMaterials, userId));
        }

        /// <summary>
        /// Records production of finished goods.
        /// </summary>
        public void ProduceFinishedGoods(decimal quantity, string unitOfMeasure, Guid userId)
        {
            if (Status != WorkOrderStatus.InProgress)
                throw new InvalidOperationException("Finished goods can only be produced when production is in progress.");
            if (QuantityProduced + quantity > QuantityToProduce)
                throw new InvalidOperationException("Cannot produce more than the ordered quantity.");

            ApplyChange(new FinishedGoodProduced_v1(Id, TenantId, FinishedGoodId, quantity, unitOfMeasure, userId));

            if (QuantityProduced + quantity == QuantityToProduce)
            {
                ApplyChange(new WorkOrderStatusChanged_v1(Id, WorkOrderStatus.Completed));
            }
        }

        /// <summary>
        /// Cancels the work order.
        /// </summary>
        public void Cancel(string reason)
        {
            if (Status == WorkOrderStatus.Completed || Status == WorkOrderStatus.Cancelled)
                throw new InvalidOperationException("Work order cannot be cancelled in its current state.");

            ApplyChange(new WorkOrderStatusChanged_v1(Id, WorkOrderStatus.Cancelled, reason));
        }

        /// <inheritdoc />
        protected override void When(IDomainEvent @event)
        {
            switch (@event)
            {
                case WorkOrderCreated_v1 e:
                    Id = e.AggregateId;
                    TenantId = e.TenantId;
                    WorkOrderNumber = e.WorkOrderNumber;
                    BOMId = e.BOMId;
                    FinishedGoodId = e.FinishedGoodId;
                    QuantityToProduce = e.QuantityToProduce;
                    DueDate = e.DueDate;
                    Status = WorkOrderStatus.Planned;
                    SalesOrderId = e.SalesOrderId;
                    QuantityProduced = 0;
                    break;

                case MaterialsAllocatedToWorkOrder_v1:
                    Status = WorkOrderStatus.MaterialsAllocated;
                    break;

                case WorkOrderStatusChanged_v1 e:
                    Status = e.NewStatus;
                    break;

                case FinishedGoodProduced_v1 e:
                    QuantityProduced += e.QuantityProduced;
                    break;

                case RawMaterialsConsumed_v1:
                    // State change is handled by projections.
                    break;
            }
        }

        /// <inheritdoc />
        public override Snapshot? CreateSnapshot() => null;

        /// <inheritdoc />
        public override void RestoreFromSnapshot(Snapshot? snapshot) { }
    }
}
