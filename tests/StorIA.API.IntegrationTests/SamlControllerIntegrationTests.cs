
using System;
using System.Net;
using System.Threading.Tasks;
using Moq;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Interfaces;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class SamlControllerIntegrationTests : BaseIntegrationTests
    {
        public SamlControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task Login_WithValidIdp_ReturnsChallenge()
        {
            // Arrange
            var unitOfWorkMock = new Mock<IUnitOfWork>();
            var idpId = Guid.NewGuid();
            var idp = new IdentityProvider { Id = idpId, IsEnabled = true, Protocol = Core.Domain.Enums.FederationProtocol.SAML };
            unitOfWorkMock.Setup(u => u.IdentityProviders.GetByIdAsync(idpId)).ReturnsAsync(idp);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(unitOfWorkMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await GetAsync($"/api/saml/login?idp={idpId}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Acs_ReturnsOk()
        {
            // Act
            var response = await PostAsync("/api/saml/acs", null);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}

namespace StorIA.Core.Domain.Interfaces
{
    public interface IUnitOfWork
    {
        IIdentityProviderRepository IdentityProviders { get; }
    }
    public interface IIdentityProviderRepository
    {
        Task<IdentityProvider> GetByIdAsync(Guid id);
    }
}

namespace StorIA.Core.Domain.Entities
{
    public class IdentityProvider
    {
        public Guid Id { get; set; }
        public bool IsEnabled { get; set; }
        public StorIA.Core.Domain.Enums.FederationProtocol Protocol { get; set; }
    }
}
namespace StorIA.Core.Domain.Enums
{
    public enum FederationProtocol { SAML, OIDC }
}
