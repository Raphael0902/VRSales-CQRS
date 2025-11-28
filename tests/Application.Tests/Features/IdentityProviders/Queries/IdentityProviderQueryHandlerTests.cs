using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.Features.IdentityProviders.Queries;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities.Aggregates;
using StorIA.Core.Domain.Interfaces.Repositories;
using StorIA.Infrastructure.Handlers.IdentityProviders;
using Xunit;
using IUnitOfWork = StorIA.Core.Domain.Interfaces.IUnitOfWork;

namespace StorIA.Application.Tests.Features.IdentityProviders.Queries
{
    public class IdentityProviderQueryHandlerTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IIdentityProviderRepository> _idpRepositoryMock;
        private readonly Mock<IUserResolverService> _userResolverMock;
        private readonly GetIdentityProviderByIdQueryHandler _getByIdHandler;
        private readonly ListIdentityProvidersQueryHandler _listHandler;

        public IdentityProviderQueryHandlerTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _idpRepositoryMock = new Mock<IIdentityProviderRepository>();
            _userResolverMock = new Mock<IUserResolverService>();
            _unitOfWorkMock.Setup(u => u.IdentityProviders).Returns(_idpRepositoryMock.Object);

            _getByIdHandler = new GetIdentityProviderByIdQueryHandler(_unitOfWorkMock.Object);
            _listHandler = new ListIdentityProvidersQueryHandler(_unitOfWorkMock.Object, _userResolverMock.Object);
        }

        [Fact]
        public async Task Handle_GetById_ShouldReturnDto_WhenFound()
        {
            var providerId = Guid.NewGuid();
            var provider = IdentityProvider.CreateOidcProvider(Guid.NewGuid(), "Test", "Test", "auth", "client", "secret", "scopes", true);
            _idpRepositoryMock.Setup(r => r.GetByIdAsync(providerId)).ReturnsAsync(provider);
            var result = await _getByIdHandler.Handle(new GetIdentityProviderByIdQuery { Id = providerId }, CancellationToken.None);
            result.Should().NotBeNull();
            result.Name.Should().Be("Test");
        }

        [Fact]
        public async Task Handle_GetById_ShouldThrowNotFound_WhenNotFound()
        {
            var providerId = Guid.NewGuid();
            _idpRepositoryMock.Setup(r => r.GetByIdAsync(providerId)).ReturnsAsync((IdentityProvider)null);
            Func<Task> act = async () => await _getByIdHandler.Handle(new GetIdentityProviderByIdQuery { Id = providerId }, CancellationToken.None);
            await act.Should().ThrowAsync<NotFoundException>();
        }

        [Fact]
        public async Task Handle_List_ShouldReturnDtos_WhenFound()
        {
            var tenantId = Guid.NewGuid();
            var providers = new List<IdentityProvider> { IdentityProvider.CreateOidcProvider(tenantId, "Test", "Test", "auth", "client", "secret", "scopes", true) };
            _userResolverMock.Setup(u => u.GetTenantId()).Returns(tenantId);
            _idpRepositoryMock.Setup(r => r.GetByTenantIdAsync(tenantId)).ReturnsAsync(providers);
            var result = await _listHandler.Handle(new ListIdentityProvidersQuery(), CancellationToken.None);
            result.Should().HaveCount(1);
        }
    }
}
