using System;
using System.Reflection;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Services;
using StorIA.Core.Domain.Entities;
using Xunit;

namespace StorIA.Application.Tests.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IPasswordHasher> _passwordHasherMock;
        private readonly Mock<IJwtTokenGenerator> _jwtTokenGeneratorMock;
        private readonly Mock<IConfiguration> _configurationMock;
        private readonly AuthService _authService;
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IRefreshTokenRepository> _refreshTokenRepositoryMock;

        public AuthServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _passwordHasherMock = new Mock<IPasswordHasher>();
            _jwtTokenGeneratorMock = new Mock<IJwtTokenGenerator>();
            _configurationMock = new Mock<IConfiguration>();

            _userRepositoryMock = new Mock<IUserRepository>();
            _refreshTokenRepositoryMock = new Mock<IRefreshTokenRepository>();
            _unitOfWorkMock.Setup(u => u.Users).Returns(_userRepositoryMock.Object);
            _unitOfWorkMock.Setup(u => u.RefreshTokens).Returns(_refreshTokenRepositoryMock.Object);

            _authService = new AuthService(
                _unitOfWorkMock.Object,
                _passwordHasherMock.Object,
                _jwtTokenGeneratorMock.Object,
                _configurationMock.Object);
        }

        [Fact]
        public async Task LoginAsync_Should_ReturnAuthResult_WhenCredentialsAreValidAndUserIsActive()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var user = new User("Test User", "test@example.com", tenantId);
            user.SetPassword("hashed_password");

            var password = "password123";
            var jwtToken = "generated_jwt";
            var expiryDate = DateTime.UtcNow.AddHours(1);

            _userRepositoryMock.Setup(u => u.GetByEmailWithPermissionsAsync(user.Email)).ReturnsAsync(user);
            _passwordHasherMock.Setup(p => p.VerifyPassword(user.PasswordHash, password)).Returns(true);
            _jwtTokenGeneratorMock.Setup(g => g.GenerateToken(user)).Returns((jwtToken, expiryDate));
            _configurationMock.Setup(c => c["JwtSettings:RefreshTokenExpiryInDays"]).Returns("7");

            // Act
            var result = await _authService.LoginAsync(user.Email, password);

            // Assert
            result.Should().NotBeNull();
            result.Token.Should().Be(jwtToken);
            result.UserId.Should().Be(user.Id);
            _refreshTokenRepositoryMock.Verify(r => r.AddAsync(It.IsAny<RefreshToken>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.CompleteAsync(), Times.Once);
        }

        [Fact]
        public async Task LoginAsync_Should_ReturnNull_WhenPasswordIsIncorrect()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var user = new User("Test User", "test@example.com", tenantId);
            user.SetPassword("hashed_password");
            var password = "wrong_password";

            _userRepositoryMock.Setup(u => u.GetByEmailWithPermissionsAsync(user.Email)).ReturnsAsync(user);
            _passwordHasherMock.Setup(p => p.VerifyPassword(user.PasswordHash, password)).Returns(false);

            // Act
            var result = await _authService.LoginAsync(user.Email, password);

            // Assert
            result.Should().BeNull();
            _jwtTokenGeneratorMock.Verify(g => g.GenerateToken(It.IsAny<User>()), Times.Never);
            _refreshTokenRepositoryMock.Verify(r => r.AddAsync(It.IsAny<RefreshToken>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.CompleteAsync(), Times.Never);
        }

        [Fact]
        public async Task LoginAsync_Should_ReturnNull_WhenUserNotFound()
        {
            // Arrange
            var email = "test@example.com";
            var password = "password123";

            _userRepositoryMock.Setup(u => u.GetByEmailWithPermissionsAsync(email)).ReturnsAsync((User)null);

            // Act
            var result = await _authService.LoginAsync(email, password);

            // Assert
            result.Should().BeNull();
            _passwordHasherMock.Verify(p => p.VerifyPassword(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task LoginAsync_Should_ReturnNull_WhenUserIsInactive()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var user = new User("Test User", "test@example.com", tenantId);
            user.Deactivate(); // User is not active

            var password = "password123";

            _userRepositoryMock.Setup(u => u.GetByEmailWithPermissionsAsync(user.Email)).ReturnsAsync(user);

            // Act
            var result = await _authService.LoginAsync(user.Email, password);

            // Assert
            result.Should().BeNull();
            _passwordHasherMock.Verify(p => p.VerifyPassword(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task RefreshTokenAsync_Should_ReturnNewAuthResult_WhenTokenIsValid()
        {
            // Arrange
            var user = new User("Test User", "test@example.com", Guid.NewGuid());
            var refreshToken = new RefreshToken("valid_token", user.Id, DateTime.UtcNow.AddDays(1));

            // Use reflection to set the private 'User' property to simulate EF Core's Include
            var userProperty = typeof(RefreshToken).GetProperty(nameof(RefreshToken.User), BindingFlags.Public | BindingFlags.Instance);
            userProperty.SetValue(refreshToken, user, null);

            var newJwt = "new_jwt";
            var newExpiry = DateTime.UtcNow.AddHours(1);

            _refreshTokenRepositoryMock.Setup(r => r.GetByTokenAsync("valid_token")).ReturnsAsync(refreshToken);
            _userRepositoryMock.Setup(u => u.GetByEmailWithPermissionsAsync(user.Email)).ReturnsAsync(user);
            _jwtTokenGeneratorMock.Setup(g => g.GenerateToken(user)).Returns((newJwt, newExpiry));
            _configurationMock.Setup(c => c["JwtSettings:RefreshTokenExpiryInDays"]).Returns("7");

            // Act
            var result = await _authService.RefreshTokenAsync("valid_token");

            // Assert
            result.Should().NotBeNull();
            result.Token.Should().Be(newJwt);
            refreshToken.IsRevoked.Should().BeTrue(); // Ensure old token was revoked
            _refreshTokenRepositoryMock.Verify(r => r.AddAsync(It.Is<RefreshToken>(rt => rt.UserId == user.Id && rt.Token != "valid_token")), Times.Once);
            _unitOfWorkMock.Verify(u => u.CompleteAsync(), Times.Once);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("inactive")]
        public async Task RefreshTokenAsync_Should_ReturnNull_WhenTokenIsNotFoundOrInactive(string tokenStatus)
        {
            // Arrange
            var token = "invalid_or_inactive_token";
            RefreshToken refreshToken = null;
            if (tokenStatus == "inactive")
            {
                refreshToken = new RefreshToken(token, Guid.NewGuid(), DateTime.UtcNow.AddDays(1));
                refreshToken.Revoke(); // IsActive becomes false
            }

            _refreshTokenRepositoryMock.Setup(r => r.GetByTokenAsync(token)).ReturnsAsync(refreshToken);

            // Act
            var result = await _authService.RefreshTokenAsync(token);

            // Assert
            result.Should().BeNull();
            _jwtTokenGeneratorMock.Verify(g => g.GenerateToken(It.IsAny<User>()), Times.Never);
            _unitOfWorkMock.Verify(u => u.CompleteAsync(), Times.Never);
        }
    }
}
