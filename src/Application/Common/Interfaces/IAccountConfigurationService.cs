using System;
using System.Threading.Tasks;

namespace StorIA.Core.Application.Common.Interfaces
{
    /// <summary>
    /// Defines the contract for a service that provides account configuration and resolution.
    /// </summary>
    /// <remarks>
    /// This interface abstracts the logic for retrieving account-specific information, such as mapping
    /// a human-readable account name to its unique system identifier. Implementations might fetch this
    /// data from a database, a configuration file, or an external identity management service.
    /// This abstraction is essential for decoupling business logic from the underlying
    /// data source for account information.
    /// </remarks>
    public interface IAccountConfigurationService
    {
        /// <summary>
        /// Asynchronously retrieves the unique identifier for an account given its name.
        /// </summary>
        /// <param name="accountName">
        /// The unique, human-readable name of the account to resolve. The name is expected to be case-insensitive.
        /// </param>
        /// <returns>
        /// A <see cref="Task{TResult}"/> that represents the asynchronous operation.
        /// The task result contains the <see cref="Guid"/> of the account.
        /// </returns>
        /// <exception cref="StorIA.Core.Application.Common.Exceptions.NotFoundException">
        /// Thrown if no account with the specified <paramref name="accountName"/> can be found.
        /// </exception>
        Task<Guid> GetAccountIdForAsync(string accountName);
    }
}
