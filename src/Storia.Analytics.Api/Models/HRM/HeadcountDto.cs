namespace StorIA.Analytics.Api.Models.HRM
{
    /// <summary>
    /// Represents the headcount snapshot for a specific department and location.
    /// </summary>
    /// <remarks>
    /// This DTO is used to transport aggregated headcount data, typically sourced from an HRM system or data warehouse.
    /// </remarks>
    public class HeadcountDto
    {
        /// <summary>
        /// Gets or sets the name of the department.
        /// </summary>
        /// <value>
        /// A string representing the department name. Can be null if the data is aggregated across all departments.
        /// </value>
        public string? Department { get; set; }

        /// <summary>
        /// Gets or sets the physical or logical location.
        /// </summary>
        /// <value>
        /// A string representing the location. Can be null if the data is aggregated across all locations.
        /// </value>
        public string? Location { get; set; }

        /// <summary>
        /// Gets or sets the total number of employees for the specified dimension.
        /// </summary>
        /// <value>
        /// A non-negative integer representing the headcount.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the date and time when this snapshot was taken.
        /// </summary>
        /// <value>
        /// The UTC timestamp of the snapshot.
        /// </value>
        public DateTime AsOfDate { get; set; }
    }
}
