
namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Tests
{
    public class EncryptionDatabaseFixture : DatabaseFixture
    {
        public new EncryptionTestDbContext CreateContext() => new EncryptionTestDbContext(Options, UserResolverServiceMock.Object, Interceptor);
    }
}
