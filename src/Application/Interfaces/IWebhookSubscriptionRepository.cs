using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Interfaces
{
    public interface IWebhookSubscriptionRepository
    {
        Task<WebhookSubscription?> GetByIdAsync(Guid id, Guid tenantId);
        Task<IEnumerable<WebhookSubscription>> GetByEventTypeAsync(string eventType, Guid tenantId);
        Task<IEnumerable<WebhookSubscription>> ListByTenantAsync(Guid tenantId);
        Task CreateAsync(WebhookSubscription subscription);
        Task DeleteAsync(Guid id, Guid tenantId);
    }
}
