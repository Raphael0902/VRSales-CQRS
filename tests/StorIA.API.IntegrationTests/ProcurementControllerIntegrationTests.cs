
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Moq;
using StorIA.Core.Application.Features.Procurement.Commands;
using StorIA.Core.Application.Features.Procurement.Queries;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class ProcurementControllerIntegrationTests : BaseIntegrationTests
    {
        public ProcurementControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task CreateSupplier_WithValidCommand_ReturnsCreated()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var newId = Guid.NewGuid();
            mediatorMock.Setup(m => m.Send(It.IsAny<CreateSupplierCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(newId);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var command = new CreateSupplierCommand { Name = "Test Supplier" };

            // Act
            var response = await PostAsync("/api/v1/procurement/suppliers", command);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task CreatePurchaseOrder_WithValidCommand_ReturnsCreated()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var newId = Guid.NewGuid();
            mediatorMock.Setup(m => m.Send(It.IsAny<CreatePurchaseOrderCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(newId);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var command = new CreatePurchaseOrderCommand { SupplierId = Guid.NewGuid() };

            // Act
            var response = await PostAsync("/api/v1/procurement/purchase-orders", command);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }
    }
}

namespace StorIA.Core.Application.Features.Procurement.Commands
{
    public class CreateSupplierCommand : IRequest<Guid> { public string Name { get; set; } }
    public class CreatePurchaseOrderCommand : IRequest<Guid> { public Guid SupplierId { get; set; } }
    public class ApprovePurchaseOrderCommand : IRequest { public ApprovePurchaseOrderCommand(Guid id){} }
    public class RegisterGoodsReceiptCommand : IRequest<Guid> { }
    public class RegisterSupplierInvoiceCommand : IRequest<Guid> { }
}

namespace StorIA.Core.Application.Features.Procurement.Queries
{
    public class GetSupplierByIdQuery : IRequest<object> { public GetSupplierByIdQuery(Guid id) { } }
    public class GetPurchaseOrderByIdQuery : IRequest<object> { public GetPurchaseOrderByIdQuery(Guid id) { } }
    public class GetPurchaseOrderHistoryQuery : IRequest<object> { public GetPurchaseOrderHistoryQuery(Guid id) { } }
    public class GetOpenPayablesQuery : IRequest<object> { }
}
