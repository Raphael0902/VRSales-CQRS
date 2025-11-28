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
using System.Linq;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Core.Infrastructure.Persistence.EntityFrameworkCore
{
    /// <summary>
    /// Repository for managing webhook subscriptions.
    /// </summary>
    public class WebhookSubscriptionRepository : IWebhookSubscriptionRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="WebhookSubscriptionRepository"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public WebhookSubscriptionRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public async Task<WebhookSubscription?> GetByIdAsync(Guid id, Guid tenantId)
        {
            return await _context.WebhookSubscriptions
                .FirstOrDefaultAsync(s => s.Id == id && s.TenantId == tenantId);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<WebhookSubscription>> GetByEventTypeAsync(string eventType, Guid tenantId)
        {
            return await _context.WebhookSubscriptions
                .Where(s => s.EventType == eventType && s.TenantId == tenantId && s.IsActive)
                .ToListAsync();
        }

        /// <inheritdoc />
        public async Task<IEnumerable<WebhookSubscription>> ListByTenantAsync(Guid tenantId)
        {
            return await _context.WebhookSubscriptions
                .Where(s => s.TenantId == tenantId)
                .ToListAsync();
        }

        /// <inheritdoc />
        /// <remarks>
        /// Persists changes immediately to ensure subscription is active.
        /// </remarks>
        public async Task CreateAsync(WebhookSubscription subscription)
        {
            _context.WebhookSubscriptions.Add(subscription);
            await _context.SaveChangesAsync();
        }

        /// <inheritdoc />
        public async Task DeleteAsync(Guid id, Guid tenantId)
        {
            var subscription = await GetByIdAsync(id, tenantId);
            if (subscription != null)
            {
                _context.WebhookSubscriptions.Remove(subscription);
                await _context.SaveChangesAsync();
            }
        }
    }
}
