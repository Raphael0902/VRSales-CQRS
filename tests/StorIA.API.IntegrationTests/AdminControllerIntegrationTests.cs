
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Moq;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Events;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class AdminControllerIntegrationTests : BaseIntegrationTests
    {
        public AdminControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task GetAggregateHistory_WithExistingHistory_ReturnsOk()
        {
            // Arrange
            var aggregateId = Guid.NewGuid();
            var eventStoreMock = new Mock<IEventStore>();
            var events = new List<IDomainEvent>
            {
                new TenantCreatedEvent(aggregateId, "Test Tenant")
            };
            eventStoreMock.Setup(s => s.GetEventsForAggregateAsync(aggregateId)).ReturnsAsync(events);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    services.AddSingleton(eventStoreMock.Object);
                });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await client.GetAsync($"/api/v1/admin/aggregates/{aggregateId}/history");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseData = await DeserializeResponse<dynamic>(response);
            Assert.Equal(aggregateId.ToString(), responseData.GetProperty("aggregateId").GetString());
            Assert.Equal(1, responseData.GetProperty("eventCount").GetInt32());
        }

        [Fact]
        public async Task GetAggregateHistory_WithNoHistory_ReturnsNotFound()
        {
            // Arrange
            var aggregateId = Guid.NewGuid();
            var eventStoreMock = new Mock<IEventStore>();
            eventStoreMock.Setup(s => s.GetEventsForAggregateAsync(aggregateId)).ReturnsAsync(new List<IDomainEvent>());

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    services.AddSingleton(eventStoreMock.Object);
                });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await client.GetAsync($"/api/v1/admin/aggregates/{aggregateId}/history");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task RebuildProjections_ReturnsAccepted()
        {
            // Arrange
            var messageBrokerMock = new Mock<IMessageBroker>();

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    services.AddSingleton(messageBrokerMock.Object);
                });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");


            // Act
            var response = await client.PostAsync("/api/v1/admin/projections/rebuild", null);

            // Assert
            Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
            messageBrokerMock.Verify(m => m.PublishAsync(It.IsAny<object>(), "system.commands", "projections.rebuild"), Times.Once);
        }

        [Fact]
        public async Task AdminEndpoints_WithoutAdminRole_ReturnsForbidden()
        {
            // Arrange
            var client = _factory.CreateClient(); // No auth header

            // Act
            var historyResponse = await client.GetAsync($"/api/v1/admin/aggregates/{Guid.NewGuid()}/history");
            var rebuildResponse = await client.PostAsync("/api/v1/admin/projections/rebuild", null);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, historyResponse.StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, rebuildResponse.StatusCode);
        }
    }
}
