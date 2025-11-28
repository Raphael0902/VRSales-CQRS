using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using MediatR;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Features.Audit.Queries;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Handlers.Audit
{
    /// <summary>
    /// Handles the query to retrieve raw audit events.
    /// Typically used by administrative interfaces to inspect system activity.
    /// </summary>
    public class GetAuditEventsQueryHandler : IRequestHandler<GetAuditEventsQuery, IEnumerable<AuditLog>>
    {
        private readonly IAuditQueryRepository _auditQueryRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAuditEventsQueryHandler"/>.
        /// </summary>
        public GetAuditEventsQueryHandler(IAuditQueryRepository auditQueryRepository)
        {
            _auditQueryRepository = auditQueryRepository;
        }

        /// <summary>
        /// Retrieves a paged list of audit logs, optionally filtered by event type or user.
        /// </summary>
        /// <param name="request">The filter criteria.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A collection of audit log entries.</returns>
        public async Task<IEnumerable<AuditLog>> Handle(GetAuditEventsQuery request, CancellationToken cancellationToken)
        {
            return await _auditQueryRepository.GetAuditLogsAsync(
                request.Page,
                request.PageSize,
                request.EventType,
                request.UserId);
        }
    }
}
