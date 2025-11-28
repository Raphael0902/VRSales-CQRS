using Xunit;
using StorIA.Infrastructure.Security;
using System.Threading.Tasks;
using FluentAssertions;
using StorIA.Core.Domain.Entities;
using System;
using System.Collections.Generic;

namespace Infrastructure.Tests.Security
{
    public class NoOpKeyManagementServiceTests
    {
        private readonly NoOpKeyManagementService _sut;
        private readonly StoriaPrincipal _principal;

        public NoOpKeyManagementServiceTests()
        {
            _sut = new NoOpKeyManagementService();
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
        public async Task EncryptAsync_ShouldThrowNotSupportedException()
        {
            // Act
            Func<Task> act = () => _sut.EncryptAsync(_principal, "any", "any");

            // Assert
            await act.Should().ThrowAsync<NotSupportedException>();
        }

        [Fact]
        public async Task DecryptAsync_ShouldThrowNotSupportedException()
        {
            // Act
            var encryptedData = new EncryptedData();
            Func<Task> act = () => _sut.DecryptAsync(_principal, encryptedData);

            // Assert
            await act.Should().ThrowAsync<NotSupportedException>();
        }
    }
}
