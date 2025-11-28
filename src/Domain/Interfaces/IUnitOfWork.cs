using System.Threading.Tasks;

using StorIA.Core.Domain.Interfaces.Repositories;

namespace StorIA.Core.Domain.Interfaces;

/// <summary>
/// Defines the Unit of Work pattern interface, coordinating the writing of changes to the database.
/// </summary>
/// <remarks>
/// This interface ensures that all repository operations within a business transaction are treated as a single atomic unit.
/// </remarks>
public interface IUnitOfWork
{
    /// <summary>
    /// Gets the repository for managing <see cref="StorIA.Core.Domain.Entities.Aggregates.IdentityProvider"/> entities.
    /// </summary>
    IIdentityProviderRepository IdentityProviders { get; }

    /// <summary>
    /// Commits all changes made in this unit of work to the underlying data store.
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous save operation.
    /// The task result contains the number of state entries written to the database.
    /// </returns>
    /// <exception cref="System.Exception">
    /// Thrown when the commit fails due to database errors or concurrency conflicts.
    /// </exception>
    Task<int> CommitAsync();
}
