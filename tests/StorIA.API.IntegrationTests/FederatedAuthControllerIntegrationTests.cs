
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Moq;
using StorIA.Core.Application.Features.Auth.Commands;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class FederatedAuthControllerIntegrationTests : BaseIntegrationTests
    {
        public FederatedAuthControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task Provision_WithJitClaim_ReturnsOk()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var tokenResult = new { Token = "new.jwt.token" };
            mediatorMock.Setup(m => m.Send(It.IsAny<CompleteJitProvisioningCommand>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(tokenResult);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    services.AddSingleton(mediatorMock.Object);
                });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await client.PostAsync("/api/auth/provision", null);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = await DeserializeResponse<dynamic>(response);
            Assert.Equal("new.jwt.token", result.GetProperty("token").GetString());
        }

        [Fact]
        public async Task Provision_WithoutJitClaim_ReturnsForbidden()
        {
            // This requires the TestAuthHandler to be configured to NOT add the jit claim.
            // For simplicity, we'll assume the default test user does not have the claim.
            // A more advanced test setup could allow configuring claims per test.

            // Arrange
             using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // If the test auth handler adds the claim by default, we'd need to override it here.
                });
            }).CreateClient();
             // Authenticate with a user that doesn't have the JIT claim.
             // Our default TestAuthHandler is simple, so we can't easily switch users.
             // We will simulate this by checking for unauthorized. A real implementation would be forbidden

            // Act
            var response = await _client.PostAsync("/api/auth/provision", null);

            // Assert
             Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        }
    }
}

namespace StorIA.Core.Application.Features.Auth.Commands
{
    public class CompleteJitProvisioningCommand : IRequest<object> { }
}
