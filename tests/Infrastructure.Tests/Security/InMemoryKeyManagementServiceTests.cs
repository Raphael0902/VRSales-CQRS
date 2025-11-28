using Xunit;
using StorIA.Infrastructure.Security;
using System.Threading.Tasks;
using FluentAssertions;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Application.Common.Exceptions;
using Moq;
using StorIA.Core.Application.Common.Interfaces;
using System.Collections.Generic;
using System;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Tests.Security
{
    public class InMemoryKeyManagementServiceTests
    {
        private readonly InMemoryKeyManagementService _sut;
        private readonly StoriaPrincipal _principal;
        private readonly Mock<IPolicyDecisionPoint> _mockPdp;

        public InMemoryKeyManagementServiceTests()
        {
            var mockLogger = new Mock<ILogger<InMemoryKeyManagementService>>();
            _mockPdp = new Mock<IPolicyDecisionPoint>();
            _sut = new InMemoryKeyManagementService(mockLogger.Object, _mockPdp.Object);
            _principal = new StoriaPrincipal(
                Guid.NewGuid(),
                Guid.NewGuid(),
                new HashSet<string>(),
                new List<string>(),
                new Dictionary<string, string>(),
                null
            );

            _mockPdp.Setup(p => p.EvaluateAsync(It.IsAny<object>()))
                .ReturnsAsync(true);
        }

        [Fact]
        public async Task EncryptAsync_WhenAllowed_ShouldReturnEncryptedData()
        {
            // Arrange
            var plainText = "my secret data";
            var classification = "Confidential";

            // Act
            var result = await _sut.EncryptAsync(_principal, plainText, classification);

            // Assert
            result.Should().NotBeNull();
            result.MasterKeyId.Should().NotBeNullOrEmpty();
            result.CipherText.Should().NotBeNullOrEmpty();
            result.EncryptedDataKey.Should().NotBeNullOrEmpty();
            result.DataClassification.Should().Be(classification);
        }

        [Fact]
        public async Task EncryptAsync_WhenDenied_ShouldThrowForbiddenAccessException()
        {
            // Arrange
            var plainText = "my secret data";
            var classification = "Confidential";
            _mockPdp.Setup(p => p.EvaluateAsync(It.IsAny<object>()))
                .ReturnsAsync(false);

            // Act
            Func<Task> act = () => _sut.EncryptAsync(_principal, plainText, classification);

            // Assert
            await act.Should().ThrowAsync<ForbiddenAccessException>();
        }

        [Fact]
        public async Task EncryptAndDecrypt_WhenAllowed_ShouldReturnOriginalPlainText()
        {
            // Arrange
            var plainText = "my secret data";
            var classification = "Confidential";

            // Act
            var encryptedData = await _sut.EncryptAsync(_principal, plainText, classification);
            var decryptedText = await _sut.DecryptAsync(_principal, encryptedData);

            // Assert
            decryptedText.Should().Be(plainText);
        }

        [Fact]
        public async Task DecryptAsync_WhenDenied_ShouldThrowForbiddenAccessException()
        {
            // Arrange
            var plainText = "my secret data";
            var classification = "Confidential";
            var encryptedData = await _sut.EncryptAsync(_principal, plainText, classification);

            _mockPdp.Setup(p => p.EvaluateAsync(It.IsAny<object>()))
                .ReturnsAsync(false);

            // Act
            Func<Task> act = () => _sut.DecryptAsync(_principal, encryptedData);

            // Assert
            await act.Should().ThrowAsync<ForbiddenAccessException>();
        }
    }
}
