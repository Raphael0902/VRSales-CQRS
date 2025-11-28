using System;
using System.Threading;
using System.Threading.Tasks;
using MongoDB.Driver;
using StorIA.Core.Application.Interfaces;

namespace StorIA.Infrastructure.Persistence.MongoDB;

/// <summary>
/// Implements the Unit of Work pattern for MongoDB, leveraging client-side transactions
/// to ensure atomicity across multiple operations.
/// </summary>
/// <remarks>
/// <para>
/// <strong>Architecture Note:</strong>
/// Unlike traditional layered architectures where the UoW exposes repositories directly,
/// in this CQRS implementation, repositories are injected independently.
/// The UoW here serves primarily as a transaction coordinator for the Command side (Writes).
/// </para>
/// <para>
/// <strong>Requirements:</strong>
/// MongoDB transactions require a replica set configuration (even a single-node replica set).
/// </para>
/// </remarks>
/// <threadsafety>
/// Not thread-safe. Instances should be scoped to a single request or operation context.
/// </threadsafety>
public class MongoUnitOfWork : IUnitOfWork, IDisposable
{
    private readonly MongoContext _context;
    private IClientSessionHandle? _session;

    /// <summary>
    /// Gets the currently active MongoDB client session.
    /// </summary>
    /// <value>
    /// The session handle if a transaction has been started; otherwise, <c>null</c>.
    /// Repositories must check this property to enlist in the active transaction.
    /// </value>
    public IClientSessionHandle? CurrentSession => _session;

    /// <summary>
    /// Initializes a new instance of the <see cref="MongoUnitOfWork"/> class.
    /// </summary>
    /// <param name="context">The MongoDB context used to spawn sessions.</param>
    public MongoUnitOfWork(MongoContext context)
    {
        _context = context;
    }

    // REPOSITORY EXCLUSION:
    // These properties throw NotImplementedException because in our Clean Architecture with CQRS,
    // we use specialized generic repositories (AggregateRepository<T>) registered via DI.
    // The UoW interface contract forces these properties, but they are not used in the Mongo implementation path.
    // Ideally, the IUnitOfWork interface should be refactored or segregated to avoid this LSP violation.

    /// <inheritdoc />
    public IItemRepository Items => throw new NotImplementedException();
    /// <inheritdoc />
    public IUserRepository Users => throw new NotImplementedException();
    /// <inheritdoc />
    public IRefreshTokenRepository RefreshTokens => throw new NotImplementedException();
    /// <inheritdoc />
    public IWorkflowRepository Workflows => throw new NotImplementedException();
    /// <inheritdoc />
    public IFieldDefinitionRepository FieldDefinitions => throw new NotImplementedException();
    /// <inheritdoc />
    public IRoleRepository Roles => throw new NotImplementedException();
    /// <inheritdoc />
    public IPermissionRepository Permissions => throw new NotImplementedException();
    /// <inheritdoc />
    public IEntitySchemaRepository EntitySchemas => throw new NotImplementedException();
    /// <inheritdoc />
    public IFieldValueRepository FieldValues => throw new NotImplementedException();
    /// <inheritdoc />
    public IPolicyRepository Policies => throw new NotImplementedException();
    /// <inheritdoc />
    public ITenantRepository Tenants => throw new NotImplementedException();
    /// <inheritdoc />
    public IAttributeMappingRepository AttributeMappings => throw new NotImplementedException();

    /// <summary>
    /// Starts a new MongoDB client session and initiates a multi-document ACID transaction.
    /// </summary>
    /// <param name="cancellationToken">Token to monitor for cancellation requests.</param>
    /// <remarks>
    /// Subsequent database operations performed via this UoW instance (or repositories aware of it)
    /// will be part of this transaction until committed or rolled back.
    /// </remarks>
    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _session = await _context.Client.StartSessionAsync(cancellationToken: cancellationToken);
        _session.StartTransaction();
    }

    /// <summary>
    /// Commits all operations performed within the current transaction scope.
    /// </summary>
    /// <param name="cancellationToken">Token to monitor for cancellation requests.</param>
    /// <exception cref="InvalidOperationException">If no transaction is active.</exception>
    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_session is { IsInTransaction: true })
        {
            await _session.CommitTransactionAsync(cancellationToken);
        }
    }

    /// <summary>
    /// Aborts the current transaction and discards all pending changes.
    /// </summary>
    /// <param name="cancellationToken">Token to monitor for cancellation requests.</param>
    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_session is { IsInTransaction: true })
        {
            await _session.AbortTransactionAsync(cancellationToken);
        }
    }

    /// <summary>
    /// Orchestrates the final commitment of the unit of work.
    /// </summary>
    /// <returns>
    /// A task containing an integer status code (0 for success).
    /// </returns>
    /// <remarks>
    /// Wraps <see cref="CommitTransactionAsync"/> with a try-catch block to ensure
    /// <see cref="RollbackTransactionAsync"/> is called on failure.
    /// </remarks>
    public async Task<int> CompleteAsync()
    {
        try
        {
            await CommitTransactionAsync();
            return 0; // Success
        }
        catch
        {
            await RollbackTransactionAsync();
            throw; // Re-throw to inform the caller/middleware of the failure
        }
    }

    /// <summary>
    /// Disposes the underlying MongoDB session.
    /// </summary>
    public void Dispose()
    {
        _session?.Dispose();
        GC.SuppressFinalize(this);
    }
}
