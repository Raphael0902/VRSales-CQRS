
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Moq;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Financials.Commands;
using StorIA.Core.Application.Financials.Queries;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class InvoicesControllerIntegrationTests : BaseIntegrationTests
    {
        public InvoicesControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task GetInvoices_ReturnsOk()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var pagedResult = new PagedResult<InvoiceDto>(new System.Collections.Generic.List<InvoiceDto>(), 1, 10, 0);
            mediatorMock.Setup(m => m.Send(It.IsAny<GetInvoicesQuery>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(pagedResult);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await GetAsync("/api/v1/invoices");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task RegisterPayment_WithValidCommand_ReturnsNoContent()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            mediatorMock.Setup(m => m.Send(It.IsAny<RegisterPaymentCommand>(), It.IsAny<CancellationToken>()))
                        .Returns(Task.FromResult(Unit.Value));

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var command = new { AmountPaid = 100.0m };

            // Act
            var response = await PostAsync($"/api/v1/invoices/{Guid.NewGuid()}/register-payment", command);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }
    }
}

namespace StorIA.Core.Application.Financials.Commands
{
    public class RegisterPaymentCommand : IRequest {
        public RegisterPaymentCommand(Guid invoiceId, decimal amount, Guid userId){}
    }
}

namespace StorIA.Core.Application.Financials.Queries
{
    public class GetInvoicesQuery : IRequest<PagedResult<InvoiceDto>> {
        public GetInvoicesQuery(int page, int pageSize){}
    }
}

namespace StorIA.Core.Application.DTOs
{
    public class InvoiceDto { }
}
