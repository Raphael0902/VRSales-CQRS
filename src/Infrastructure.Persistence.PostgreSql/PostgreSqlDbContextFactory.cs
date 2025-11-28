using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Infrastructure.Persistence.PostgreSql;

/// <summary>
/// A factory for creating instances of <see cref="PostgreSqlDbContext"/> at design time.
/// </summary>
/// <remarks>
/// <para>
/// This factory is utilized by EF Core command-line tools (e.g., <c>dotnet ef migrations add</c>)
/// to instantiate the context without launching the full application.
/// </para>
/// <para>
/// It allows for the generation of migrations and database updates even when the application runtime
/// environment (and its DI container) is not fully available.
/// </para>
/// </remarks>
public class PostgreSqlDbContextFactory : IDesignTimeDbContextFactory<PostgreSqlDbContext>
{
    /// <summary>
    /// Creates a new instance of <see cref="PostgreSqlDbContext"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Uses a hardcoded local connection string intended solely for generating migration metadata.
    /// This connection string is not used at runtime by the application.
    /// </para>
    /// <para>
    /// Dependencies like <see cref="StorIA.Core.Application.Interfaces.IUserResolverService"/> and
    /// <see cref="StorIA.Core.Infrastructure.Persistence.EntityFrameworkCore.Interceptors.EncryptableEntityInterceptor"/>
    /// are passed as <c>null</c> because they are not required for schema generation.
    /// </para>
    /// </remarks>
    /// <param name="args">
    /// Command-line arguments passed by the design-time tool.
    /// </param>
    /// <returns>
    /// An initialized instance of <see cref="PostgreSqlDbContext"/>.
    /// </returns>
    public PostgreSqlDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<PostgreSqlDbContext>();

        // Use a standard local connection string for design-time operations.
        // This ensures the tool can inspect the provider capabilities (Npgsql) without needing valid credentials.
        optionsBuilder.UseNpgsql("Host=localhost;Database=storia;Username=postgres;Password=postgres");

        // DESIGN-TIME INSTANTIATION:
        // We pass null for runtime services (IUserResolverService, EncryptableEntityInterceptor)
        // because they are runtime dependencies not needed for calculating the database schema model.
        return new PostgreSqlDbContext(optionsBuilder.Options, null!, null!);
    }
}
