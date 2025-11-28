using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using StorIA.Core.Application.Features.IdentityProviders.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities.Aggregates;
using StorIA.Core.Domain.Enums;
using StorIA.Core.Domain.Interfaces.Repositories; // Corrigido
using StorIA.Infrastructure.Handlers.IdentityProviders;
using Xunit;
using IUnitOfWork = StorIA.Core.Domain.Interfaces.IUnitOfWork;

namespace StorIA.Application.Tests.Features.IdentityProviders.Commands
{
    public class CreateIdentityProviderCommandHandlerTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IUserResolverService> _userResolverMock;
        private readonly Mock<IIdentityProviderRepository> _idpRepositoryMock;
        private readonly CreateIdentityProviderCommandHandler _handler;

        public CreateIdentityProviderCommandHandlerTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _userResolverMock = new Mock<IUserResolverService>();
            _idpRepositoryMock = new Mock<IIdentityProviderRepository>();

            _unitOfWorkMock.Setup(u => u.IdentityProviders).Returns(_idpRepositoryMock.Object);

            _handler = new CreateIdentityProviderCommandHandler(_unitOfWorkMock.Object, _userResolverMock.Object);
        }

        // Testes
        [Fact]
        public async Task Handle_ShouldCreateOidcProvider_WhenProtocolIsOidc()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var command = new CreateIdentityProviderCommand
            {
                Name = "OIDC Provider",
                Protocol = FederationProtocol.OIDC,
                Authority = "https://auth.example.com",
                ClientId = "oidc-client",
                ClientSecret = "secret",
                Scopes = "openid profile email",
                IsEnabled = true
            };

            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);

            IdentityProvider createdProvider = null;
            _idpRepositoryMock.Setup(r => r.AddAsync(It.IsAny<IdentityProvider>()))
                .Callback<IdentityProvider>(p => createdProvider = p);

            // Act
            var resultId = await _handler.Handle(command, CancellationToken.None);

            // Assert
            createdProvider.Should().NotBeNull();
            createdProvider.TenantId.Should().Be(tenantId);
            createdProvider.Protocol.Should().Be(FederationProtocol.OIDC);
            createdProvider.Authority.Should().Be(command.Authority);
            createdProvider.Scopes.Should().Be(command.Scopes);
            createdProvider.IsEnabled.Should().BeTrue();

            _unitOfWorkMock.Verify(u => u.CommitAsync(), Times.Once);
            resultId.Should().Be(createdProvider.Id);
        }

        [Fact]
        public async Task Handle_ShouldCreateSamlProvider_WhenProtocolIsSaml()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var command = new CreateIdentityProviderCommand
            {
                Name = "SAML Provider",
                Protocol = FederationProtocol.SAML,
                MetadataUrl = "https://idp.example.com/metadata",
                EntityId = "saml-entity",
                ClientId = "saml-client", // ClientId is used for both
                IsEnabled = false
            };

            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);

            IdentityProvider createdProvider = null;
            _idpRepositoryMock.Setup(r => r.AddAsync(It.IsAny<IdentityProvider>()))
                .Callback<IdentityProvider>(p => createdProvider = p);

            // Act
            var resultId = await _handler.Handle(command, CancellationToken.None);

            // Assert
            createdProvider.Should().NotBeNull();
            createdProvider.Protocol.Should().Be(FederationProtocol.SAML);
            createdProvider.SamlMetadataUrl.Should().Be(command.MetadataUrl);
            createdProvider.SamlEntityId.Should().Be(command.EntityId);
            createdProvider.IsEnabled.Should().BeFalse();

            _unitOfWorkMock.Verify(u => u.CommitAsync(), Times.Once);
            resultId.Should().Be(createdProvider.Id);
        }
    }
}
