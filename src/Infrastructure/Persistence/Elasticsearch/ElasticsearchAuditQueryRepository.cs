using System.Collections.Generic;
using System.Threading.Tasks;

using Nest;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Persistence.Elasticsearch
{
    /// <summary>
    /// Implementation of IAuditQueryRepository using Elasticsearch as the data store.
    /// </summary>
    public class ElasticsearchAuditQueryRepository : IAuditQueryRepository
    {
        private readonly IElasticClient _elasticClient;

        public ElasticsearchAuditQueryRepository(IElasticClient elasticClient)
        {
            _elasticClient = elasticClient;
        }

        /// <summary>
        /// Retrieves audit logs from Elasticsearch with filtering and pagination.
        /// </summary>
        public async Task<IEnumerable<AuditLog>> GetAuditLogsAsync(int page, int pageSize, string? eventType = null, string? userId = null)
        {
            var searchDescriptor = new SearchDescriptor<AuditLog>()
                .From((page - 1) * pageSize)
                .Size(pageSize)
                .Sort(s => s.Descending(f => f.Timestamp));

            var queryContainer = new QueryContainer();

            if (!string.IsNullOrEmpty(eventType))
            {
                queryContainer &= new TermQuery { Field = "eventType", Value = eventType };
            }

            if (!string.IsNullOrEmpty(userId))
            {
                queryContainer &= new TermQuery { Field = "userId", Value = userId };
            }

            if (queryContainer != null)
            {
                searchDescriptor.Query(q => queryContainer);
            }

            var response = await _elasticClient.SearchAsync<AuditLog>(searchDescriptor);

            if (!response.IsValid)
            {
                // In a real application, handle the error appropriately (e.g., logging)
                throw new System.Exception("Failed to retrieve audit logs from Elasticsearch.", response.OriginalException);
            }

            return response.Documents;
        }
    }
}
