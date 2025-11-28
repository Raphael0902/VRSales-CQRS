using Xunit;
using Moq;
using StorIA.Infrastructure.Security;
using StorIA.Core.Domain.Entities;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Reflection;

namespace Infrastructure.Tests.Security
{
    public class JwtTokenGeneratorTests
    {
        private readonly Mock<IConfiguration> _mockConfig;
        private readonly JwtTokenGenerator _sut;
        private readonly User _user;

        public JwtTokenGeneratorTests()
        {
            _mockConfig = new Mock<IConfiguration>();

            _mockConfig.Setup(c => c["JwtSettings:Secret"]).Returns("a-very-secret-and-long-key-for-testing-purpose");
            _mockConfig.Setup(c => c["JwtSettings:Issuer"]).Returns("test-issuer");
            _mockConfig.Setup(c => c["JwtSettings:Audience"]).Returns("test-audience");
            _mockConfig.Setup(c => c["JwtSettings:ExpiryInMinutes"]).Returns("60");

            _sut = new JwtTokenGenerator(_mockConfig.Object);

            var tenantId = Guid.NewGuid();
            _user = new User("Test User", "test@example.com", tenantId);

            var permRead = new Permission("permission:read", "");
            var permWrite = new Permission("permission:write", "");

            var adminRole = new Role(tenantId, "Admin");
            var rolePermission = new RolePermission { RoleId = adminRole.Id, PermissionId = permRead.Id, Permission = permRead };
            adminRole.Permissions.Add(rolePermission);

            _user.Roles.Add(adminRole);

            var customPermWrite = new UserPermission(_user.Id, permWrite.Id, true);
            var customPermReadRevoke = new UserPermission(_user.Id, permRead.Id, false);

            // Using reflection to set private setter for navigation property
            typeof(UserPermission).GetProperty("Permission", BindingFlags.Public | BindingFlags.Instance)?.SetValue(customPermWrite, permWrite);
            typeof(UserPermission).GetProperty("Permission", BindingFlags.Public | BindingFlags.Instance)?.SetValue(customPermReadRevoke, permRead);

            _user.CustomPermissions.Add(customPermWrite);
            _user.CustomPermissions.Add(customPermReadRevoke);
        }

        [Fact]
        public void GenerateToken_Should_Create_Valid_Jwt_Token()
        {
            // Act
            var (token, _) = _sut.GenerateToken(_user);
            var handler = new JwtSecurityTokenHandler();
            var decodedToken = handler.ReadJwtToken(token);

            // Assert
            token.Should().NotBeNullOrEmpty();
            decodedToken.Should().NotBeNull();
            decodedToken.Issuer.Should().Be("test-issuer");
            decodedToken.Audiences.Should().Contain("test-audience");
        }

        [Fact]
        public void GenerateToken_Should_Contain_Correct_Standard_Claims()
        {
            // Act
            var (token, _) = _sut.GenerateToken(_user);
            var decodedToken = new JwtSecurityTokenHandler().ReadJwtToken(token);

            // Assert
            decodedToken.Claims.Should().ContainSingle(c => c.Type == JwtRegisteredClaimNames.Sub && c.Value == _user.Id.ToString());
            decodedToken.Claims.Should().ContainSingle(c => c.Type == JwtRegisteredClaimNames.Email && c.Value == _user.Email);
            decodedToken.Claims.Should().ContainSingle(c => c.Type == JwtRegisteredClaimNames.Name && c.Value == _user.FullName);
            decodedToken.Claims.Should().ContainSingle(c => c.Type == "tenantId" && c.Value == _user.TenantId.ToString());
        }

        [Fact]
        public void GenerateToken_Should_Calculate_And_Include_Effective_Permissions()
        {
            // Act
            var (token, _) = _sut.GenerateToken(_user);
            var decodedToken = new JwtSecurityTokenHandler().ReadJwtToken(token);
            var permissions = decodedToken.Claims.Where(c => c.Type == "permission").Select(c => c.Value).ToList();

            // Assert
            permissions.Should().Contain("permission:write");
            permissions.Should().NotContain("permission:read"); // Was revoked
            permissions.Should().HaveCount(1);
        }

        [Fact]
        public void GenerateToken_Should_Set_Correct_Expiration()
        {
            // Arrange
            var now = DateTime.UtcNow;

            // Act
            var (_, expiryDate) = _sut.GenerateToken(_user);

            // Assert
            expiryDate.Should().BeCloseTo(now.AddMinutes(60), TimeSpan.FromSeconds(5));
        }

        [Fact]
        public void GenerateToken_Should_Be_Signed_With_Correct_Key_And_Algorithm()
        {
            // Act
            var (token, _) = _sut.GenerateToken(_user);
            var handler = new JwtSecurityTokenHandler();
            var secret = "a-very-secret-and-long-key-for-testing-purpose";
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));

            // Assert
            Action validation = () => handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = false
            }, out _);

            validation.Should().NotThrow();
        }
    }
}
