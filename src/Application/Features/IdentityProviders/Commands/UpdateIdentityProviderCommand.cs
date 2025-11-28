using System;
using MediatR;

using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Application.Features.IdentityProviders.Commands;

/// <summary>
/// Represents a command to update an existing external Identity Provider (IdP) configuration.
/// </summary>
/// <remarks>
/// This command allows for the modification of an existing IdP's settings. The handler
/// will find the provider by its ID and apply the updated values. Note that the protocol
/// and technical name are typically immutable and are not included in this command.
/// </remarks>
public class UpdateIdentityProviderCommand : IRequest
{
    /// <summary>Gets or sets the unique identifier of the IdP configuration to update.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the user-friendly display name for the provider.</summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether this provider is currently enabled.</summary>
    public bool IsEnabled { get; set; }

    // Common properties for both OIDC and SAML

    /// <summary>Gets or sets the Client ID provided by the IdP.</summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the Client Secret provided by the IdP.
    /// If a new value is provided, it will be encrypted and will replace the old one.
    /// </summary>
    public string ClientSecret { get; set; } = string.Empty;

    // OIDC Specific properties

    /// <summary>Gets or sets the OIDC authority URL.</summary>
    public string Authority { get; set; } = string.Empty;

    /// <summary>Gets or sets the space-separated list of OIDC scopes to request.</summary>
    public string Scopes { get; set; } = string.Empty;

    // SAML Specific properties

    /// <summary>Gets or sets the URL to the IdP's SAML metadata document.</summary>
    public string MetadataUrl { get; set; } = string.Empty;

    /// <summary>Gets or sets the SAML Entity ID of the service provider (this application).</summary>
    public string EntityId { get; set; } = string.Empty;
}
