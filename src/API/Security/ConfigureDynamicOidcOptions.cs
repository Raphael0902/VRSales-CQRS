using System;

using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Common.Services;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Enums;
using StorIA.Core.Domain.Interfaces;

using IUnitOfWork = StorIA.Core.Domain.Interfaces.IUnitOfWork;

namespace StorIA.Api.Security
{
    /// <summary>
    /// Configures dynamic OpenID Connect (OIDC) authentication options per request/scheme.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This class enables multi-tenancy for OIDC authentication by loading Identity Provider (IdP) settings
    /// from the database at runtime based on the scheme name (e.g., "oidc-{providerId}").
    /// </para>
    /// <para>
    /// It handles the secure decryption of the <c>ClientSecret</c> using the <see cref="ICryptoService"/>
    /// before passing it to the OIDC middleware.
    /// </para>
    /// </remarks>
    public class ConfigureDynamicOidcOptions : IConfigureNamedOptions<OpenIdConnectOptions>
    {
        private readonly IServiceProvider _serviceProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigureDynamicOidcOptions"/> class.
        /// </summary>
        /// <param name="serviceProvider">The service provider to resolve scoped services.</param>
        public ConfigureDynamicOidcOptions(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        /// <summary>
        /// Configures the OIDC options for a specific named scheme.
        /// </summary>
        /// <param name="name">The name of the authentication scheme being configured.</param>
        /// <param name="options">The options instance to configure.</param>
        public void Configure(string? name, OpenIdConnectOptions options)
        {
            // FILTER: Only process schemes that match our naming convention "oidc-<provider_id>".
            if (string.IsNullOrWhiteSpace(name) || !name.StartsWith("oidc-"))
            {
                return;
            }

            using (var scope = _serviceProvider.CreateScope())
            {
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                var cryptoService = scope.ServiceProvider.GetRequiredService<ICryptoService>();
                var principalResolver = scope.ServiceProvider.GetRequiredService<IStoriaPrincipalResolver>();

                var providerId = ParseSchemeName(name);

                // SYNC-OVER-ASYNC:
                // Necessary because the configuration interface is synchronous.
                // We block the thread to fetch the provider configuration from the database.
                var idpConfig = unitOfWork.IdentityProviders.GetByIdAsync(providerId).GetAwaiter().GetResult();

                if (idpConfig != null && idpConfig.Protocol == FederationProtocol.OIDC)
                {
                    options.Authority = idpConfig.Authority;
                    options.ClientId = idpConfig.ClientId;

                    // SECRET DECRYPTION:
                    // The client secret is stored encrypted in the database. We must decrypt it on the fly.
                    if (!string.IsNullOrWhiteSpace(idpConfig.ClientSecret))
                    {
                        var encryptedData = System.Text.Json.JsonSerializer.Deserialize<StorIA.Core.Domain.Entities.EncryptedData>(idpConfig.ClientSecret);
                        if (encryptedData != null)
                        {
                            // RESOLVE CONTEXT:
                            // The crypto service requires the current principal for ABAC checks (though during startup/config
                            // the principal might be system-scoped or empty depending on when this runs).
                            var principal = principalResolver.GetCurrentPrincipal();
                            options.ClientSecret = cryptoService.DecryptAsync(principal, encryptedData).GetAwaiter().GetResult();
                        }
                    }

                    options.ResponseType = "code"; // Authorization Code Flow
                    options.SaveTokens = true;     // Persist tokens in the cookie
                }
            }
        }

        /// <summary>
        /// Configures the default OIDC options. Not used in this dynamic setup.
        /// </summary>
        /// <param name="options">The options instance.</param>
        public void Configure(OpenIdConnectOptions options) => Configure(Options.DefaultName, options);

        /// <summary>
        /// Parses the provider ID from the scheme name.
        /// </summary>
        /// <param name="name">The scheme name (e.g., "oidc-GUID").</param>
        /// <returns>The parsed Guid.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the format is invalid.</exception>
        private Guid ParseSchemeName(string name)
        {
            var parts = name.Split('-');
            if (parts.Length == 2 && Guid.TryParse(parts[1], out var id))
            {
                return id;
            }
            throw new InvalidOperationException("Invalid OIDC scheme name format. Expected 'oidc-<provider_id>'.");
        }
    }
}
