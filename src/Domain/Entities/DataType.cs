namespace StorIA.Core.Domain.Entities
{
    /// <summary>
    /// Specifies the data type of a dynamic field.
    /// </summary>
    public enum DataType
    {
        /// <summary>
        /// Textual data.
        /// </summary>
        String,

        /// <summary>
        /// Numeric data (integer or floating point).
        /// </summary>
        Number,

        /// <summary>
        /// Logical true/false.
        /// </summary>
        Boolean,

        /// <summary>
        /// Date and time.
        /// </summary>
        DateTime,

        /// <summary>
        /// A complex nested object.
        /// </summary>
        Object,

        /// <summary>
        /// A list of values.
        /// </summary>
        Array
    }
}
