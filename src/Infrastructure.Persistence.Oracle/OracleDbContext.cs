using Microsoft.EntityFrameworkCore;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;

namespace StorIA.Infrastructure.Persistence.Oracle
{
    /// <summary>
    /// Represents the concrete Entity Framework Core database context for Oracle Database.
    /// </summary>
    /// <remarks>
    /// This class extends the abstract <see cref="AppDbContext"/> to provide a concrete implementation
    /// tailored for Oracle. It acts as the Unit of Work and the primary gateway for all database interactions.
    /// <para>
    /// Key responsibilities:
    /// <list type="bullet">
    /// <item><description>Configures the specific Oracle provider options.</description></item>
    /// <item><description>Inherits core behaviors (audit, encryption, multi-tenancy) from the base context.</description></item>
    /// <item><description>Serves as the target for Oracle-specific EF Core migrations.</description></item>
    /// </list>
    /// </para>
    /// </remarks>
    /// <threadsafety>
    /// <see cref="DbContext"/> is not thread-safe. A new instance must be created for each unit of work (scope).
    /// Concurrent access to the same instance will result in undefined behavior or exceptions.
    /// </threadsafety>
    /// <design>
    /// Follows the "Provider-Specific Context" pattern where the application logic depends on the
    /// abstract <see cref="AppDbContext"/>, but the DI container resolves this concrete class
    /// at runtime based on the "Oracle" provider configuration.
    /// </design>
    public class OracleDbContext : AppDbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OracleDbContext"/> class.
        /// </summary>
        /// <remarks>
        /// This constructor is invoked by the dependency injection container. It requires all dependencies
        /// needed by the base <see cref="AppDbContext"/> to function, particularly for security and tenancy.
        /// </remarks>
        /// <param name="options">
        /// The options for this context, typically configured to use the Oracle provider.
        /// Must not be null.
        /// </param>
        /// <param name="userResolverService">
        /// Service responsible for resolving the current user and tenant identity.
        /// Required for populating audit fields (`CreatedBy`, `LastModifiedBy`) and filtering tenant data.
        /// </param>
        /// <param name="encryptableEntityInterceptor">
        /// The interceptor responsible for transparently encrypting and decrypting entity properties
        /// marked with <c>[Encryptable]</c> during save and load operations.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Thrown if any of the dependencies are null. (Validation handled by base class or DI container).
        /// </exception>
        public OracleDbContext(
            DbContextOptions<OracleDbContext> options,
            IUserResolverService userResolverService,
            EncryptableEntityInterceptor encryptableEntityInterceptor)
            : base(options, userResolverService, encryptableEntityInterceptor)
        {
            // The base constructor handles the assignment of services.
            // No additional initialization logic is currently required for Oracle.
        }
    }
}
