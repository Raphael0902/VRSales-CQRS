
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Moq;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Sales.Commands;
using StorIA.Core.Application.Sales.Queries;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class QuotesControllerIntegrationTests : BaseIntegrationTests
    {
        public QuotesControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task CreateQuote_WithValidCommand_ReturnsCreated()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var newId = Guid.NewGuid();
            mediatorMock.Setup(m => m.Send(It.IsAny<CreateQuoteCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(newId);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var command = new CreateQuoteCommand { CustomerId = Guid.NewGuid() };

            // Act
            var response = await PostAsync("/api/v1/sales/quotes", command);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task SendQuote_WithExistingQuote_ReturnsNoContent()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            mediatorMock.Setup(m => m.Send(It.IsAny<SendQuoteCommand>(), It.IsAny<CancellationToken>()))
                        .Returns(Task.FromResult(Unit.Value));

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await PutAsync($"/api/v1/sales/quotes/{Guid.NewGuid()}/send", null);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }
    }
}

namespace StorIA.Core.Application.Sales.Commands
{
    public class CreateQuoteCommand : IRequest<Guid> { public Guid CustomerId { get; set; } }
    public class SendQuoteCommand : IRequest { public SendQuoteCommand(Guid id){} }
    public class AcceptQuoteCommand : IRequest { public AcceptQuoteCommand(Guid id){} }
    public class RejectQuoteCommand : IRequest { public RejectQuoteCommand(Guid id){} }
}

namespace StorIA.Core.Application.Sales.Queries
{
    public class GetQuotesQuery : IRequest<PagedResult<QuoteDto>> { public GetQuotesQuery(int page, int pageSize){} }
}

namespace StorIA.Core.Application.DTOs
{
    public class QuoteDto { }
}
