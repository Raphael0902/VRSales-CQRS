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

using System.Threading.Tasks;

using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Common.Interfaces;

/// <summary>
/// Defines a high-level, application-focused service for cryptographic operations,
/// acting as a simplified facade over the more granular <see cref="IKeyManagementService"/>.
/// </summary>
/// <remarks>
/// This service is the primary entry point for application code that needs to perform encryption or decryption.
/// It abstracts away the complexities of key management, such as key generation, rotation, and envelope
/// encryption. Crucially, it integrates with the application's authorization model by requiring
/// a <see cref="StoriaPrincipal"/> for every operation, ensuring that all cryptographic actions
/// are subject to policy checks via the <see cref="IPolicyDecisionPoint"/>.
/// </remarks>
public interface ICryptoService
{
    /// <summary>
    /// Asynchronously encrypts a given plaintext string, applying a data classification for policy enforcement.
    /// </summary>
    /// <param name="principal">
    /// The security principal of the user or system performing the encryption. This is used as input
    /// for the authorization policy decision.
    /// </param>
    /// <param name="plainText">
    /// The string data to be encrypted.
    /// Pre-condition: Must not be null.
    /// </param>
    /// <param name="dataClassification">
    /// A string tag (e.g., "PII", "Financial", "Internal") that categorizes the data. This classification
    /// is used by the authorization policy to determine if the principal is allowed to encrypt this type of data.
    /// </param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result is an <see cref="EncryptedData"/>
    /// object, which is a Data Transfer Object containing the ciphertext and all necessary metadata for decryption
    /// (such as the Master Key ID and the encrypted Data Key).
    /// </returns>
    /// <exception cref="ForbiddenAccessException">
    /// Thrown if the authorization policy denies the principal permission to encrypt data with the specified classification.
    /// </exception>
    /// <exception cref="System.Security.Cryptography.CryptographicException">
    /// Thrown if an error occurs during the underlying encryption process.
    /// </exception>
    Task<EncryptedData> EncryptAsync(StoriaPrincipal principal, string plainText, string dataClassification);

    /// <summary>
    /// Asynchronously decrypts an <see cref="EncryptedData"/> object.
    /// </summary>
    /// <param name="principal">
    /// The security principal of the user or system performing the decryption. This is used
    /// as input for the authorization policy decision.
    /// </param>
    /// <param name="encryptedData">
    /// The <see cref="EncryptedData"/> DTO containing the ciphertext and metadata required for decryption.
    /// Pre-condition: Must not be null.
    /// </param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result is the original decrypted plaintext string.
    /// </returns>
    /// <exception cref="ForbiddenAccessException">
    /// Thrown if the authorization policy denies the principal permission to decrypt the data, based on the
    /// classification stored within the <paramref name="encryptedData"/> metadata.
    /// </exception>
    /// <exception cref="System.Security.Cryptography.CryptographicException">
    /// Thrown if the decryption fails due to invalid data, key mismatch, or other cryptographic errors.
    /// </exception>
    Task<string> DecryptAsync(StoriaPrincipal principal, EncryptedData encryptedData);
}
