using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;

using Swashbuckle.AspNetCore.SwaggerGen;

namespace StorIA.Api.Extensions
{
    /// <summary>
    /// Configures Swagger generation options to support API versioning.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This class implements <see cref="IConfigureOptions{SwaggerGenOptions}"/> to automatically generate
    /// a Swagger document for each discovered API version.
    /// </para>
    /// </remarks>
    public class ConfigureSwaggerOptions : IConfigureOptions<SwaggerGenOptions>
    {
        private readonly IApiVersionDescriptionProvider _provider;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigureSwaggerOptions"/> class.
        /// </summary>
        /// <param name="provider">The API version description provider.</param>
        public ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider) => _provider = provider;

        /// <summary>
        /// Configures the Swagger generation options.
        /// </summary>
        /// <param name="options">The options instance to configure.</param>
        public void Configure(SwaggerGenOptions options)
        {
            // VERSION DOCS:
            // Create a Swagger document for each discovered API version.
            foreach (var description in _provider.ApiVersionDescriptions)
            {
                options.SwaggerDoc(description.GroupName, new OpenApiInfo
                {
                    Title = $"StorIA-Lite API {description.ApiVersion}",
                    Version = description.ApiVersion.ToString(),
                    // Note: Additional metadata like Description, TermsOfService, Contact, License
                    // can be added here if needed.
                });
            }
        }
    }
}
