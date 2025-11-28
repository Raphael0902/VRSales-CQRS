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
    /// Repository for logging webhook delivery attempts.
    /// </summary>
    public class WebhookDeliveryLogRepository : IWebhookDeliveryLogRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="WebhookDeliveryLogRepository"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public WebhookDeliveryLogRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        /// <remarks>
        /// Immediately persists changes to the database to ensure the log is recorded even if subsequent operations fail.
        /// </remarks>
        public async Task AddAsync(WebhookDeliveryLog log)
        {
            await _context.WebhookDeliveryLogs.AddAsync(log);
            await _context.SaveChangesAsync();
        }

        /// <inheritdoc />
        public async Task<IEnumerable<WebhookDeliveryLog>> GetBySubscriptionIdAsync(Guid subscriptionId)
        {
            return await _context.WebhookDeliveryLogs
                .Where(log => log.WebhookSubscriptionId == subscriptionId)
                .OrderByDescending(log => log.Timestamp)
                .ToListAsync();
        }

        /// <inheritdoc />
        public async Task<WebhookDeliveryLog?> GetByIdAsync(Guid id)
        {
            return await _context.WebhookDeliveryLogs.FindAsync(id);
        }
    }
}
