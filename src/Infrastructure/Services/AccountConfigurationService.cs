using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using StorIA.Core.Application.Common.Interfaces;
using StorIA.Infrastructure.Settings;

namespace StorIA.Infrastructure.Services
{
    /// <summary>
    /// Service responsible for resolving the appropriate General Ledger (GL) account IDs
    /// based on symbolic names configured in the application settings.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This abstraction decouples business logic from specific Chart of Accounts (CoA) IDs.
    /// The application code references logical accounts (e.g., "SalaryExpense"), and this service
    /// maps them to the actual <see cref="Guid"/> stored in the configuration.
    /// </para>
    /// </remarks>
    public class AccountConfigurationService : IAccountConfigurationService
    {
        private readonly AccountSettings _accountSettings;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountConfigurationService"/>.
        /// </summary>
        /// <param name="accountSettings">Configuration options containing the Chart of Accounts mapping.</param>
        public AccountConfigurationService(IOptions<AccountSettings> accountSettings)
        {
            _accountSettings = accountSettings.Value;
        }

        /// <summary>
        /// Resolves the <see cref="Guid"/> for a given symbolic account name.
        /// </summary>
        /// <param name="accountName">The symbolic name of the account (e.g., "SalaryExpense").</param>
        /// <returns>The unique identifier of the GL account.</returns>
        /// <exception cref="KeyNotFoundException">
        /// Thrown if the provided <paramref name="accountName"/> is not a known logical account key.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the account ID is configured as <see cref="Guid.Empty"/>.
        /// </exception>
        public Task<Guid> GetAccountIdForAsync(string accountName)
        {
            var accountId = accountName switch
            {
                "SalaryExpense" => _accountSettings.SalaryExpense,
                "CashAsset" => _accountSettings.CashAsset,
                "TaxesPayable" => _accountSettings.TaxesPayable,
                _ => throw new KeyNotFoundException($"The account name '{accountName}' is not configured in AccountSettings.")
            };

            // INVARIANT: Account IDs must be valid (non-empty) GUIDs.
            if (accountId == Guid.Empty)
            {
                throw new InvalidOperationException($"The GUID for account '{accountName}' is not configured in appsettings.toml.");
            }

            return Task.FromResult(accountId);
        }
    }
}
