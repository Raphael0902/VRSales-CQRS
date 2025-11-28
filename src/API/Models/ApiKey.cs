namespace StorIA.Api.Models
{
    /// <summary>
    /// Represents an API Key used for machine-to-machine authentication.
    /// </summary>
    public class ApiKey
    {
        /// <summary>
        /// Gets or sets the unique identifier of the API key.
        /// </summary>
        /// <value>The integer ID.</value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the actual key string.
        /// </summary>
        /// <value>The secret key value.</value>
        public required string Key { get; set; }

        /// <summary>
        /// Gets or sets a description or label for the key.
        /// </summary>
        /// <value>A user-friendly description (e.g., "Integration with System X").</value>
        public required string Description { get; set; }
    }
}
