using System;
using System.Collections.Generic;

using MassTransit;

using StorIA.Core.Domain.Events.Sales;

namespace StorIA.Core.Application.Sagas
{
    public class OrderBillingSagaState : SagaStateMachineInstance, ISagaVersion
    {
        public Guid CorrelationId { get; set; }
        public string CurrentState { get; set; } = string.Empty;
        public int Version { get; set; }

        // Order Details
        public Guid OrderId { get; set; }
        public Guid TenantId { get; set; }
        public Guid CustomerId { get; set; }
        public Guid UserId { get; set; }
        public decimal TotalAmount { get; set; }
        public List<SalesOrderBilledEvent.BilledLineItem> LineItems { get; set; } = new();

        // Compensation Details
        public string FailureReason { get; set; } = string.Empty;

        // Idempotency
        public Guid RequestId { get; set; }

        // Timeout Scheduling
        public Guid? DecreaseStockTimeoutTokenId { get; set; }
        public Guid? CreateJournalEntryTimeoutTokenId { get; set; }
    }
}
