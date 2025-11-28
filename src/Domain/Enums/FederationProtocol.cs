namespace StorIA.Core.Domain.Enums;

/// <summary>
/// Specifies the protocol used for federated identity authentication.
/// </summary>
public enum FederationProtocol
{
    /// <summary>
    /// OpenID Connect (OAuth 2.0 based).
    /// </summary>
    OIDC = 0,

    /// <summary>
    /// Security Assertion Markup Language 2.0.
    /// </summary>
    SAML = 1
}
