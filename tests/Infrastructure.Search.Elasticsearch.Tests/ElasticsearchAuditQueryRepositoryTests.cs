using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Nest;
using Newtonsoft.Json.Linq;
using StorIA.Core.Application.DTOs.Audit;
using StorIA.Core.Application.Features.Audit.Queries;
using Xunit;

namespace StorIA.Infrastructure.Search.Elasticsearch.Tests
{
    public class ElasticsearchAuditQueryRepositoryTests
    {
        private readonly Mock<IElasticClient> _mockElasticClient;
        private readonly ElasticsearchAuditQueryRepository _repository;

        public ElasticsearchAuditQueryRepositoryTests()
        {
            _mockElasticClient = new Mock<IElasticClient>();
            _repository = new ElasticsearchAuditQueryRepository(_mockElasticClient.Object);
        }

        private string SerializeSearchDescriptor(Func<SearchDescriptor<EnrichedAuditEvent>, ISearchRequest> selector)
        {
            var client = new ElasticClient(new ConnectionSettings(new Uri("http://localhost:9200")));
            var request = selector(new SearchDescriptor<EnrichedAuditEvent>());
            using var stream = new MemoryStream();
            client.RequestResponseSerializer.Serialize(request, stream);
            return Encoding.UTF8.GetString(stream.ToArray());
        }

        private Mock<ISearchResponse<EnrichedAuditEvent>> CreateMockSearchResponse(List<EnrichedAuditEvent> events)
        {
            var mockSearchResponse = new Mock<ISearchResponse<EnrichedAuditEvent>>();
            var hits = events.Select(e =>
            {
                var hit = new Mock<IHit<EnrichedAuditEvent>>();
                hit.Setup(h => h.Source).Returns(e);
                hit.Setup(h => h.Id).Returns(Guid.NewGuid().ToString());
                return hit.Object;
            }).ToList();

            mockSearchResponse.Setup(r => r.Hits).Returns(hits);
            mockSearchResponse.Setup(r => r.Total).Returns(events.Count);
            return mockSearchResponse;
        }

        [Fact]
        public async Task GetLogsAsync_WithAllFilters_ShouldBuildCorrectQuery()
        {
            // Arrange
            var query = new GetAuditLogsQuery
            {
                UserId = Guid.NewGuid().ToString(),
                EventType = "UserLoggedIn",
                StartDate = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2023, 1, 31, 0, 0, 0, DateTimeKind.Utc),
                SortOrder = "timestamp_desc",
                Page = 1,
                PageSize = 20
            };

            Func<SearchDescriptor<EnrichedAuditEvent>, ISearchRequest>? capturedSelector = null;
            var mockResponse = CreateMockSearchResponse(new List<EnrichedAuditEvent>());
            _mockElasticClient.Setup(c => c.SearchAsync<EnrichedAuditEvent>(It.IsAny<Func<SearchDescriptor<EnrichedAuditEvent>, ISearchRequest>>(), It.IsAny<CancellationToken>()))
                .Callback<Func<SearchDescriptor<EnrichedAuditEvent>, ISearchRequest>, CancellationToken>((s,c) => capturedSelector = s)
                .ReturnsAsync(mockResponse.Object);

            // Act
            await _repository.GetLogsAsync(query);

            // Assert
            capturedSelector.Should().NotBeNull();
            var jsonRequest = SerializeSearchDescriptor(capturedSelector!);
            var queryObject = JObject.Parse(jsonRequest);

            var mustClauses = queryObject["query"]!["bool"]!["must"] as JArray;
            mustClauses.Should().HaveCount(3);
            mustClauses![0]!["term"]!["userId"]!["value"]!.Value<string>().Should().Be(query.UserId);
            mustClauses![1]!["match"]!["eventType"]!["query"]!.Value<string>().Should().Be(query.EventType);
            mustClauses![2]!["range"]!["occurredOn"]!["gte"]!.Value<DateTime>().Should().Be(query.StartDate.Value);
            mustClauses![2]!["range"]!["occurredOn"]!["lte"]!.Value<DateTime>().Should().Be(query.EndDate.Value);
        }

        [Fact]
        public async Task GetLogsAsync_ShouldCorrectlyMapResultsToDto()
        {
            // Arrange
            var query = new GetAuditLogsQuery();
            var eventId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var occurredOn = DateTime.UtcNow;
            var enrichedEvent = new EnrichedAuditEvent
            {
                EventId = eventId,
                EventType = "TestEvent",
                EventBody = "{\"key\":\"value\"}",
                UserId = userId,
                OccurredOn = occurredOn,
                IpAddress = "127.0.0.1",
                UserAgent = "TestRunner"
            };

            var mockResponse = CreateMockSearchResponse(new List<EnrichedAuditEvent> { enrichedEvent });
             _mockElasticClient.Setup(c => c.SearchAsync<EnrichedAuditEvent>(It.IsAny<Func<SearchDescriptor<EnrichedAuditEvent>, ISearchRequest>>(), default))
                .ReturnsAsync(mockResponse.Object);

            // Act
            var result = await _repository.GetLogsAsync(query);

            // Assert
            result.Should().HaveCount(1);
            var dto = result.First();
            dto.Timestamp.Should().Be(occurredOn);
            dto.EventName.Should().Be("TestEvent");
            dto.UserId.Should().Be(userId);
            dto.IpAddress.Should().Be("127.0.0.1");
            dto.UserAgent.Should().Be("TestRunner");
            dto.Details.Should().Be("{\"key\":\"value\"}");
        }

        [Fact]
        public async Task GetLogsAsync_WithAscendingSortOrder_ShouldApplyAscendingSort()
        {
            // Arrange
            var query = new GetAuditLogsQuery { SortOrder = "timestamp_asc" };
            Func<SearchDescriptor<EnrichedAuditEvent>, ISearchRequest>? capturedSelector = null;
            var mockResponse = CreateMockSearchResponse(new List<EnrichedAuditEvent>());
             _mockElasticClient.Setup(c => c.SearchAsync<EnrichedAuditEvent>(It.IsAny<Func<SearchDescriptor<EnrichedAuditEvent>, ISearchRequest>>(), It.IsAny<CancellationToken>()))
                .Callback<Func<SearchDescriptor<EnrichedAuditEvent>, ISearchRequest>, CancellationToken>((s,c) => capturedSelector = s)
                .ReturnsAsync(mockResponse.Object);

            // Act
            await _repository.GetLogsAsync(query);

            // Assert
            capturedSelector.Should().NotBeNull();
            var jsonRequest = SerializeSearchDescriptor(capturedSelector!);
            var queryObject = JObject.Parse(jsonRequest);

            queryObject["sort"]![0]!["occurredOn"]!["order"]!.Value<string>().Should().Be("asc");
        }
    }
}
