using System;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

using StorIA.Core.Application.Interfaces;

namespace StorIA.Infrastructure.Services
{
    /// <summary>
    /// Implements digital signature verification using JWT (JSON Web Tokens) as the carrier format.
    /// Used primarily to verify the authenticity of plugin packages in the Marketplace.
    /// </summary>
    public class JwtSigningService : ISigningService
    {
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Initializes a new instance of the <see cref="JwtSigningService"/>.
        /// </summary>
        /// <param name="configuration">The application configuration root.</param>
        public JwtSigningService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// Verifies that the provided data matches the hash embedded in the signature (JWT).
        /// </summary>
        /// <param name="data">The raw data (e.g., the plugin manifest JSON) to verify.</param>
        /// <param name="signature">The JWT string containing the signed hash.</param>
        /// <returns>True if the signature is valid and matches the data; otherwise, false.</returns>
        public Task<bool> VerifySignatureAsync(string data, string signature)
        {
            var secretKey = _configuration["PluginMarketplace:SigningKey"];
            if (string.IsNullOrEmpty(secretKey))
            {
                // FAIL-SECURE: If no key is configured, no signature can be trusted.
                // In a dev environment, this might be relaxed, but for production code, we fail.
                return Task.FromResult(false);
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

            var tokenHandler = new JwtSecurityTokenHandler();
            try
            {
                // 1. Validate the JWT structure and signature using the secret key.
                tokenHandler.ValidateToken(signature, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = key,
                    ValidateIssuer = false, // Issuer check skipped for simplicity in this version
                    ValidateAudience = false, // Audience check skipped
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                var jwtToken = (JwtSecurityToken)validatedToken;

                // 2. Extract the claimed hash from the token payload.
                var dataClaim = jwtToken.Claims.First(x => x.Type == "data_hash").Value;

                // 3. Re-compute the hash of the provided data and compare.
                using (var sha256 = System.Security.Cryptography.SHA256.Create())
                {
                    var hashedData = Convert.ToBase64String(sha256.ComputeHash(Encoding.UTF8.GetBytes(data)));

                    // Constant-time comparison is not strictly necessary here as we are comparing hashes,
                    // but it's good practice. However, standard string equality is used for simplicity.
                    return Task.FromResult(hashedData == dataClaim);
                }
            }
            catch
            {
                // Any validation failure (expired, invalid signature, malformed) returns false.
                return Task.FromResult(false);
            }
        }
    }
}
