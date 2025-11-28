using System;
using MediatR;

using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Application.Features.IdentityProviders.Commands;

/// <summary>
/// Represents a command to create a new external Identity Provider (IdP) configuration.
/// </summary>
/// <remarks>
/// This command encapsulates all the necessary information to configure a new federated
/// identity provider, supporting both OIDC and SAML protocols. The handler for this command
/// will create a new <see cref="Core.Domain.Entities.IdentityProvider"/> aggregate and persist it.
/// </remarks>
public class CreateIdentityProviderCommand : IRequest<Guid>
{
    /// <summary>Gets or sets the unique technical name for the provider.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the user-friendly display name for the provider.</summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>Gets or sets the federation protocol used by this provider (OIDC or SAML).</summary>
    public FederationProtocol Protocol { get; set; }

    /// <summary>Gets or sets a value indicating whether this provider is currently enabled.</summary>
    public bool IsEnabled { get; set; }

    // Common properties for both OIDC and SAML

    /// <summary>Gets or sets the Client ID provided by the IdP.</summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>Gets or sets the Client Secret provided by the IdP. This will be encrypted at rest.</summary>
    public string ClientSecret { get; set; } = string.Empty;

    // OIDC Specific properties

    /// <summary>Gets or sets the OIDC authority URL (e.g., "https://accounts.google.com").</summary>
    public string Authority { get; set; } = string.Empty;

    /// <summary>Gets or sets the space-separated list of OIDC scopes to request (e.g., "openid profile email").</summary>
    public string Scopes { get; set; } = string.Empty;

    // SAML Specific properties

    /// <summary>Gets or sets the URL to the IdP's SAML metadata document.</summary>
    public string MetadataUrl { get; set; } = string.Empty;

    /// <summary>Gets or sets the SAML Entity ID of the service provider (this application).</summary>
    public string EntityId { get; set; } = string.Empty;
}
