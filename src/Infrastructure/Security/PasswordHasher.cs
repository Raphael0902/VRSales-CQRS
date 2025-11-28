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
using StorIA.Core.Application.Interfaces;

namespace StorIA.Infrastructure.Security
{
    /// <summary>
    /// Provides password hashing capabilities using the industry-standard BCrypt algorithm.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Security:</b>
    /// BCrypt is an adaptive hashing function, meaning its work factor can be tuned.
    /// It automatically handles salting (128-bit random salt) to defend against rainbow table attacks.
    /// </para>
    /// <para>
    /// <b>Performance:</b>
    /// Intentionally slow (CPU-bound) to mitigate brute-force attacks.
    /// </para>
    /// </remarks>
    public class PasswordHasher : IPasswordHasher
    {
        /// <summary>
        /// Generates a salted hash for the provided password.
        /// </summary>
        /// <param name="password">The plain-text password.</param>
        /// <returns>A string containing the algorithm version, work factor, salt, and hash.</returns>
        public string HashPassword(string password)
        {
            // Default work factor is usually 10 or 11, which is sufficient for current hardware.
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        /// <summary>
        /// Verifies a password against a stored hash.
        /// </summary>
        /// <param name="storedHash">The hash retrieved from the database.</param>
        /// <param name="providedPassword">The plain-text password to verify.</param>
        /// <returns>True if the password matches the hash; otherwise, false.</returns>
        public bool VerifyPassword(string storedHash, string providedPassword)
        {
            if (string.IsNullOrEmpty(storedHash) || string.IsNullOrEmpty(providedPassword))
            {
                return false;
            }

            try
            {
                return BCrypt.Net.BCrypt.Verify(providedPassword, storedHash);
            }
            catch (BCrypt.Net.SaltParseException)
            {
                // Invalid salt format implies data corruption or tampering.
                return false;
            }
            catch (System.ArgumentException ex) when (ex.Message.Contains("Invalid salt"))
            {
                return false;
            }
        }
    }
}
