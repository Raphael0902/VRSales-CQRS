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
using System.Security.Cryptography;

using Microsoft.Extensions.Configuration;

using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Services
{
    /// <summary>
    /// Provides services for user authentication, including login and token refreshing.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly IConfiguration _configuration;

        public AuthService(
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            IJwtTokenGenerator jwtTokenGenerator,
            IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
            _configuration = configuration;
        }

        /// <summary>
        /// Authenticates a user by email and password.
        /// </summary>
        public async Task<AuthResultDto?> LoginAsync(string email, string password)
        {
            // Retrieve the user with all their permission data loaded. This is CRITICAL.
            var user = await _unitOfWork.Users.GetByEmailWithPermissionsAsync(email);

            if (user == null || !user.IsActive) return null;

            if (!_passwordHasher.VerifyPassword(user.PasswordHash, password)) return null;

            var (jwt, expiryDate) = _jwtTokenGenerator.GenerateToken(user);
            var refreshToken = GenerateRefreshToken(user.Id);
            await _unitOfWork.RefreshTokens.AddAsync(refreshToken);
            await _unitOfWork.CompleteAsync();

            return new AuthResultDto
            {
                Token = jwt,
                ExpiryDate = expiryDate,
                RefreshToken = refreshToken.Token,
                UserId = user.Id,
                FullName = user.FullName
            };
        }

        /// <summary>
        /// Refreshes an authentication session using a valid refresh token.
        /// </summary>
        public async Task<AuthResultDto?> RefreshTokenAsync(string token)
        {
            var storedToken = await _unitOfWork.RefreshTokens.GetByTokenAsync(token);
            if (storedToken == null || !storedToken.IsActive) return null;

            // It's critical to revoke the old token to prevent reuse.
            storedToken.Revoke();

            // We need the user with permissions to generate the new token correctly.
            var user = await _unitOfWork.Users.GetByEmailWithPermissionsAsync(storedToken.User.Email);
            if (user == null) return null; // Should not happen if token is valid, but a good safeguard.

            var (newJwt, newExpiryDate) = _jwtTokenGenerator.GenerateToken(user);
            var newRefreshToken = GenerateRefreshToken(user.Id);
            await _unitOfWork.RefreshTokens.AddAsync(newRefreshToken);
            await _unitOfWork.CompleteAsync();

            return new AuthResultDto
            {
                Token = newJwt,
                ExpiryDate = newExpiryDate,
                RefreshToken = newRefreshToken.Token,
                UserId = user.Id,
                FullName = user.FullName
            };
        }

        private RefreshToken GenerateRefreshToken(Guid userId)
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            var tokenString = Convert.ToBase64String(randomNumber);

            var expiryInDaysSetting = _configuration["JwtSettings:RefreshTokenExpiryInDays"];
            if (string.IsNullOrWhiteSpace(expiryInDaysSetting) ||
                !double.TryParse(expiryInDaysSetting, System.Globalization.CultureInfo.InvariantCulture, out var expiryInDays))
            {
                throw new InvalidOperationException("The configuration for 'JwtSettings:RefreshTokenExpiryInDays' is missing, empty, or not a valid number.");
            }

            var expiryDate = DateTime.UtcNow.AddDays(expiryInDays);

            return new RefreshToken(tokenString, userId, expiryDate);
        }

        public async Task<AuthResultDto> GenerateTokenForUserAsync(User user)
        {
            var (jwt, expiryDate) = _jwtTokenGenerator.GenerateToken(user);
            var refreshToken = GenerateRefreshToken(user.Id);
            await _unitOfWork.RefreshTokens.AddAsync(refreshToken);
            await _unitOfWork.CompleteAsync();

            return new AuthResultDto
            {
                Token = jwt,
                ExpiryDate = expiryDate,
                RefreshToken = refreshToken.Token,
                UserId = user.Id,
                FullName = user.FullName
            };
        }
    }
}
