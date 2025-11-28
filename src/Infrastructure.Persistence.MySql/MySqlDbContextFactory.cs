using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Infrastructure.Persistence.MySql;

/// <summary>
/// A design-time factory for creating <see cref="MySqlDbContext"/> instances.
/// </summary>
/// <remarks>
/// This factory is used exclusively by the Entity Framework Core CLI tools (e.g., dotnet ef migrations add)
/// to instantiate the context without starting the full application.
/// It allows for the generation of migration files even when the runtime dependency injection container
/// is not available or fully configured.
/// <para>
/// Note: This factory uses a hardcoded connection string and version to satisfy the tooling requirements
/// for generating the model snapshot. This connection string is NOT used at runtime.
/// </para>
/// </remarks>
public class MySqlDbContextFactory : IDesignTimeDbContextFactory<MySqlDbContext>
{
    /// <summary>
    /// Creates a new instance of <see cref="MySqlDbContext"/> configured for design-time usage.
    /// </summary>
    /// <remarks>
    /// This method configures the DbContext with the Pomelo MySQL provider.
    /// It specifies a fixed server version (8.0.21) to ensure deterministic migration generation,
    /// avoiding the need for a live database connection to auto-detect the version.
    /// </remarks>
    /// <param name="args">
    /// Arguments provided by the design-time tools. Not currently used.
    /// </param>
    /// <returns>
    /// A configured instance of <see cref="MySqlDbContext"/>.
    /// </returns>
    public MySqlDbContext CreateDbContext(string[] args)
    {
        // INTERNAL COMMENT:
        // Create the builder for MySqlDbContext options.
        var optionsBuilder = new DbContextOptionsBuilder<MySqlDbContext>();

        // INTERNAL COMMENT:
        // Use a dummy connection string. Since we are only generating migrations (code),
        // we don't strictly need to connect to a real database if we specify the ServerVersion manually.
        // However, some tools might validate the string format.
        optionsBuilder.UseMySql("Server=localhost;Database=storia;User=root;Password=root;",
                                new MySqlServerVersion(new Version(8, 0, 21)));

        // INTERNAL COMMENT:
        // Passing null for dependencies (IUserResolverService, EncryptableEntityInterceptor) is safe here
        // because the design-time tools do not execute runtime logic that relies on them
        // (like resolving the current user or intercepting SaveChanges).
        // The factory's sole purpose is to expose the model definition (OnModelCreating).
        return new MySqlDbContext(optionsBuilder.Options, null!, null!);
    }
}
