using System;

namespace StorIA.Infrastructure.Settings
{
    /// <summary>
    /// Holds configuration for default General Ledger accounts used by the system.
    /// These GUIDs map to the Chart of Accounts.
    /// </summary>
    public class AccountSettings
    {
        /// <summary>
        /// The account ID for salary expenses.
        /// </summary>
        public Guid SalaryExpense { get; set; }

        /// <summary>
        /// The account ID for the main cash asset.
        /// </summary>
        public Guid CashAsset { get; set; }

        /// <summary>
        /// The account ID for taxes payable liability.
        /// </summary>
        public Guid TaxesPayable { get; set; }
    }
}
