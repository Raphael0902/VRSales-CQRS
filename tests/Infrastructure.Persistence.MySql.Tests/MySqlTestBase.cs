using DotNet.Testcontainers.Builders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Common.Services;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using System.Security.Claims;
using Testcontainers.MySql;
using Xunit;

namespace StorIA.Infrastructure.Persistence.MySql.Tests;

public abstract class MySqlTestBase : IAsyncLifetime
{
    protected readonly MySqlContainer _mysqlContainer;
    protected IServiceProvider ServiceProvider { get; private set; }

    protected Mock<IStoriaPrincipalResolver> PrincipalResolverMock { get; } = new();
    protected Mock<IUserResolverService> UserResolverServiceMock { get; } = new();
    protected Mock<ICryptoService> CryptoServiceMock { get; } = new();

    protected Guid TenantId { get; private set; }
    protected Guid UserId { get; private set; }

    protected MySqlTestBase()
    {
        _mysqlContainer = new MySqlBuilder()
            .WithDatabase("storia_test_db")
            .WithUsername("test")
            .WithPassword("password")
            .Build();

        ServiceProvider = new ServiceCollection().BuildServiceProvider();
    }

    public async Task InitializeAsync()
    {
        await _mysqlContainer.StartAsync();

        TenantId = Guid.NewGuid();
        UserId = Guid.NewGuid();

        // Setup Principal for Interceptor
        var principal = CreateStoriaPrincipal(TenantId, UserId);
        PrincipalResolverMock.Setup(s => s.GetCurrentPrincipal()).Returns(principal);

        // Setup UserResolver for DbContext
        UserResolverServiceMock.Setup(s => s.GetTenantId()).Returns(TenantId);
        UserResolverServiceMock.Setup(s => s.GetUserId()).Returns(UserId);

        var services = new ServiceCollection();

        services.AddSingleton(PrincipalResolverMock.Object);
        services.AddSingleton(UserResolverServiceMock.Object);
        services.AddSingleton(CryptoServiceMock.Object);
        services.AddSingleton<EncryptableEntityInterceptor>();

        // Manual DI registration to replace the failing AddDbContext extension method.
        // This gives us explicit control over the service registration.
        services.AddSingleton(provider =>
        {
            var connectionString = _mysqlContainer.GetConnectionString();
            return new DbContextOptionsBuilder<MySqlDbContext>()
                .UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 21)),
                    mySqlOptions =>
                    {
                        mySqlOptions.SchemaBehavior(Pomelo.EntityFrameworkCore.MySql.Infrastructure.MySqlSchemaBehavior.Ignore);
                    })
                .Options;
        });

        services.AddScoped<TestDbContext>();
        services.AddScoped<MySqlDbContext, TestDbContext>();

        ServiceProvider = services.BuildServiceProvider();

        using var scope = ServiceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MySqlDbContext>();
        await context.Database.EnsureCreatedAsync();
    }

    public Task DisposeAsync()
    {
        return _mysqlContainer.StopAsync();
    }

    protected StoriaPrincipal CreateStoriaPrincipal(Guid tenantId, Guid userId)
    {
        return new StoriaPrincipal(
            userId,
            tenantId,
            new HashSet<string>(), // Permissions
            new List<string>(),    // Roles
            new Dictionary<string, string>(), // Attributes
            null // HomeRegion
        );
    }

    protected IServiceProvider CreateServiceProviderForTenant(Guid tenantId, Guid userId)
    {
        var services = new ServiceCollection();

        var principalResolverMock = new Mock<IStoriaPrincipalResolver>();
        var userResolverServiceMock = new Mock<IUserResolverService>();
        var cryptoServiceMock = new Mock<ICryptoService>();

        var principal = CreateStoriaPrincipal(tenantId, userId);
        principalResolverMock.Setup(s => s.GetCurrentPrincipal()).Returns(principal);
        userResolverServiceMock.Setup(s => s.GetTenantId()).Returns(tenantId);
        userResolverServiceMock.Setup(s => s.GetUserId()).Returns(userId);

        services.AddScoped(_ => principalResolverMock.Object);
        services.AddScoped(_ => userResolverServiceMock.Object);
        services.AddScoped(_ => cryptoServiceMock.Object);
        services.AddScoped<EncryptableEntityInterceptor>();

        services.AddSingleton(provider =>
        {
            return new DbContextOptionsBuilder<MySqlDbContext>()
                .UseMySql(_mysqlContainer.GetConnectionString(), new MySqlServerVersion(new Version(8, 0, 21)),
                    mySqlOptions => mySqlOptions.SchemaBehavior(Pomelo.EntityFrameworkCore.MySql.Infrastructure.MySqlSchemaBehavior.Ignore))
                .Options;
        });

        services.AddScoped<TestDbContext>();
        services.AddScoped<MySqlDbContext, TestDbContext>();

        return services.BuildServiceProvider();
    }
}
