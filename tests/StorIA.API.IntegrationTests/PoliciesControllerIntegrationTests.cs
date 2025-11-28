
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Moq;
using StorIA.Core.Application.Commands.Policy;
using StorIA.Core.Application.Queries.Policy;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class PoliciesControllerIntegrationTests : BaseIntegrationTests
    {
        public PoliciesControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task CreatePolicy_WithValidCommand_ReturnsCreated()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var newId = Guid.NewGuid();
            mediatorMock.Setup(m => m.Send(It.IsAny<CreatePolicyCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(newId);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var command = new CreatePolicyCommand { Name = "Test Policy" };

            // Act
            var response = await PostAsync("/api/v1/policies", command);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task GetPolicyById_WithExistingId_ReturnsOk()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var policyId = Guid.NewGuid();
            mediatorMock.Setup(m => m.Send(It.Is<GetPolicyByIdQuery>(q => q.Id == policyId), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(new PolicyDto());

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await GetAsync($"/api/v1/policies/{policyId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task DeletePolicy_WithExistingId_ReturnsNoContent()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            mediatorMock.Setup(m => m.Send(It.IsAny<DeletePolicyCommand>(), It.IsAny<CancellationToken>()))
                        .Returns(Task.FromResult(Unit.Value));

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(mediatorMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await DeleteAsync($"/api/v1/policies/{Guid.NewGuid()}");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }
    }
}

namespace StorIA.Core.Application.Commands.Policy
{
    public class CreatePolicyCommand : IRequest<Guid> { public string Name { get; set; } }
    public class UpdatePolicyCommand : IRequest<int> { public Guid Id { get; set; } }
    public class PublishPolicyCommand : IRequest { public Guid Id { get; set; } }
    public class DeletePolicyCommand : IRequest { public Guid Id { get; set; } }
}

namespace StorIA.Core.Application.Queries.Policy
{
    public class GetPolicyByIdQuery : IRequest<PolicyDto> { public Guid Id { get; set; } }
    public class ListPoliciesQuery : IRequest<System.Collections.Generic.IEnumerable<PolicyDto>> { }
    public class PolicyDto { }
}
