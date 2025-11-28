
using System;
using System.Collections.Generic;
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
    public class FinancialsControllerIntegrationTests : BaseIntegrationTests
    {
        public FinancialsControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task CreateAccount_WithValidCommand_ReturnsCreated()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var newId = Guid.NewGuid();
            mediatorMock.Setup(m => m.Send(It.IsAny<CreateAccountCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(newId);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var command = new CreateAccountCommand { Name = "Cash" };

            // Act
            var response = await PostAsync("/api/v1/Financials/accounts", command);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task CreateJournalEntry_WithValidCommand_ReturnsAccepted()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
             mediatorMock.Setup(m => m.Send(It.IsAny<CreateJournalEntryCommand>(), It.IsAny<CancellationToken>()))
                        .Returns(Task.FromResult(Unit.Value));

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var command = new CreateJournalEntryCommand { Description = "Test Entry" };

            // Act
            var response = await PostAsync("/api/v1/Financials/journal-entries", command);

            // Assert
            Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        }

        [Fact]
        public async Task GetAccounts_ReturnsOk()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var pagedResult = new PagedResult<AccountDto>(new List<AccountDto>(), 1, 10, 0);
            mediatorMock.Setup(m => m.Send(It.IsAny<GetAccountsQuery>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(pagedResult);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await GetAsync("/api/v1/Financials/accounts");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetGeneralLedger_ReturnsOk()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var pagedResult = new PagedResult<GeneralLedgerEntryDto>(new List<GeneralLedgerEntryDto>(), 1, 10, 0);
             mediatorMock.Setup(m => m.Send(It.IsAny<GetGeneralLedgerQuery>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(pagedResult);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await GetAsync("/api/v1/Financials/general-ledger");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}

namespace StorIA.Core.Application.Financials.Commands
{
    public class CreateAccountCommand : IRequest<Guid> { public string Name { get; set; } }
    public class CreateJournalEntryCommand : IRequest { public string Description { get; set; } }
}

namespace StorIA.Core.Application.Financials.Queries
{
    public class GetAccountsQuery : IRequest<PagedResult<AccountDto>> {
        public GetAccountsQuery(int page, int pageSize){}
    }
    public class GetGeneralLedgerQuery : IRequest<PagedResult<GeneralLedgerEntryDto>> {
        public GetGeneralLedgerQuery(int page, int pageSize, DateTime? start, DateTime? end, Guid? accountId){}
    }
}

namespace StorIA.Core.Application.DTOs
{
    public class AccountDto { }
    public class GeneralLedgerEntryDto { }
}
