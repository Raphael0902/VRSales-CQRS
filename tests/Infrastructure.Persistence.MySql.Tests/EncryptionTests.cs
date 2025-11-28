using Dapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using StorIA.Core.Domain.Entities;
using StorIA.Infrastructure.Persistence.MySql.Tests.TestEntities;
using System.Text.Json;
using Xunit;

namespace StorIA.Infrastructure.Persistence.MySql.Tests;

public class EncryptionTests : MySqlTestBase
{
    [Fact]
    public async Task EncryptableInterceptor_EncryptsAndDecrypts_Data()
    {
        // Arrange
        const string sensitiveData = "This is a secret!";
        var entity = new EncryptableTestEntity
        {
            Description = "Test Encryption",
            SensitiveData = sensitiveData,
            TenantId = TenantId
        };

        // Mock the encryption service
        var encryptedJson = JsonSerializer.Serialize(new EncryptedData { CipherText = "ENCRYPTED_TEXT" });
        CryptoServiceMock.Setup(s => s.EncryptAsync(It.IsAny<StoriaPrincipal>(), sensitiveData, "pii"))
            .ReturnsAsync(new EncryptedData { CipherText = "ENCRYPTED_TEXT" });
        CryptoServiceMock.Setup(s => s.DecryptAsync(It.IsAny<StoriaPrincipal>(), It.Is<EncryptedData>(d => d.CipherText == "ENCRYPTED_TEXT")))
            .ReturnsAsync(sensitiveData);

        using var scope = ServiceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MySqlDbContext>();

        // Act
        context.Add(entity);
        await context.SaveChangesAsync();

        // Detach the entity to ensure we get a fresh copy from the DB
        context.Entry(entity).State = EntityState.Detached;

        // Assert (Decryption)
        var savedEntity = await context.Set<EncryptableTestEntity>().FindAsync(entity.Id);
        savedEntity.Should().NotBeNull();
        savedEntity!.SensitiveData.Should().Be(sensitiveData);

        // Assert (Encryption)
        var connection = context.Database.GetDbConnection();
        var rawData = await connection.QuerySingleAsync<string>(
            $"SELECT SensitiveData FROM EncryptableTestEntities WHERE Id = '{entity.Id}'");

        rawData.Should().NotBe(sensitiveData);
        rawData.Should().Contain("ENCRYPTED_TEXT");
    }
}
