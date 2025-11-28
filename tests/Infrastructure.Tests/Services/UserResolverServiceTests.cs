using Xunit;
using Moq;
using StorIA.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using System;
using System.Security.Claims;
using FluentAssertions;
using System.IdentityModel.Tokens.Jwt;

namespace Infrastructure.Tests.Services
{
    public class UserResolverServiceTests
    {
        private readonly Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private readonly UserResolverService _sut;

        public UserResolverServiceTests()
        {
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _sut = new UserResolverService(_mockHttpContextAccessor.Object);
        }

        private void SetupUserClaims(params Claim[] claims)
        {
            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);
            var mockContext = new Mock<HttpContext>();
            mockContext.Setup(c => c.User).Returns(principal);
            _mockHttpContextAccessor.Setup(a => a.HttpContext).Returns(mockContext.Object);
        }

        [Fact]
        public void GetTenantId_WhenClaimExistsAndIsValid_ShouldReturnGuid()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            SetupUserClaims(new Claim("tenantId", tenantId.ToString()));

            // Act
            var result = _sut.GetTenantId();

            // Assert
            result.Should().Be(tenantId);
        }

        [Fact]
        public void GetUserId_WhenClaimExistsAndIsValid_ShouldReturnGuid()
        {
            // Arrange
            var userId = Guid.NewGuid();
            SetupUserClaims(new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()));

            // Act
            var result = _sut.GetUserId();

            // Assert
            result.Should().Be(userId);
        }

        [Fact]
        public void GetTenantId_WhenClaimIsMissing_ShouldThrowInvalidOperationException()
        {
            // Arrange
            SetupUserClaims(); // No claims

            // Act
            Action act = () => _sut.GetTenantId();

            // Assert
            act.Should().Throw<InvalidOperationException>();
        }

        [Fact]
        public void GetUserId_WhenClaimIsMissing_ShouldThrowInvalidOperationException()
        {
            // Arrange
            SetupUserClaims(); // No claims

            // Act
            Action act = () => _sut.GetUserId();

            // Assert
            act.Should().Throw<InvalidOperationException>();
        }

        [Fact]
        public void GetTenantId_WhenClaimIsMalformed_ShouldThrowInvalidOperationException()
        {
            // Arrange
            SetupUserClaims(new Claim("tenantId", "not-a-guid"));

            // Act
            Action act = () => _sut.GetTenantId();

            // Assert
            act.Should().Throw<InvalidOperationException>();
        }

        [Fact]
        public void GetUserId_WhenClaimIsMalformed_ShouldThrowInvalidOperationException()
        {
            // Arrange
            SetupUserClaims(new Claim(JwtRegisteredClaimNames.Sub, "not-a-guid"));

            // Act
            Action act = () => _sut.GetUserId();

            // Assert
            act.Should().Throw<InvalidOperationException>();
        }

        [Fact]
        public void GetTenantId_WhenHttpContextIsNull_ShouldThrowInvalidOperationException()
        {
            // Arrange
            _mockHttpContextAccessor.Setup(a => a.HttpContext).Returns((HttpContext?)null);

            // Act
            Action act = () => _sut.GetTenantId();

            // Assert
            act.Should().Throw<InvalidOperationException>();
        }
    }
}
