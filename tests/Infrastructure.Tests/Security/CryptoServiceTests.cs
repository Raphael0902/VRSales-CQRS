using Xunit;
using Moq;
using StorIA.Infrastructure.Security;
using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Domain.Entities;
using System.Threading.Tasks;
using FluentAssertions;
using System;
using System.Collections.Generic;

namespace Infrastructure.Tests.Security
{
    public class CryptoServiceTests
    {
        private readonly Mock<IKeyManagementService> _mockKms;
        private readonly CryptoService _sut;
        private readonly StoriaPrincipal _principal;

        public CryptoServiceTests()
        {
            _mockKms = new Mock<IKeyManagementService>();
            _sut = new CryptoService(_mockKms.Object);
            _principal = new StoriaPrincipal(
                Guid.NewGuid(),
                Guid.NewGuid(),
                new HashSet<string>(),
                new List<string>(),
                new Dictionary<string, string>(),
                null
            );
        }

        [Fact]
        public async Task EncryptAsync_Should_Pass_Through_To_KeyManagementService()
        {
            // Arrange
            var plainText = "my secret data";
            var classification = "Confidential";
            var expectedEncryptedData = new EncryptedData { CipherText = "encrypted" };

            _mockKms.Setup(k => k.EncryptAsync(_principal, plainText, classification))
                .ReturnsAsync(expectedEncryptedData);

            // Act
            var result = await _sut.EncryptAsync(_principal, plainText, classification);

            // Assert
            result.Should().Be(expectedEncryptedData);
            _mockKms.Verify(k => k.EncryptAsync(_principal, plainText, classification), Times.Once);
        }

        [Fact]
        public async Task DecryptAsync_Should_Pass_Through_To_KeyManagementService()
        {
            // Arrange
            var encryptedData = new EncryptedData { CipherText = "encrypted" };
            var expectedPlainText = "my secret data";

            _mockKms.Setup(k => k.DecryptAsync(_principal, encryptedData))
                .ReturnsAsync(expectedPlainText);

            // Act
            var result = await _sut.DecryptAsync(_principal, encryptedData);

            // Assert
            result.Should().Be(expectedPlainText);
            _mockKms.Verify(k => k.DecryptAsync(_principal, encryptedData), Times.Once);
        }
    }
}
