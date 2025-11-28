using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.Common.Services;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Features.Auth.Commands;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using StorIA.Infrastructure.Handlers.Auth;
using Xunit;

namespace StorIA.Application.Tests.Features.Auth.Commands
{
    public class CompleteJitProvisioningCommandHandlerTests
    {
        private readonly Mock<IUserProvisioningService> _provisioningServiceMock;
        private readonly Mock<IAuthService> _authServiceMock;
        private readonly Mock<IStoriaPrincipalResolver> _principalResolverMock;
        private readonly CompleteJitProvisioningCommandHandler _handler;

        public CompleteJitProvisioningCommandHandlerTests()
        {
            _provisioningServiceMock = new Mock<IUserProvisioningService>();
            _authServiceMock = new Mock<IAuthService>();
            _principalResolverMock = new Mock<IStoriaPrincipalResolver>();
            _handler = new CompleteJitProvisioningCommandHandler(
                _provisioningServiceMock.Object,
                _authServiceMock.Object,
                _principalResolverMock.Object);
        }

        // Testes
        [Fact]
        public async Task Handle_ShouldProvisionUserAndReturnAuthResult_WhenPrincipalIsValid()
        {
            // Arrange
            var providerId = Guid.NewGuid();
            var claims = new List<Claim>
            {
                new Claim("sub", "user123"),
                new Claim("name", "Test User"),
                new Claim("storia:idp_id", providerId.ToString())
            };
            var identity = new ClaimsIdentity(claims, "test");
            var principal = new ClaimsPrincipal(identity);

            var provisionedUser = new User("Test User", "test@example.com", Guid.NewGuid());
            var expectedAuthResult = new AuthResultDto { Token = "final_jwt_token" };

            _principalResolverMock.Setup(p => p.GetClaimsPrincipal()).Returns(principal);
            _provisioningServiceMock.Setup(s => s.ProvisionUserAsync(providerId, principal.Claims)).ReturnsAsync(provisionedUser);
            _authServiceMock.Setup(s => s.GenerateTokenForUserAsync(provisionedUser)).ReturnsAsync(expectedAuthResult);

            var command = new CompleteJitProvisioningCommand();

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().Be(expectedAuthResult);
            _provisioningServiceMock.Verify(s => s.ProvisionUserAsync(providerId, principal.Claims), Times.Once);
            _authServiceMock.Verify(s => s.GenerateTokenForUserAsync(provisionedUser), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldThrowUnauthorizedAccessException_WhenPrincipalIsNull()
        {
            // Arrange
            _principalResolverMock.Setup(p => p.GetClaimsPrincipal()).Returns((ClaimsPrincipal)null);
            var command = new CompleteJitProvisioningCommand();

            // Act
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<UnauthorizedAccessException>();
        }

        [Theory]
        [InlineData("missing")]
        [InlineData("invalid")]
        public async Task Handle_ShouldThrowBadRequestException_WhenIdpClaimIsInvalidOrMissing(string claimStatus)
        {
            // Arrange
            var claims = new List<Claim>();
            if (claimStatus == "invalid")
            {
                claims.Add(new Claim("storia:idp_id", "not-a-guid"));
            }
            // "missing" case has no claim

            var identity = new ClaimsIdentity(claims, "test");
            var principal = new ClaimsPrincipal(identity);

            _principalResolverMock.Setup(p => p.GetClaimsPrincipal()).Returns(principal);
            var command = new CompleteJitProvisioningCommand();

            // Act
            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<BadRequestException>();
        }
    }
}
