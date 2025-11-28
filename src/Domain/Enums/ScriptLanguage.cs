namespace StorIA.Core.Domain.Enums
{
    /// <summary>
    /// Supported programming languages for the scripting engine.
    /// </summary>
    public enum ScriptLanguage
    {
        /// <summary>
        /// JavaScript (ECMAScript 5.1 compliant), executed via Jint.
        /// </summary>
        JavaScript,

        /// <summary>
        /// Python (2.7 compatible), executed via IronPython.
        /// </summary>
        Python
    }
}
