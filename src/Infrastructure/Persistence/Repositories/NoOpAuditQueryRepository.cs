using System.Collections.Generic;
using System.Threading.Tasks;

using StorIA.Core.Application.DTOs.Audit;
using StorIA.Core.Application.Features.Audit.Queries;
using StorIA.Core.Application.Interfaces;

namespace StorIA.Infrastructure.Persistence.Repositories
{
    public class NoOpAuditQueryRepository : IAuditQueryRepository
    {
        public Task<IEnumerable<AuditLogDto>> GetLogsAsync(GetAuditLogsQuery query)
        {
            return Task.FromResult<IEnumerable<AuditLogDto>>(new List<AuditLogDto>());
        }
    }
}
