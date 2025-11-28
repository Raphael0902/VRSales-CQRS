using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Mongo2Go;
using MongoDB.Driver;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Domain.Interfaces;
using StorIA.Infrastructure.Persistence.MongoDB;
using Xunit;

namespace StorIA.API.IntegrationTests;

// Factory customizada para configurar a aplicação com MongoDB em memória
// Factory customizada para configurar a aplicação com MongoDB em memória
public class MongoDbIntegrationTestFactory : IntegrationTestWebAppFactory<Program>, IDisposable
{
    private readonly MongoDbRunner _mongoRunner;

    public MongoDbIntegrationTestFactory()
    {
        _mongoRunner = MongoDbRunner.Start();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder); // Executa a configuração de autenticação da base

        builder.ConfigureAppConfiguration((context, config) =>
        {
            // Sobrescreve a configuração para usar MongoDB
            config.AddInMemoryCollection(new[]
            {
                new KeyValuePair<string, string>("DatabaseProvider:Provider", "MongoDB"),
                new KeyValuePair<string, string>("ConnectionStrings:MongoDb", _mongoRunner.ConnectionString)
            });
        });

        builder.ConfigureServices(services =>
        {
            // Remove o UnitOfWork do EF Core, se estiver registrado
            services.RemoveAll(typeof(Core.Infrastructure.Persistence.EntityFrameworkCore.UnitOfWork));
        });
    }

    public new void Dispose()
    {
        _mongoRunner.Dispose();
        base.Dispose();
    }
}

public class MongoDbTransactionIntegrationTests : IClassFixture<MongoDbIntegrationTestFactory>
{
    private readonly MongoDbIntegrationTestFactory _factory;

    public MongoDbTransactionIntegrationTests(MongoDbIntegrationTestFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task SaveOperation_WhenExceptionIsThrown_ShouldRollbackTransaction()
    {
        // ARRANGE
        // Crie um escopo para resolver os serviços
        using var scope = _factory.Services.CreateScope();
        var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var tenantRepo = scope.ServiceProvider.GetRequiredService<IAggregateRepository<Tenant>>();

        var tenantId1 = Guid.NewGuid();
        var tenant1 = new Tenant(tenantId1, "Good Tenant", "good-tenant");

        var tenantId2 = Guid.NewGuid();
        var tenant2 = new Tenant(tenantId2, "Bad Tenant", "bad-tenant");

        // ACT
        var exception = await Record.ExceptionAsync(async () =>
        {
            // Inicie a transação
            await uow.BeginTransactionAsync();

            // Salve o primeiro agregado (deve ter sucesso)
            await tenantRepo.SaveAsync(tenant1);

            // Force uma exceção antes de salvar o segundo
            throw new InvalidOperationException("Simulated error to trigger rollback.");

            // Esta linha nunca será alcançada
            // await tenantRepo.SaveAsync(tenant2);

            // await uow.CompleteAsync();
        });

        // ASSERT
        // 1. Verifique se a exceção esperada foi lançada
        exception.Should().NotBeNull();
        exception.Should().BeOfType<InvalidOperationException>();

        // 2. A asserção mais importante: verifique se o primeiro agregado foi revertido.
        // Crie um novo escopo para garantir que estamos obtendo uma instância limpa dos serviços.
        using var verificationScope = _factory.Services.CreateScope();
        var verificationRepo = verificationScope.ServiceProvider.GetRequiredService<IAggregateRepository<Tenant>>();

        var retrievedTenant = await verificationRepo.GetByIdAsync(tenantId1);

        // Se a transação funcionou, o tenant não deve ter eventos, pois o commit nunca aconteceu.
        retrievedTenant.Version.Should().Be(0);
        retrievedTenant.GetUncommittedEvents().Should().BeEmpty();
    }
}
