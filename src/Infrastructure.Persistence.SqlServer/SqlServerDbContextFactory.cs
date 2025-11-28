using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Infrastructure.Persistence.SqlServer;

/// <summary>
/// A factory for creating <see cref="SqlServerDbContext"/> instances at design-time.
/// Used by EF Core tools (e.g., 'dotnet ef migrations') to generate migrations.
/// </summary>
/// <remarks>
/// <para>
/// This factory allows the EF Core CLI tools to instantiate the DbContext without starting the full application.
/// It bypasses the Dependency Injection container.
/// </para>
/// <para>
/// <strong>Warning:</strong> This class should NEVER be used in production code.
/// It is strictly for development and CI/CD pipeline operations related to schema management.
/// </para>
/// </remarks>
public class SqlServerDbContextFactory : IDesignTimeDbContextFactory<SqlServerDbContext>
{
    /// <summary>
    /// Creates a new instance of <see cref="SqlServerDbContext"/> configured for design-time usage.
    /// </summary>
    /// <param name="args">
    /// Command-line arguments passed to the design-time tool. Usually unused.
    /// </param>
    /// <returns>
    /// A configured instance of <see cref="SqlServerDbContext"/>.
    /// </returns>
    public SqlServerDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<SqlServerDbContext>();

        // DESIGN-TIME CONFIGURATION:
        // We use a hardcoded local connection string or one derived from args.
        // This connection is only used to inspect the model, not to access data,
        // unless applying migrations directly (which uses the target database).
        optionsBuilder.UseSqlServer("Server=.;Database=StorIA;Trusted_Connection=True;");

        // DEPENDENCY MOCKING:
        // For design-time operations (like creating migrations), runtime services
        // like IUserResolverService or EncryptableEntityInterceptor are not required.
        // We pass 'null!' to satisfy the compiler, relying on the fact that
        // OnModelCreating usually doesn't access these runtime dependencies.
        return new SqlServerDbContext(optionsBuilder.Options, null!, null!);
    }
}
