using System.Collections.Generic;
using StorIA.Core.Application.Common.Interfaces;

namespace StorIA.Infrastructure.Settings
{
    /// <summary>
    /// Configuration object representing tax calculation rules.
    /// Bound from the "TaxSettings" section in appsettings.toml.
    /// </summary>
    public class TaxSettings
    {
        /// <summary>
        /// A collection of tax brackets used for progressive tax calculation.
        /// </summary>
        public List<TaxBracket> Brackets { get; set; } = new List<TaxBracket>();
    }
}
