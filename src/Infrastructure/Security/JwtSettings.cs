using System.ComponentModel.DataAnnotations;

namespace StorIA.Infrastructure.Security
{
    /// <summary>
    /// Configuration model for JSON Web Token (JWT) generation and validation.
    /// Mapped from the "JwtSettings" section in `appsettings.toml`.
    /// </summary>
    public class JwtSettings
    {
        /// <summary>
        /// The configuration section name used for binding.
        /// </summary>
        public const string SectionName = "JwtSettings";

        /// <summary>
        /// The "iss" (Issuer) claim value. Identifies the authority that issued the token.
        /// </summary>
        [Required(ErrorMessage = "JwtSettings:Issuer is required.")]
        public string Issuer { get; init; } = string.Empty;

        /// <summary>
        /// The "aud" (Audience) claim value. Identifies the intended recipients of the token.
        /// </summary>
        [Required(ErrorMessage = "JwtSettings:Audience is required.")]
        public string Audience { get; init; } = string.Empty;

        /// <summary>
        /// The symmetric key used for HMAC-SHA256 signing.
        /// Must be kept confidential and high-entropy.
        /// </summary>
        [Required(ErrorMessage = "JwtSettings:Secret is required.")]
        [MinLength(32, ErrorMessage = "JwtSettings:Secret must be at least 32 characters long.")]
        public string Secret { get; init; } = string.Empty;
    }
}
