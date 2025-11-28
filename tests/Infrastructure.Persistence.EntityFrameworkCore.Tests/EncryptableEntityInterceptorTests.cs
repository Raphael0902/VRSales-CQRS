using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using StorIA.Core.Domain.Entities;
using Xunit;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Tests
{
    public class EncryptableEntityInterceptorTests : IClassFixture<EncryptionDatabaseFixture>
    {
        private readonly EncryptionDatabaseFixture _fixture;
        private readonly StoriaPrincipal _testPrincipal;

        public EncryptableEntityInterceptorTests(EncryptionDatabaseFixture fixture)
        {
            _fixture = fixture;

            // Reset the mocks before each test to ensure isolation of verifications
            _fixture.CryptoServiceMock.Reset();
            _fixture.PrincipalResolverMock.Reset();

            _testPrincipal = new StoriaPrincipal(
                Guid.NewGuid(),
                _fixture.TenantId,
                new HashSet<string> { "read" },
                new List<string>(),
                new Dictionary<string, string>(),
                null);

            _fixture.PrincipalResolverMock.Setup(p => p.GetCurrentPrincipal()).Returns(_testPrincipal);
        }

        [Fact]
        public async Task SavingChangesAsync_ShouldEncryptEncryptableProperties()
        {
            // Arrange
            var plainText = "this is a secret";
            var encryptedData = new EncryptedData { CipherText = "encrypted_text", MasterKeyId = "key1" };
            var encryptedJson = JsonSerializer.Serialize(encryptedData);

            _fixture.CryptoServiceMock.Setup(c => c.EncryptAsync(_testPrincipal, plainText, "High"))
                              .ReturnsAsync(encryptedData);

            var entity = new SecretEntity { SecretValue = plainText, PlainValue = "not a secret" };

            // Act
            await using (var context = _fixture.CreateContext())
            {
                context.Secrets.Add(entity);
                await context.SaveChangesAsync();
            }

            // Assert
            _fixture.CryptoServiceMock.Verify(c => c.EncryptAsync(_testPrincipal, plainText, "High"), Times.Once);
            entity.SecretValue.Should().Be(encryptedJson);
            entity.PlainValue.Should().Be("not a secret");
        }

        [Fact]
        public async Task SavingChangesAsync_ShouldNotReEncryptAlreadyEncryptedValue()
        {
            // Arrange
            var encryptedData = new EncryptedData { CipherText = "encrypted_text", MasterKeyId = "key1", EncryptedDataKey = "data_key" };
            var alreadyEncryptedJson = JsonSerializer.Serialize(encryptedData);

            var entity = new SecretEntity { SecretValue = alreadyEncryptedJson, PlainValue = "value" };

            // Act
            await using (var context = _fixture.CreateContext())
            {
                context.Secrets.Add(entity);
                await context.SaveChangesAsync();
            }

            // Assert
            _fixture.CryptoServiceMock.Verify(c => c.EncryptAsync(It.IsAny<StoriaPrincipal>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
            entity.SecretValue.Should().Be(alreadyEncryptedJson);
        }

        [Fact]
        public async Task InitializedInstance_ShouldDecryptEncryptedPropertiesOnMaterialization()
        {
            // Arrange
            var decryptedText = "secret is safe";
            var encryptedData = new EncryptedData { CipherText = "encrypted_text", MasterKeyId = "key1" };
            var encryptedJson = JsonSerializer.Serialize(encryptedData);

            _fixture.CryptoServiceMock.Setup(c => c.DecryptAsync(_testPrincipal, It.Is<EncryptedData>(d => d.CipherText == encryptedData.CipherText)))
                              .ReturnsAsync(decryptedText);

            var entityToSeed = new SecretEntity { SecretValue = encryptedJson, PlainValue = "visible" };

            // Use a separate context for seeding to ensure the entity is saved and detached.
            await using (var seedContext = _fixture.CreateContext())
            {
                seedContext.Secrets.Add(entityToSeed);
                await seedContext.SaveChangesAsync();
            }

            // Act
            SecretEntity? result;
            await using (var readContext = _fixture.CreateContext())
            {
                result = await readContext.Secrets.FindAsync(entityToSeed.Id);
            }

            // Assert
            _fixture.CryptoServiceMock.Verify(c => c.DecryptAsync(_testPrincipal, It.Is<EncryptedData>(d => d.CipherText == encryptedData.CipherText)), Times.Once);
            result.Should().NotBeNull();
            result?.SecretValue.Should().Be(decryptedText);
            result?.PlainValue.Should().Be("visible");
        }
    }
}
