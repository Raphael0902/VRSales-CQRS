using System;
using Xunit;
using FluentAssertions;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Domain.Tests.Entities
{
    public class UserTests
    {
        private readonly Guid _tenantId = Guid.NewGuid();

        [Fact]
        public void Constructor_With_Valid_Parameters_Should_Create_Active_User()
        {
            // Arrange
            var fullName = "John Doe";
            var email = "john.doe@example.com";

            // Act
            var user = new User(fullName, email, _tenantId);

            // Assert
            user.Id.Should().NotBeEmpty();
            user.FullName.Should().Be(fullName);
            user.Email.Should().Be(email.ToLowerInvariant());
            user.TenantId.Should().Be(_tenantId);
            user.IsActive.Should().BeTrue();
            user.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
            user.UpdatedAt.Should().BeNull();
            user.PasswordHash.Should().BeEmpty();
        }

        [Theory]
        [InlineData(" ", "test@test.com")]
        [InlineData(null, "test@test.com")]
        [InlineData("John Doe", " ")]
        [InlineData("John Doe", "invalid-email")]
        [InlineData("John Doe", null)]
        public void Constructor_With_Invalid_Parameters_Should_Throw_ArgumentException(string fullName, string email)
        {
            // Act & Assert
            Action act = () => new User(fullName, email, _tenantId);
            act.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void Constructor_Should_Normalize_Email_To_Lower_Case()
        {
            // Arrange
            var email = "John.Doe@EXAMPLE.com";

            // Act
            var user = new User("John Doe", email, _tenantId);

            // Assert
            user.Email.Should().Be(email.ToLowerInvariant());
        }

        [Fact]
        public void UpdateDetails_Should_Update_FullName_And_Email()
        {
            // Arrange
            var user = new User("Old Name", "old@example.com", _tenantId);
            var newName = "New Name";
            var newEmail = "new@example.com";

            // Act
            user.UpdateDetails(newName, newEmail);

            // Assert
            user.FullName.Should().Be(newName);
            user.Email.Should().Be(newEmail);
            user.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void SetPassword_With_Valid_Hash_Should_Update_PasswordHash()
        {
            // Arrange
            var user = new User("John Doe", "test@example.com", _tenantId);
            var passwordHash = "a_very_secure_hash";

            // Act
            user.SetPassword(passwordHash);

            // Assert
            user.PasswordHash.Should().Be(passwordHash);
            user.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Theory]
        [InlineData(null)]
        [InlineData(" ")]
        [InlineData("")]
        public void SetPassword_With_Invalid_Hash_Should_Throw_ArgumentException(string hash)
        {
            // Arrange
            var user = new User("John Doe", "test@example.com", _tenantId);

            // Act & Assert
            Action act = () => user.SetPassword(hash);
            act.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void Deactivate_Should_Set_IsActive_To_False()
        {
            // Arrange
            var user = new User("John Doe", "test@example.com", _tenantId);

            // Act
            user.Deactivate();

            // Assert
            user.IsActive.Should().BeFalse();
            user.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void Activate_Should_Set_IsActive_To_True()
        {
            // Arrange
            var user = new User("John Doe", "test@example.com", _tenantId);
            user.Deactivate(); // Deactivate first

            // Act
            user.Activate();

            // Assert
            user.IsActive.Should().BeTrue();
            user.UpdatedAt.Should().NotBeNull();
        }

        [Fact]
        public void CreateFederatedUser_Should_Create_User_With_Federated_Properties()
        {
            // Arrange
            var fullName = "Federated User";
            var email = "federated@example.com";
            var externalId = "sub12345";
            var authType = "OIDC";

            // Act
            var user = User.CreateFederatedUser(fullName, email, _tenantId, externalId, authType);

            // Assert
            user.FullName.Should().Be(fullName);
            user.Email.Should().Be(email);
            user.ExternalId.Should().Be(externalId);
            user.AuthenticationType.Should().Be(authType);
            user.PasswordHash.Should().Be("FEDERATED_LOGIN");
            user.IsActive.Should().BeTrue();
        }

        [Fact]
        public void UpdateFederatedUser_Should_Update_Details_Correctly()
        {
            // Arrange
            var user = User.CreateFederatedUser("Old Name", "old@example.com", _tenantId, "sub", "SAML");
            var newName = "New Federated Name";
            var newEmail = "newfederated@example.com";

            // Act
            user.UpdateFederatedUser(newName, newEmail);

            // Assert
            user.FullName.Should().Be(newName);
            user.Email.Should().Be(newEmail);
            user.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }
    }
}
