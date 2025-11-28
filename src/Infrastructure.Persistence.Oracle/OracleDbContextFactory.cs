using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Infrastructure.Persistence.Oracle;

/// <summary>
/// A factory for creating instances of <see cref="OracleDbContext"/> at design time.
/// </summary>
/// <remarks>
/// This factory is exclusively used by Entity Framework Core command-line tools (e.g., <c>dotnet ef</c>)
/// to create database migrations or update the database schema. It is <b>NOT</b> used by the application
/// at runtime.
/// <para>
/// Because the runtime dependency injection container is not available during design-time operations,
/// this class manually constructs the context with a valid (but potentially dummy) configuration.
/// </para>
/// </remarks>
/// <design>
/// Allows for "Code-First" migrations to be generated without running the full API application.
/// It bypasses the complexity of <c>IUserResolverService</c> and <c>EncryptableEntityInterceptor</c>
/// by passing null/default values, as these are not required for schema generation.
/// </design>
public class OracleDbContextFactory : IDesignTimeDbContextFactory<OracleDbContext>
{
    /// <summary>
    /// Creates a new instance of <see cref="OracleDbContext"/>.
    /// </summary>
    /// <remarks>
    /// Uses a hardcoded connection string suitable for a local development environment (e.g., a Docker container).
    /// This ensures that <c>dotnet ef migrations add</c> can succeed even if the actual application configuration
    /// is missing or encrypted.
    /// </remarks>
    /// <param name="args">
    /// Command-line arguments passed to the design-time tool. Currently unused.
    /// </param>
    /// <returns>
    /// A configured instance of <see cref="OracleDbContext"/> ready for schema inspection.
    /// </returns>
    public OracleDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<OracleDbContext>();

        // HARDCODED CONNECTION STRING FOR MIGRATIONS ONLY:
        // This connection string points to the standard local Oracle setup (e.g., Docker).
        // It is strictly for generating migration files and does not affect production config.
        optionsBuilder.UseOracle("Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=ORCLCDB)));User Id=storia;Password=storia;");

        // We pass null for the runtime services (UserResolver, Encryption) because
        // they are not needed for generating the SQL schema (DDL).
        // The migration generator only cares about the entity structure (DbSet properties).
        return new OracleDbContext(optionsBuilder.Options, null!, null!);
    }
}
