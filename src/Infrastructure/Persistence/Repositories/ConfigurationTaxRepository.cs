using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using StorIA.Core.Application.Common.Interfaces;
using StorIA.Infrastructure.Settings;

namespace StorIA.Infrastructure.Persistence.Repositories
{
    public class ConfigurationTaxRepository : ITaxConfigurationRepository
    {
        private readonly TaxSettings _taxSettings;

        public ConfigurationTaxRepository(IOptions<TaxSettings> taxSettings)
        {
            _taxSettings = taxSettings.Value;
        }

        public Task<IEnumerable<TaxBracket>> GetTaxBracketsAsync()
        {
            // The configuration provider populates this list from appsettings.toml.
            // This approach makes the tax system fully configurable without code changes.
            return Task.FromResult<IEnumerable<TaxBracket>>(_taxSettings.Brackets);
        }
    }
}
