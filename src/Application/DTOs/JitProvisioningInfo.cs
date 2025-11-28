using System;
using System.Collections.Generic;

namespace StorIA.Core.Application.DTOs
{
    /// <summary>
    /// Represents a Data Transfer Object containing the necessary information for
    /// Just-In-Time (JIT) user provisioning following a federated login.
    /// </summary>
    /// <remarks>
    /// This DTO is used internally to pass data from the authentication callback handler
    /// to the dedicated JIT provisioning endpoint. It holds the claims received from the
    /// external Identity Provider (IdP) and the original URL the user was trying to access,
    /// allowing the user to be seamlessly redirected after their local account is created.
    /// </remarks>
    public class JitProvisioningInfo
    {
        /// <summary>Gets or sets the ID of the Identity Provider configuration used for this login.</summary>
        public Guid ProviderId { get; set; }

        /// <summary>Gets or sets the list of claims received from the external IdP.</summary>
        public List<System.Security.Claims.Claim> Claims { get; set; } = new();

        /// <summary>Gets or sets the URL to redirect the user to after provisioning is complete.</summary>
        public string RedirectUrl { get; set; } = string.Empty;
    }
}
