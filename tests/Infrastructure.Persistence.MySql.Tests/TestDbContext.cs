using Microsoft.EntityFrameworkCore;
using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using StorIA.Infrastructure.Persistence.MySql.Tests.TestEntities;

namespace StorIA.Infrastructure.Persistence.MySql.Tests;

public class TestDbContext : MySqlDbContext
{
    private readonly IUserResolverService _userResolverService;

    public TestDbContext(
        DbContextOptions<MySqlDbContext> options,
        IUserResolverService userResolverService,
        EncryptableEntityInterceptor encryptableEntityInterceptor)
        : base(options, userResolverService, encryptableEntityInterceptor)
    {
        _userResolverService = userResolverService;
    }

    public DbSet<TestEntity> TestEntities { get; set; }
    public DbSet<EncryptableTestEntity> EncryptableTestEntities { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TestEntity>().HasQueryFilter(e => e.TenantId == _userResolverService.GetTenantId());
        modelBuilder.Entity<EncryptableTestEntity>().HasQueryFilter(e => e.TenantId == _userResolverService.GetTenantId());
    }
}
