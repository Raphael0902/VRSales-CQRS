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
namespace StorIA.Core.Application.Interfaces
{
    /// <summary>
    /// Defines the contract for a password hashing service.
    /// It abstracts the specific hashing algorithm, allowing it to be
    /// easily replaced or updated in the future.
    /// </summary>
    public interface IPasswordHasher
    {
        /// <summary>
        /// Creates a hash from a plain text password.
        /// </summary>
        /// <param name="password">The plain text password to be hashed.</param>
        /// <returns>A string representing the secure hash of the password.</returns>
        string HashPassword(string password);

        /// <summary>
        /// Verifies if a plain text password matches a stored hash.
        /// </summary>
        /// <param name="storedHash">The password hash that is stored in the database.</param>
        /// <param name="providedPassword">The plain text password provided by the user during login.</param>
        /// <returns>True if the password matches the hash; otherwise, false.</returns>
        bool VerifyPassword(string storedHash, string providedPassword);
    }
}
