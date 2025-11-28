using Microsoft.EntityFrameworkCore;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Attributes;
using StorIA.Core.Domain.Entities;
using StorIA.Core.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Tests
{
    // A concrete implementation of the abstract AppDbContext for testing purposes.
    public class TestDbContext : AppDbContext
    {
        public TestDbContext(
            DbContextOptions<TestDbContext> options,
            IUserResolverService userResolverService,
            EncryptableEntityInterceptor encryptableEntityInterceptor)
            : base(options, userResolverService, encryptableEntityInterceptor)
        {
        }
    }

    // A test entity with encryptable properties.
    public class SecretEntity : BaseEntity
    {
        public Guid TenantId { get; set; }

        [Encryptable("High")]
        public string SecretValue { get; set; }

        public string PlainValue { get; set; }

        public SecretEntity()
        {
            SecretValue = string.Empty;
            PlainValue = string.Empty;
        }
    }

    // A test DbContext that includes our secret entity.
    public class EncryptionTestDbContext : TestDbContext
    {
        public DbSet<SecretEntity> Secrets { get; set; }

        public EncryptionTestDbContext(
            DbContextOptions<TestDbContext> options,
            IUserResolverService userResolverService,
            EncryptableEntityInterceptor encryptableEntityInterceptor)
            : base(options, userResolverService, encryptableEntityInterceptor)
        {
        }
    }
}
