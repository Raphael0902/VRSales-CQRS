using System;
using Microsoft.EntityFrameworkCore;
using Moq;
using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Common.Services;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using StorIA.Infrastructure.Persistence.SqlServer;

namespace Infrastructure.Persistence.SqlServer.Tests.UnitTests.Fixtures
{
    public class DbContextTestFixture : IDisposable
    {
        public SqlServerDbContext DbContext { get; }
        public Mock<IUserResolverService> MockUserResolverService { get; }
        public Mock<EncryptableEntityInterceptor> MockEncryptableEntityInterceptor { get; }

        public DbContextTestFixture()
        {
            var options = new DbContextOptionsBuilder<SqlServerDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            MockUserResolverService = new Mock<IUserResolverService>();
            // EncryptableEntityInterceptor requires a non-trivial setup for its dependencies.
            // For now, we mock it directly. A deeper test could involve setting up its real dependencies.
            var mockCryptoService = new Mock<ICryptoService>();
            var mockPrincipalResolver = new Mock<IStoriaPrincipalResolver>();
            MockEncryptableEntityInterceptor = new Mock<EncryptableEntityInterceptor>(mockCryptoService.Object, mockPrincipalResolver.Object);


            DbContext = new SqlServerDbContext(options, MockUserResolverService.Object, MockEncryptableEntityInterceptor.Object);
        }

        public void Dispose()
        {
            DbContext.Dispose();
        }
    }
}
