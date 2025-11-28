using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Interfaces
{
    public interface IWebhookDeliveryLogRepository
    {
        Task AddAsync(WebhookDeliveryLog log);
        Task<WebhookDeliveryLog?> GetByIdAsync(Guid id);
        Task<IEnumerable<WebhookDeliveryLog>> GetBySubscriptionIdAsync(Guid subscriptionId);
    }
}
