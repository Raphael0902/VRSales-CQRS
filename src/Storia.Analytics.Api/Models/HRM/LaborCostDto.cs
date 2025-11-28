namespace StorIA.Analytics.Api.Models.HRM
{
    /// <summary>
    /// Represents the aggregated labor cost metrics for a specific cost center and period.
    /// </summary>
    public class LaborCostDto
    {
        /// <summary>
        /// Gets or sets the cost center identifier or name.
        /// </summary>
        /// <value>
        /// The cost center string. Nullable if aggregation is performed across cost centers.
        /// </value>
        public string? CostCenter { get; set; }

        /// <summary>
        /// Gets or sets the fiscal or calendar period for the cost data.
        /// </summary>
        /// <value>
        /// A string representing the period (e.g., "2023-Q1", "2023-10").
        /// </value>
        public string? Period { get; set; }

        /// <summary>
        /// Gets or sets the total gross pay amount.
        /// </summary>
        /// <value>
        /// The sum of all gross payments before deductions.
        /// </value>
        public decimal TotalGrossPay { get; set; }

        /// <summary>
        /// Gets or sets the total net pay amount distributed to employees.
        /// </summary>
        /// <value>
        /// The sum of all net payments after taxes and deductions.
        /// </value>
        public decimal TotalNetPay { get; set; }

        /// <summary>
        /// Gets or sets the total tax amount withheld.
        /// </summary>
        /// <value>
        /// The sum of all tax withholdings.
        /// </value>
        public decimal TotalTaxes { get; set; }

        /// <summary>
        /// Gets or sets the total cost of benefits provided.
        /// </summary>
        /// <value>
        /// The monetary value of benefits (insurance, retirement, etc.).
        /// </value>
        public decimal TotalBenefits { get; set; }
    }
}
