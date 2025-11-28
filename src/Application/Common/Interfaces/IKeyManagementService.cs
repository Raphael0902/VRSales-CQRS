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
/// Defines a low-level contract for a Key Management Service (KMS) that performs envelope encryption
/// and integrates with the application's authorization policies.
/// </summary>
/// <remarks>
/// This interface abstracts the core cryptographic operations of a KMS, such as a cloud provider's
/// KMS (e.g., AWS KMS, Azure Key Vault) or a local/in-memory provider for development.
/// It is designed around the **envelope encryption** pattern:
/// 1.  **Encryption**: A unique Data Encryption Key (DEK) is generated for each piece of data. The data is
///     encrypted with this DEK. The DEK itself is then encrypted by a long-lived, centrally managed
///     Master Key (or Key Encryption Key). The result is a bundle (<see cref="EncryptedData"/>) containing
///     the encrypted data and the encrypted DEK.
/// 2.  **Decryption**: To decrypt, the service first asks the master KMS to decrypt the encrypted DEK.
///     With the plaintext DEK restored, it then decrypts the actual data.
///
/// Every operation requires a <see cref="StoriaPrincipal"/> to enable policy-based access control (ABAC)
/// at the point of cryptographic operation.
/// </remarks>
public interface IKeyManagementService
{
    /// <summary>
    /// Asynchronously performs envelope encryption on the provided plaintext.
    /// </summary>
    /// <param name="principal">
    /// The security principal of the user/system requesting encryption. This is a mandatory parameter
    /// for the <see cref="IPolicyDecisionPoint"/> to authorize the action.
    /// </param>
    /// <param name="plainText">The plaintext data to encrypt. Pre-condition: Cannot be null.</param>
    /// <param name="dataClassification">
    /// A string tag (e.g., "PII", "Financial-Data") that classifies the data. This classification is
    /// passed to the policy engine to determine if the principal has the right to perform this
    /// operation and may also influence which Master Key is used.
    /// </param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result is an <see cref="EncryptedData"/>
    /// object containing the ciphertext, the encrypted Data Encryption Key (DEK), the ID of the Master Key used,
    /// and the original data classification.
    /// </returns>
    /// <exception cref="ForbiddenAccessException">
    /// Thrown if the policy engine denies the principal permission to encrypt this classification of data.
    /// </exception>
    /// <exception cref="System.Security.Cryptography.CryptographicException">
    /// Thrown for any underlying cryptographic failures.
    /// </exception>
    Task<EncryptedData> EncryptAsync(StoriaPrincipal principal, string plainText, string dataClassification);

    /// <summary>
    /// Asynchronously decrypts an <see cref="EncryptedData"/> object using the envelope decryption pattern.
    /// </summary>
    /// <param name="principal">
    /// The security principal of the user/system requesting decryption. This is a mandatory parameter
    /// for the <see cref="IPolicyDecisionPoint"/> to authorize the action.
    /// </param>
    /// <param name="encryptedData">
    /// The encrypted data object containing the ciphertext, the encrypted DEK, and associated metadata.
    /// Pre-condition: Cannot be null.
    /// </param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result is the original decrypted plaintext.
    /// </returns>
    /// <exception cref="ForbiddenAccessException">
    /// Thrown if the policy engine denies the principal permission to decrypt data with the classification
    /// found in the <paramref name="encryptedData"/> metadata.
    /// </exception>
    /// <exception cref="System.Security.Cryptography.CryptographicException">
    /// Thrown if decryption fails due to key mismatch, tampered data, or other cryptographic errors.
    /// </exception>
    Task<string> DecryptAsync(StoriaPrincipal principal, EncryptedData encryptedData);
}
