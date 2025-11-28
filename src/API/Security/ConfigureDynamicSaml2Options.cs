using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using StorIA.Core.Domain.Enums;
using StorIA.Core.Domain.Interfaces;

using Sustainsys.Saml2;
using Sustainsys.Saml2.AspNetCore2;
using Sustainsys.Saml2.Metadata;

using IUnitOfWork = StorIA.Core.Domain.Interfaces.IUnitOfWork;

namespace StorIA.Api.Security;

/// <summary>
/// Configures dynamic SAML2 authentication options per request/scheme.
/// </summary>
/// <remarks>
/// <para>
/// This class enables multi-tenancy for SAML authentication by loading Identity Provider (IdP) settings
/// from the database at runtime based on the scheme name (e.g., "saml-{providerId}").
/// </para>
/// <para>
/// It orchestrates the Just-in-Time (JIT) provisioning flow by intercepting the successful authentication
/// result and injecting a special claim to trigger downstream user creation logic.
/// </para>
/// </remarks>
public class ConfigureDynamicSaml2Options : IConfigureNamedOptions<Saml2Options>
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConfigureDynamicSaml2Options"/> class.
    /// </summary>
    /// <param name="serviceProvider">The service provider to resolve scoped services.</param>
    /// <param name="configuration">The application configuration.</param>
    public ConfigureDynamicSaml2Options(IServiceProvider serviceProvider, IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _configuration = configuration;
    }

    /// <summary>
    /// Configures the SAML2 options for a specific named scheme.
    /// </summary>
    /// <param name="name">The name of the authentication scheme being configured.</param>
    /// <param name="options">The options instance to configure.</param>
    public void Configure(string? name, Saml2Options options)
    {
        // FILTER: Only process schemes that match our naming convention "saml-<provider_id>".
        if (string.IsNullOrWhiteSpace(name) || !name.StartsWith("saml-"))
        {
            return;
        }

        // SCOPE CREATION:
        // Options configuration is a singleton/transient context, but we need to access scoped database services.
        using var scope = _serviceProvider.CreateScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var jitProvisioningService = scope.ServiceProvider.GetRequiredService<StorIA.Core.Application.Interfaces.IJitProvisioningService>();

        var providerId = ParseSchemeName(name);

        // SYNC-OVER-ASYNC:
        // We are forced to block here because IConfigureNamedOptions.Configure is synchronous.
        // This is a known limitation when bridging async data access with synchronous framework configuration points.
        var idpConfig = unitOfWork.IdentityProviders.GetByIdAsync(providerId).GetAwaiter().GetResult();

        // VALIDATION: Ensure the provider exists, is enabled, and uses the SAML protocol.
        if (idpConfig == null || idpConfig.Protocol != FederationProtocol.SAML || !idpConfig.IsEnabled)
        {
            return;
        }

        var baseUrl = _configuration.GetValue<string>("ApplicationSettings:BaseUrl")
                      ?? throw new InvalidOperationException("ApplicationSettings:BaseUrl is not configured.");

        // SP CONFIGURATION:
        // Configure the Service Provider (this application) to point to our ACS endpoint.
        // The EntityId must match what is registered in the external IdP.
        var acsUrl = new Uri($"{baseUrl}/api/saml/acs");
        options.SPOptions.EntityId = new EntityId(acsUrl.ToString());
        options.SPOptions.ReturnUrl = acsUrl;

        // IDP CONFIGURATION:
        // Register the external Identity Provider using metadata URL or manual configuration.
        var idp = new Sustainsys.Saml2.IdentityProvider(
            new EntityId(idpConfig.SamlEntityId), options.SPOptions)
        {
            LoadMetadata = true,
            MetadataLocation = idpConfig.SamlMetadataUrl
        };
        options.IdentityProviders.Add(idp);

        // CALLBACK INTERCEPTION:
        // This notification is triggered after the SAML assertion is successfully validated.
        // We attach a temporary claim to signal that JIT provisioning is required.
        options.Notifications.AcsCommandResultCreated = (result, state) =>
        {
            if (result.Principal.Identity is System.Security.Claims.ClaimsIdentity identity)
            {
                // SIGNAL:
                // "storia:action" = "provision_jit" tells the frontend/API that this user is authenticated
                // externally but needs a local User entity to be created/updated.
                identity.AddClaim(new System.Security.Claims.Claim("storia:action", "provision_jit"));
                identity.AddClaim(new System.Security.Claims.Claim("storia:idp_id", idpConfig.Id.ToString()));
            }
        };
    }

    /// <summary>
    /// Configures the default SAML2 options. Not used in this dynamic setup.
    /// </summary>
    /// <param name="options">The options instance.</param>
    public void Configure(Saml2Options options) => Configure(Options.DefaultName, options);

    /// <summary>
    /// Parses the provider ID from the scheme name.
    /// </summary>
    /// <param name="name">The scheme name (e.g., "saml-GUID").</param>
    /// <returns>The parsed Guid.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the format is invalid.</exception>
    private Guid ParseSchemeName(string name)
    {
        var parts = name.Split('-');
        if (parts.Length == 2 && Guid.TryParse(parts[1], out var id))
        {
            return id;
        }
        throw new InvalidOperationException("Invalid SAML scheme name format. Expected 'saml-<provider_id>'.");
    }
}
