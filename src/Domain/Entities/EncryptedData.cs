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

namespace StorIA.Core.Domain.Entities;

/// <summary>
/// Data Transfer Object representing encrypted content and its cryptographic metadata.
/// </summary>
/// <remarks>
/// Designed for envelope encryption scenarios where data is encrypted with a Data Encryption Key (DEK),
/// which is itself encrypted by a Master Key (KEK).
/// </remarks>
public class EncryptedData
{
    /// <summary>
    /// Identifier of the Master Key (KEK) used to wrap the Data Encryption Key.
    /// </summary>
    public string MasterKeyId { get; set; } = string.Empty;

    /// <summary>
    /// Base64-encoded Data Encryption Key (DEK), encrypted by the Master Key.
    /// </summary>
    public string EncryptedDataKey { get; set; } = string.Empty;

    /// <summary>
    /// Base64-encoded payload (ciphertext).
    /// </summary>
    public string CipherText { get; set; } = string.Empty;

    /// <summary>
    /// Security classification tag (e.g., "PII", "Confidential") for policy enforcement.
    /// </summary>
    public string DataClassification { get; set; } = string.Empty;
}
