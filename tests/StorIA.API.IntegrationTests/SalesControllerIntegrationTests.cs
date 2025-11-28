
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Moq;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Sales.Commands;
using StorIA.Core.Application.Sales.Queries;
using StorIA.Core.Domain.Entities;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class SalesControllerIntegrationTests : BaseIntegrationTests
    {
        public SalesControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task CreateFromQuote_WithValidCommand_ReturnsCreated()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var newId = Guid.NewGuid();
            mediatorMock.Setup(m => m.Send(It.IsAny<CreateSalesOrderFromQuoteCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(newId);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var command = new { TenantId = Guid.NewGuid(), ShippingAddress = new Address(), BillingAddress = new Address() };

            // Act
            var response = await PostAsync($"/api/v1/sales/orders/from-quote/{Guid.NewGuid()}", command);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task BillSalesOrder_WithExistingOrder_ReturnsNoContent()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            mediatorMock.Setup(m => m.Send(It.IsAny<BillSalesOrderCommand>(), It.IsAny<CancellationToken>()))
                        .Returns(Task.FromResult(Unit.Value));

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await PostAsync($"/api/v1/sales/orders/{Guid.NewGuid()}/bill", null);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }
    }
}

namespace StorIA.Core.Application.Sales.Commands
{
    public class CreateSalesOrderFromQuoteCommand : IRequest<Guid> {
        public CreateSalesOrderFromQuoteCommand(Guid tenantId, Guid quoteId, Address shipping, Address billing){}
    }
    public class BillSalesOrderCommand : IRequest {
        public BillSalesOrderCommand(Guid orderId, Guid userId){}
    }
}

namespace StorIA.Core.Application.Sales.Queries
{
    public class GetSalesOrdersQuery : IRequest<PagedResult<SalesOrderDto>> {
        public GetSalesOrdersQuery(int page, int pageSize){}
    }
}

namespace StorIA.Core.Application.DTOs
{
    public class SalesOrderDto { }
}
namespace StorIA.Core.Domain.Entities
{
    public class Address { }
}
