/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 * Original File Author: Pedro Henrique (phkaiser13)
 *
 * License:
 *   Licensed under the Apache License, Version 2.0 (the "License");
 *   you may not use this file except in compliance with the License.
 *   You may obtain a copy of the License at:
 *       http://www.apache.org/licenses/LICENSE-2.0
 *   This software is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS
 *   OF ANY KIND, either express or implied. See the License for the specific language 
 *   governing permissions and limitations under the License.
 *
 * Distribution & Contribution:
 *   This project is open-source and contributions are welcome. Please visit 
 *   https://github.com/phkaiser13/Storia-LITE for documentation, issue tracking, and contribution guidelines.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;

using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Security
{
    /// <summary>
    /// Responsible for minting access tokens for authenticated users.
    /// Encapsulates the logic for claim construction and cryptographic signing.
    /// </summary>
    public class JwtTokenGenerator : IJwtTokenGenerator
    {
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Initializes a new instance of the <see cref="JwtTokenGenerator"/>.
        /// </summary>
        /// <param name="configuration">Source for JWT settings (Secret, Issuer, Expiry).</param>
        public JwtTokenGenerator(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// Creates a signed JWT for the specified user.
        /// </summary>
        /// <param name="user">The user entity containing identity and role information.</param>
        /// <returns>
        /// A tuple containing:
        /// <list type="bullet">
        /// <item><b>Token:</b> The Base64Url-encoded JWT string.</item>
        /// <item><b>ExpiryDate:</b> The absolute UTC timestamp when the token expires.</item>
        /// </list>
        /// </returns>
        /// <exception cref="ArgumentNullException">Thrown if critical configuration is missing.</exception>
        public (string Token, DateTime ExpiryDate) GenerateToken(User user)
        {
            // 1. Define standard claims
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Name, user.FullName),
                new Claim("tenantId", user.TenantId.ToString()),
            };

            // 2. Flatten Roles & Permissions into claims
            // Using a HashSet to ensure uniqueness (deduplication)
            var permissions = user.Roles
                .SelectMany(r => r.Permissions)
                .Select(rp => rp.Permission.Name)
                .ToHashSet();

            // Apply specific user overrides (Granular permissions)
            foreach (var customPermission in user.CustomPermissions)
            {
                if (customPermission.IsGranted)
                {
                    permissions.Add(customPermission.Permission.Name);
                }
                else
                {
                    permissions.Remove(customPermission.Permission.Name);
                }
            }

            // Add permission claims (Array style)
            claims.AddRange(permissions.Select(p => new Claim("permission", p)));

            // 3. Signing Key
            var secretKey = _configuration["JwtSettings:Secret"];
            ArgumentNullException.ThrowIfNull(secretKey, "JwtSettings:Secret");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 4. Expiration
            var expiryInMinutesString = _configuration["JwtSettings:ExpiryInMinutes"];
            ArgumentNullException.ThrowIfNull(expiryInMinutesString, "JwtSettings:ExpiryInMinutes");
            var expiryInMinutes = double.Parse(expiryInMinutesString);
            var expiryDate = DateTime.UtcNow.AddMinutes(expiryInMinutes);

            // 5. Construct Token
            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: expiryDate,
                signingCredentials: creds
            );

            // 6. Serialize
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenString = tokenHandler.WriteToken(token);

            return (tokenString, expiryDate);
        }
    }
}
