using System;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.Features.IdentityProviders.Commands;
using StorIA.Core.Domain.Entities.Aggregates;
using StorIA.Core.Domain.Enums;
using StorIA.Core.Domain.Interfaces.Repositories;
using StorIA.Infrastructure.Handlers.IdentityProviders;
using Xunit;
using IUnitOfWork = StorIA.Core.Domain.Interfaces.IUnitOfWork;

namespace StorIA.Application.Tests.Features.IdentityProviders.Commands
{
    public class UpdateIdentityProviderCommandHandlerTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IIdentityProviderRepository> _idpRepositoryMock;
        private readonly UpdateIdentityProviderCommandHandler _handler;

        public UpdateIdentityProviderCommandHandlerTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _idpRepositoryMock = new Mock<IIdentityProviderRepository>();
            _unitOfWorkMock.Setup(u => u.IdentityProviders).Returns(_idpRepositoryMock.Object);
            _handler = new UpdateIdentityProviderCommandHandler(_unitOfWorkMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldUpdateOidcProvider_WhenFound()
        {
            var providerId = Guid.NewGuid();
            var command = new UpdateIdentityProviderCommand { Id = providerId, DisplayName = "Updated" };
            var existingProvider = IdentityProvider.CreateOidcProvider(Guid.NewGuid(), "OIDC", "Old", "auth", "client", "secret", "scopes", true);

            _idpRepositoryMock.Setup(r => r.GetByIdAsync(providerId)).ReturnsAsync(existingProvider);

            await _handler.Handle(command, CancellationToken.None);

            _idpRepositoryMock.Verify(r => r.Update(It.Is<IdentityProvider>(p => p.DisplayName == "Updated")), Times.Once);
            _unitOfWorkMock.Verify(u => u.CommitAsync(), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldUpdateSamlProvider_WhenFound()
        {
            var providerId = Guid.NewGuid();
            var command = new UpdateIdentityProviderCommand { Id = providerId, DisplayName = "Updated" };
            var existingProvider = IdentityProvider.CreateSamlProvider(Guid.NewGuid(), "SAML", "Old", "meta", "entity", "client", "secret", true);

            _idpRepositoryMock.Setup(r => r.GetByIdAsync(providerId)).ReturnsAsync(existingProvider);

            await _handler.Handle(command, CancellationToken.None);

            _idpRepositoryMock.Verify(r => r.Update(It.Is<IdentityProvider>(p => p.DisplayName == "Updated")), Times.Once);
            _unitOfWorkMock.Verify(u => u.CommitAsync(), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldThrowNotFoundException_WhenNotFound()
        {
            var providerId = Guid.NewGuid();
            var command = new UpdateIdentityProviderCommand { Id = providerId };
            _idpRepositoryMock.Setup(r => r.GetByIdAsync(providerId)).ReturnsAsync((IdentityProvider)null);

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            await act.Should().ThrowAsync<NotFoundException>();
        }
    }
}
