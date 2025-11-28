using System;
using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Application.Features.IdentityProviders.Dtos;

/// <summary>
/// Represents a Data Transfer Object for an Identity Provider (IdP) configuration.
/// </summary>
/// <remarks>
/// This DTO provides a client-friendly representation of an IdP. It intentionally omits
/// sensitive information like the client secret. It is used when listing or retrieving
/// IdP configurations via the API.
/// </remarks>
public class IdentityProviderDto
{
    /// <summary>Gets or sets the unique identifier of the IdP configuration.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the unique technical name of the IdP.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the user-friendly display name.</summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>Gets or sets the federation protocol (OIDC or SAML).</summary>
    public FederationProtocol Protocol { get; set; }

    /// <summary>Gets or sets a value indicating whether the IdP is currently enabled.</summary>
    public bool IsEnabled { get; set; }

    // Common properties

    /// <summary>Gets or sets the Client ID.</summary>
    public string ClientId { get; set; } = string.Empty;

    // OIDC Specific properties

    /// <summary>Gets or sets the OIDC authority URL.</summary>
    public string Authority { get; set; } = string.Empty;

    /// <summary>Gets or sets the OIDC scopes.</summary>
    public string Scopes { get; set; } = string.Empty;

    // SAML Specific properties

    /// <summary>Gets or sets the SAML metadata URL.</summary>
    public string MetadataUrl { get; set; } = string.Empty;

    /// <summary>Gets or sets the SAML Entity ID.</summary>
    public string EntityId { get; set; } = string.Empty;
}
