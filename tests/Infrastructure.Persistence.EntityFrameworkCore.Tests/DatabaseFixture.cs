using System;
using Microsoft.EntityFrameworkCore;
using Moq;
using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Common.Services;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Tests
{
    /// <summary>
    /// An xUnit Class Fixture to manage the lifetime of a shared in-memory database context for tests.
    /// This pattern solves the EF Core 'ManyServiceProvidersCreatedWarning' by ensuring that the
    /// DbContextOptions (and thus the internal service provider) are created only once per test class.
    /// </summary>
    public class DatabaseFixture : IDisposable
    {
        public readonly DbContextOptions<TestDbContext> Options;
        public readonly EncryptableEntityInterceptor Interceptor;
        public readonly Mock<IUserResolverService> UserResolverServiceMock;
        public readonly Mock<ICryptoService> CryptoServiceMock;
        public readonly Mock<IStoriaPrincipalResolver> PrincipalResolverMock;
        public readonly Guid TenantId = Guid.NewGuid();

        public DatabaseFixture()
        {
            UserResolverServiceMock = new Mock<IUserResolverService>();
            UserResolverServiceMock.Setup(s => s.GetTenantId()).Returns(TenantId);

            CryptoServiceMock = new Mock<ICryptoService>();
            PrincipalResolverMock = new Mock<IStoriaPrincipalResolver>();

            Interceptor = new EncryptableEntityInterceptor(CryptoServiceMock.Object, PrincipalResolverMock.Object);

            Options = new DbContextOptionsBuilder<TestDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .AddInterceptors(Interceptor)
                .Options;
        }

        /// <summary>
        /// Creates a fresh DbContext instance for each test, ensuring test isolation.
        /// It reuses the shared DbContextOptions.
        /// </summary>
        public TestDbContext CreateContext() => new TestDbContext(Options, UserResolverServiceMock.Object, Interceptor);

        public void Dispose()
        {
            // Nothing to dispose for the in-memory database, but this is here for good practice.
        }
    }
}
