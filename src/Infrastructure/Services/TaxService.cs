using System;
using System.Linq;
using System.Threading.Tasks;
using StorIA.Core.Application.Common.Interfaces;

namespace StorIA.Infrastructure.Services
{
    /// <summary>
    /// Implements progressive income tax calculation logic based on configurable tax brackets.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Algorithm:</b>
    /// The service retrieves tax brackets from the repository and applies a progressive calculation.
    /// Income is segmented into chunks corresponding to each bracket, and the specific rate is applied to each chunk.
    /// </para>
    /// </remarks>
    public class TaxService : ITaxService
    {
        private readonly ITaxConfigurationRepository _taxConfigurationRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="TaxService"/>.
        /// </summary>
        /// <param name="taxConfigurationRepository">Repository to access current tax rules.</param>
        public TaxService(ITaxConfigurationRepository taxConfigurationRepository)
        {
            _taxConfigurationRepository = taxConfigurationRepository;
        }

        /// <summary>
        /// Calculates the total income tax for a given gross pay amount.
        /// </summary>
        /// <param name="grossPay">The gross income amount.</param>
        /// <returns>The calculated tax amount.</returns>
        /// <performance>
        /// O(N log N) due to sorting tax brackets, where N is the number of brackets.
        /// Since N is typically very small (< 10), this is effectively O(1).
        /// </performance>
        public async Task<decimal> CalculateIncomeTaxAsync(decimal grossPay)
        {
            var taxBrackets = await _taxConfigurationRepository.GetTaxBracketsAsync();
            decimal totalTax = 0;

            // Ensure brackets are processed in ascending order of income threshold
            var orderedBrackets = taxBrackets.OrderBy(b => b.MinIncome);

            foreach (var bracket in orderedBrackets)
            {
                if (grossPay > bracket.MinIncome)
                {
                    // Calculate the portion of income that falls within this bracket
                    var taxableInBracket = Math.Min(grossPay, bracket.MaxIncome) - bracket.MinIncome;

                    if(taxableInBracket > 0)
                    {
                        totalTax += taxableInBracket * bracket.Rate;
                    }
                }
            }

            return totalTax;
        }
    }
}
