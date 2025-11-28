using System.Collections.Generic;
using System.Threading.Tasks;

namespace StorIA.Core.Application.Common.Interfaces
{
    /// <summary>
    /// Represents a single bracket in a progressive tax system, defining a tax rate for a specific income range.
    /// </summary>
    /// <remarks>
    /// A collection of these objects defines a complete tax schedule. For example, a bracket might
    /// specify a 10% rate for income between $0 and $10,000.
    /// </remarks>
    public class TaxBracket
    {
        /// <summary>
        /// Gets or sets the minimum income level for this tax bracket (inclusive).
        /// </summary>
        /// <value>The lower bound of the income range.</value>
        public decimal MinIncome { get; set; }

        /// <summary>
        /// Gets or sets the maximum income level for this tax bracket (inclusive).
        /// A value of <see cref="decimal.MaxValue"/> can represent an unbounded upper range.
        /// </summary>
        /// <value>The upper bound of the income range.</value>
        public decimal MaxIncome { get; set; }

        /// <summary>
        /// Gets or sets the tax rate to be applied to income falling within this bracket.
        /// </summary>
        /// <value>The tax rate, expressed as a decimal (e.g., 0.10 for 10%).</value>
        public decimal Rate { get; set; }
    }

    /// <summary>
    /// Defines the contract for a repository responsible for retrieving tax configuration data.
    /// </summary>
    /// <remarks>
    // This interface abstracts the data source for tax calculation rules, such as tax brackets.
    /// Implementations could fetch this data from a database, a configuration file, or a remote
    /// tax compliance service. This decoupling allows the tax calculation logic to remain
    /// independent of how the tax rules are stored or managed.
    /// </remarks>
    public interface ITaxConfigurationRepository
    {
        /// <summary>
        /// Asynchronously retrieves the complete set of tax brackets for the current jurisdiction or system.
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains an
        /// <see cref="IEnumerable{T}"/> of <see cref="TaxBracket"/> objects, ordered by income level.
        /// The returned collection should not be null; it should be empty if no configuration is found.
        /// </returns>
        Task<IEnumerable<TaxBracket>> GetTaxBracketsAsync();
    }
}
