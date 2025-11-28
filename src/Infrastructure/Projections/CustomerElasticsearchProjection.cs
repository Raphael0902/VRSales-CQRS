using System;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;

using Nest;

using StorIA.Core.Application.Common.Interfaces.Projections;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Events.Sales;

namespace StorIA.Infrastructure.Projections
{
    public class CustomerElasticsearchProjection : IProjection
    {
        private readonly IElasticClient _elasticClient;
        private readonly ILogger<CustomerElasticsearchProjection> _logger;

        public CustomerElasticsearchProjection(IElasticClient elasticClient, ILogger<CustomerElasticsearchProjection> logger)
        {
            _elasticClient = elasticClient;
            _logger = logger;
        }

        public async Task HandleEvent(IDomainEvent @event)
        {
            if (@event is CustomerCreated customerCreated)
            {
                await Handle(customerCreated);
            }
        }

        private async Task Handle(CustomerCreated @event)
        {
            var customerDocument = new CustomerDocument
            {
                Id = @event.AggregateId,
                Name = @event.Name,
                TaxId = @event.TaxId,
                CreatedAt = @event.OccurredOn
            };

            var response = await _elasticClient.IndexAsync(customerDocument, idx => idx.Index("customers"));

            if (!response.IsValid)
            {
                _logger.LogError(response.OriginalException, "Failed to index customer document {CustomerId}. Debug Information: {DebugInfo}", customerDocument.Id, response.DebugInformation);
                throw new InvalidOperationException("Failed to index document in Elasticsearch", response.OriginalException);
            }

            _logger.LogInformation(
                "[Read Model Projection] Successfully indexed customer document {CustomerId} in Elasticsearch. Result: {Result}",
                customerDocument.Id,
                response.Result
            );
        }

    }
}
