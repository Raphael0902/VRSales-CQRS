using Xunit;
using StorIA.Infrastructure.Security;
using FluentAssertions;

namespace Infrastructure.Tests.Security
{
    public class PasswordHasherTests
    {
        private readonly PasswordHasher _sut = new PasswordHasher();

        [Fact]
        public void HashPassword_ShouldReturnNonEmptyString()
        {
            // Arrange
            var password = "mysecretpassword";

            // Act
            var hashedPassword = _sut.HashPassword(password);

            // Assert
            hashedPassword.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public void HashPassword_ShouldNotReturnOriginalPassword()
        {
            // Arrange
            var password = "mysecretpassword";

            // Act
            var hashedPassword = _sut.HashPassword(password);

            // Assert
            hashedPassword.Should().NotBe(password);
        }

        [Fact]
        public void VerifyPassword_WithCorrectPassword_ShouldReturnTrue()
        {
            // Arrange
            var password = "mysecretpassword";
            var hashedPassword = _sut.HashPassword(password);

            // Act
            var result = _sut.VerifyPassword(hashedPassword, password);

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public void VerifyPassword_WithIncorrectPassword_ShouldReturnFalse()
        {
            // Arrange
            var password = "mysecretpassword";
            var incorrectPassword = "wrongpassword";
            var hashedPassword = _sut.HashPassword(password);

            // Act
            var result = _sut.VerifyPassword(hashedPassword, incorrectPassword);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public void HashPassword_WithSamePassword_ShouldProduceDifferentHashes()
        {
            // Arrange
            var password = "mysecretpassword";

            // Act
            var hashedPassword1 = _sut.HashPassword(password);
            var hashedPassword2 = _sut.HashPassword(password);

            // Assert
            hashedPassword1.Should().NotBe(hashedPassword2);
        }

        [Fact]
        public void VerifyPassword_WithEmptyPassword_ShouldReturnFalse()
        {
            // Arrange
            var password = "mysecretpassword";
            var hashedPassword = _sut.HashPassword(password);

            // Act
            var result = _sut.VerifyPassword(hashedPassword, "");

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public void VerifyPassword_WithEmptyHash_ShouldReturnFalse()
        {
            // Arrange
            var password = "mysecretpassword";

            // Act
            var result = _sut.VerifyPassword("", password);

            // Assert
            result.Should().BeFalse();
        }
    }
}
