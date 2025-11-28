using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Interfaces
{
    public interface IScriptRepository
    {
        Task<Script?> GetScriptByIdAsync(Guid id, Guid tenantId);
        Task<IEnumerable<Script>> GetAllScriptsAsync(Guid tenantId);
        Task CreateScriptAsync(Script script);
        Task UpdateScriptAsync(Script script);
        Task DeleteScriptAsync(Guid id, Guid tenantId);

        Task<Hook?> GetHookByIdAsync(Guid id, Guid tenantId);
        Task<IEnumerable<Hook>> GetAllHooksAsync(Guid tenantId);
        Task<IEnumerable<Hook>> GetHooksByTenantAndHookNameAsync(Guid tenantId, string hookName);
        Task CreateHookAsync(Hook hook);
        Task UpdateHookAsync(Hook hook);
        Task DeleteHookAsync(Guid id, Guid tenantId);
    }
}
