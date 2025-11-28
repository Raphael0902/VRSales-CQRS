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
    /// Repository for managing dynamic scripts and their execution hooks.
    /// </summary>
    public class ScriptRepository : IScriptRepository
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="ScriptRepository"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public ScriptRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves a specific script by ID and tenant.
        /// </summary>
        public async Task<Script?> GetScriptByIdAsync(Guid id, Guid tenantId)
        {
            return await _context.Scripts.FirstOrDefaultAsync(s => s.Id == id && s.TenantId == tenantId);
        }

        /// <summary>
        /// Retrieves all hooks configured for a specific event name within a tenant.
        /// </summary>
        public async Task<IEnumerable<Hook>> GetHooksByTenantAndHookNameAsync(Guid tenantId, string hookName)
        {
            return await _context.Hooks
                .Where(h => h.TenantId == tenantId && h.HookName == hookName)
                .ToListAsync();
        }

        /// <summary>
        /// Lists all scripts for a tenant.
        /// </summary>
        public async Task<IEnumerable<Script>> GetAllScriptsAsync(Guid tenantId)
        {
            return await _context.Scripts.Where(s => s.TenantId == tenantId).ToListAsync();
        }

        /// <summary>
        /// Creates a new script.
        /// </summary>
        public async Task CreateScriptAsync(Script script)
        {
            await _context.Scripts.AddAsync(script);
        }

        /// <summary>
        /// Updates an existing script.
        /// </summary>
        public Task UpdateScriptAsync(Script script)
        {
            _context.Scripts.Update(script);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Deletes a script.
        /// </summary>
        public async Task DeleteScriptAsync(Guid id, Guid tenantId)
        {
            var script = await GetScriptByIdAsync(id, tenantId);
            if (script != null)
            {
                _context.Scripts.Remove(script);
            }
        }

        /// <summary>
        /// Retrieves a hook by ID.
        /// </summary>
        public async Task<Hook?> GetHookByIdAsync(Guid id, Guid tenantId)
        {
            return await _context.Hooks.FirstOrDefaultAsync(h => h.Id == id && h.TenantId == tenantId);
        }

        /// <summary>
        /// Lists all hooks for a tenant.
        /// </summary>
        public async Task<IEnumerable<Hook>> GetAllHooksAsync(Guid tenantId)
        {
            return await _context.Hooks.Where(h => h.TenantId == tenantId).ToListAsync();
        }

        /// <summary>
        /// Creates a new hook.
        /// </summary>
        public async Task CreateHookAsync(Hook hook)
        {
            await _context.Hooks.AddAsync(hook);
        }

        /// <summary>
        /// Updates an existing hook.
        /// </summary>
        public Task UpdateHookAsync(Hook hook)
        {
            _context.Hooks.Update(hook);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Deletes a hook.
        /// </summary>
        public async Task DeleteHookAsync(Guid id, Guid tenantId)
        {
            var hook = await GetHookByIdAsync(id, tenantId);
            if (hook != null)
            {
                _context.Hooks.Remove(hook);
            }
        }
    }
}
