using System.Threading.Tasks;

namespace StorIA.Core.Application.Common.Interfaces
{
    /// <summary>
    /// Defines the contract for a service that calculates taxes based on configured rules.
    /// </summary>
    /// <remarks>
    /// This service encapsulates the business logic for tax calculations. It depends on abstractions
    /// like <see cref="ITaxConfigurationRepository"/> to fetch the necessary rules (e.g., tax brackets),
    /// allowing the calculation logic itself to be tested in isolation. This design separates the
    /// 'how' of calculation from the 'what' of the tax rules.
    /// </remarks>
    public interface ITaxService
    {
        /// <summary>
        /// Asynchronously calculates the total income tax for a given gross pay amount
        /// based on the configured progressive tax brackets.
        /// </summary>
        /// <param name="grossPay">
        /// The gross income amount for which to calculate the tax.
        /// Pre-condition: Must be a non-negative value.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains the
        /// calculated total tax amount as a <see cref="decimal"/>.
        /// </returns>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Thrown if <paramref name="grossPay"/> is a negative number.
        /// </exception>
        Task<decimal> CalculateIncomeTaxAsync(decimal grossPay);
    }
}
