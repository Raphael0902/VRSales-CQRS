using StorIA.Core.Application.Features.IdentityProviders.Dtos;
using StorIA.Core.Domain.Entities.Aggregates;

namespace StorIA.Infrastructure.Handlers.IdentityProviders.Mappings;

/// <summary>
/// Static mapping class to convert Identity Provider domain entities to Data Transfer Objects (DTOs).
/// Used to decouple the domain model from the API response structure.
/// </summary>
public static class IdentityProviderMapping
{
    /// <summary>
    /// Maps an <see cref="IdentityProvider"/> entity to an <see cref="IdentityProviderDto"/>.
    /// </summary>
    /// <param name="provider">The source entity.</param>
    /// <returns>The mapped DTO, or null if the input is null.</returns>
    public static IdentityProviderDto? ToDto(IdentityProvider provider)
    {
        if (provider == null)
            return null;

        return new IdentityProviderDto
        {
            Id = provider.Id,
            Name = provider.Name,
            DisplayName = provider.DisplayName,
            Protocol = provider.Protocol,
            IsEnabled = provider.IsEnabled,

            // OIDC Fields
            ClientId = provider.ClientId,
            Authority = provider.Authority,
            Scopes = provider.Scopes,

            // SAML Fields
            MetadataUrl = provider.SamlMetadataUrl,
            EntityId = provider.SamlEntityId

            // Note: ClientSecret is intentionally excluded from the DTO for security reasons.
        };
    }
}
