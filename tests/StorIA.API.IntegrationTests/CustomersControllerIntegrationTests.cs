
using System;
using System.Collections.Generic;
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
    public class CustomersControllerIntegrationTests : BaseIntegrationTests
    {
        public CustomersControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task CreateCustomer_WithValidCommand_ReturnsCreated()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var newId = Guid.NewGuid();
            mediatorMock.Setup(m => m.Send(It.IsAny<CreateCustomerCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(newId);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var command = new CreateCustomerCommand { Name = "Test Customer" };

            // Act
            var response = await PostAsync("/api/v1/Customers", command);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var returnedId = await DeserializeResponse<Guid>(response);
            Assert.Equal(newId, returnedId);
        }

        [Fact]
        public async Task GetCustomers_WithValidQuery_ReturnsOk()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var pagedResult = new PagedResult<CustomerDto>(new List<CustomerDto> { new CustomerDto() }, 1, 1, 1);
            mediatorMock.Setup(m => m.Send(It.IsAny<GetCustomersQuery>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(pagedResult);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await GetAsync("/api/v1/Customers?pageNumber=1&pageSize=10");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = await DeserializeResponse<PagedResult<CustomerDto>>(response);
            Assert.Single(result.Items);
        }

        [Fact]
        public async Task SearchCustomers_WithValidTerm_ReturnsOk()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var searchResults = new List<CustomerDto> { new CustomerDto { Name = "Found Customer" } };
            mediatorMock.Setup(m => m.Send(It.IsAny<StorIA.Core.Application.Queries.SearchCustomersQuery>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(searchResults);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await GetAsync("/api/v1/Customers/search?term=customer");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = await DeserializeResponse<List<CustomerDto>>(response);
            Assert.Single(result);
        }

        [Fact]
        public async Task SearchCustomers_WithEmptyTerm_ReturnsBadRequest()
        {
            // Act
            var response = await GetAsync("/api/v1/Customers/search?term=");

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task CustomerEndpoints_WithoutAuthorization_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var postResponse = await client.PostAsync("/api/v1/Customers", null);
            var getResponse = await client.GetAsync("/api/v1/Customers");
            var searchResponse = await client.GetAsync("/api/v1/Customers/search?term=test");

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, postResponse.StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, getResponse.StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, searchResponse.StatusCode);
        }
    }
}

namespace StorIA.Core.Application.Sales.Commands
{
    public class CreateCustomerCommand : IRequest<Guid>
    {
        public string Name { get; set; }
    }
}

namespace StorIA.Core.Application.Sales.Queries
{
    public class GetCustomersQuery : IRequest<PagedResult<CustomerDto>>
    {
        public GetCustomersQuery(int pageNumber, int pageSize) { }
    }
}

namespace StorIA.Core.Application.Queries
{
    public class SearchCustomersQuery : IRequest<IEnumerable<CustomerDto>>
    {
        public SearchCustomersQuery(string term) { }
    }
}

namespace StorIA.Core.Application.DTOs
{
    public class CustomerDto
    {
        public string Name { get; set; }
    }

    public class PagedResult<T>
    {
        public List<T> Items { get; }
        public int Page { get; }
        public int PageSize { get; }
        public int TotalCount { get; }

        public PagedResult(List<T> items, int page, int pageSize, int totalCount)
        {
            Items = items;
            Page = page;
            PageSize = pageSize;
            TotalCount = totalCount;
        }
    }
}
