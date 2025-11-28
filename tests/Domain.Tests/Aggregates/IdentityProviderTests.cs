using System;
using Xunit;
using FluentAssertions;
using StorIA.Core.Domain.Entities.Aggregates;
using StorIA.Core.Domain.Enums;

namespace StorIA.Core.Domain.Tests.Aggregates
{
    public class IdentityProviderTests
    {
        private readonly Guid _tenantId = Guid.NewGuid();

        [Fact]
        public void CreateOidcProvider_Should_Create_Provider_With_Oidc_Configuration()
        {
            // Arrange
            var name = "Google";
            var displayName = "Google";
            var authority = "https://accounts.google.com";
            var clientId = "google-client-id";
            var clientSecret = "google-client-secret";
            var scopes = "openid profile email";

            // Act
            var provider = IdentityProvider.CreateOidcProvider(_tenantId, name, displayName, authority, clientId, clientSecret, scopes);

            // Assert
            provider.TenantId.Should().Be(_tenantId);
            provider.Name.Should().Be(name);
            provider.DisplayName.Should().Be(displayName);
            provider.Protocol.Should().Be(FederationProtocol.OIDC);
            provider.Authority.Should().Be(authority);
            provider.ClientId.Should().Be(clientId);
            provider.ClientSecret.Should().Be(clientSecret);
            provider.Scopes.Should().Be(scopes);
            provider.IsEnabled.Should().BeTrue();
        }

        [Fact]
        public void CreateSamlProvider_Should_Create_Provider_With_Saml_Configuration()
        {
            // Arrange
            var name = "Okta";
            var displayName = "Okta";
            var metadataUrl = "https://okta.com/metadata";
            var entityId = "okta-entity-id";

            // Act
            var provider = IdentityProvider.CreateSamlProvider(_tenantId, name, displayName, metadataUrl, entityId, "client-id", "client-secret");

            // Assert
            provider.Protocol.Should().Be(FederationProtocol.SAML);
            provider.SamlMetadataUrl.Should().Be(metadataUrl);
            provider.SamlEntityId.Should().Be(entityId);
        }

        [Fact]
        public void UpdateOidcConfiguration_Should_Update_Oidc_Properties()
        {
            // Arrange
            var provider = IdentityProvider.CreateOidcProvider(_tenantId, "old", "old", "old", "old", "old", "old", false);
            var newDisplayName = "New Google";
            var newAuthority = "https://new.google.com";
            var newClientId = "new-id";
            var newClientSecret = "new-secret";
            var newScopes = "openid email";

            // Act
            provider.UpdateOidcConfiguration(newDisplayName, newAuthority, newClientId, newClientSecret, newScopes, true);

            // Assert
            provider.DisplayName.Should().Be(newDisplayName);
            provider.Authority.Should().Be(newAuthority);
            provider.ClientId.Should().Be(newClientId);
            provider.ClientSecret.Should().Be(newClientSecret);
            provider.Scopes.Should().Be(newScopes);
            provider.IsEnabled.Should().BeTrue();
        }

        [Fact]
        public void UpdateSamlConfiguration_Should_Update_Saml_Properties()
        {
            // Arrange
            var provider = IdentityProvider.CreateSamlProvider(_tenantId, "old", "old", "old", "old", "old", "old", false);
            var newDisplayName = "New Okta";
            var newMetadataUrl = "https://new.okta.com";
            var newEntityId = "new-entity-id";

            // Act
            provider.UpdateSamlConfiguration(newDisplayName, newMetadataUrl, newEntityId, "new-client-id", "new-client-secret", true);

            // Assert
            provider.DisplayName.Should().Be(newDisplayName);
            provider.SamlMetadataUrl.Should().Be(newMetadataUrl);
            provider.SamlEntityId.Should().Be(newEntityId);
            provider.IsEnabled.Should().BeTrue();
        }
    }
}
