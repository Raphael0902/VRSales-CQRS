using StorIA.Core.Domain.Attributes;
using StorIA.Core.Domain.Enums;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Snapshots;

namespace StorIA.Core.Domain.Entities.Aggregates;

/// <summary>
/// Represents a configuration for an external Identity Provider (IdP).
/// </summary>
/// <remarks>
/// Aggregate Root for managing SSO settings per tenant (OIDC or SAML).
/// </remarks>
public class IdentityProvider : AggregateRoot
{
    /// <summary>
    /// Identifier of the tenant.
    /// </summary>
    public Guid TenantId { get; private set; }

    /// <summary>
    /// Internal name of the provider configuration.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Display name shown to users on login.
    /// </summary>
    public string DisplayName { get; private set; }

    /// <summary>
    /// Protocol used (OIDC/SAML).
    /// </summary>
    public FederationProtocol Protocol { get; private set; }

    /// <summary>
    /// Indicates if the provider is active.
    /// </summary>
    public bool IsEnabled { get; private set; }

    // Common
    /// <summary>
    /// Authority URL (OIDC) or Issuer ID.
    /// </summary>
    public string Authority { get; private set; }

    /// <summary>
    /// Client ID or App ID.
    /// </summary>
    public string ClientId { get; private set; }

    /// <summary>
    /// Client Secret or App Secret.
    /// </summary>
    /// <remarks>
    /// Encrypted at rest with "DP-Level-3" classification.
    /// </remarks>
    [Encryptable("DP-Level-3")]
    public string ClientSecret { get; private set; }

    // OIDC Specific
    /// <summary>
    /// Space-separated list of requested scopes (OIDC).
    /// </summary>
    public string Scopes { get; private set; }

    // SAML Specific
    /// <summary>
    /// URL to the IdP metadata XML (SAML).
    /// </summary>
    public string SamlMetadataUrl { get; private set; }

    /// <summary>
    /// Entity ID of the IdP (SAML).
    /// </summary>
    public string SamlEntityId { get; private set; }

    private IdentityProvider()
    {
        Name = string.Empty;
        DisplayName = string.Empty;
        Authority = string.Empty;
        ClientId = string.Empty;
        ClientSecret = string.Empty;
        Scopes = string.Empty;
        SamlMetadataUrl = string.Empty;
        SamlEntityId = string.Empty;
    }

    /// <summary>
    /// Creates an OIDC provider configuration.
    /// </summary>
    public static IdentityProvider CreateOidcProvider(Guid tenantId, string name, string displayName, string authority, string clientId, string clientSecret, string scopes, bool isEnabled = true)
    {
        var provider = new IdentityProvider
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Name = name,
            DisplayName = displayName,
            Protocol = FederationProtocol.OIDC,
            Authority = authority,
            ClientId = clientId,
            ClientSecret = clientSecret,
            Scopes = scopes,
            IsEnabled = isEnabled
        };
        return provider;
    }

    /// <summary>
    /// Creates a SAML provider configuration.
    /// </summary>
    public static IdentityProvider CreateSamlProvider(Guid tenantId, string name, string displayName, string samlMetadataUrl, string samlEntityId, string clientId, string clientSecret, bool isEnabled = true)
    {
        var provider = new IdentityProvider
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Name = name,
            DisplayName = displayName,
            Protocol = FederationProtocol.SAML,
            SamlMetadataUrl = samlMetadataUrl,
            SamlEntityId = samlEntityId,
            ClientId = clientId,
            ClientSecret = clientSecret,
            IsEnabled = isEnabled
        };
        return provider;
    }

    /// <summary>
    /// Updates OIDC settings.
    /// </summary>
    public void UpdateOidcConfiguration(string displayName, string authority, string clientId, string clientSecret, string scopes, bool isEnabled)
    {
        DisplayName = displayName;
        Authority = authority;
        ClientId = clientId;
        ClientSecret = clientSecret;
        Scopes = scopes;
        IsEnabled = isEnabled;
    }

    /// <summary>
    /// Updates SAML settings.
    /// </summary>
    public void UpdateSamlConfiguration(string displayName, string samlMetadataUrl, string samlEntityId, string clientId, string clientSecret, bool isEnabled)
    {
        DisplayName = displayName;
        SamlMetadataUrl = samlMetadataUrl;
        SamlEntityId = samlEntityId;
        ClientId = clientId;
        ClientSecret = clientSecret;
        IsEnabled = isEnabled;
    }

    /// <inheritdoc />
    protected override void When(IDomainEvent @event)
    {
        // This aggregate does not use event sourcing, so this method is empty.
    }

    /// <inheritdoc />
    public override Snapshot? CreateSnapshot()
    {
        // This aggregate does not use snapshots, so this method is empty.
        return null;
    }

    /// <inheritdoc />
    public override void RestoreFromSnapshot(Snapshot? snapshot)
    {
        // This aggregate does not use snapshots, so this method is empty.
    }
}
