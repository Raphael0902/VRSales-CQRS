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

namespace StorIA.Core.Domain.Attributes;

/// <summary>
/// Marks a property to be automatically encrypted at the application level before persistence.
/// </summary>
/// <remarks>
/// This attribute triggers the <c>EncryptableEntityInterceptor</c> to perform transparent encryption/decryption.
/// The encrypted data is stored as a JSON-serialized <c>EncryptedData</c> object in the database.
/// Properties marked with this attribute MUST be of type <see cref="string"/>.
/// </remarks>
/// <example>
/// <code>
/// [Encryptable("PII")]
/// public string SocialSecurityNumber { get; set; }
/// </code>
/// </example>
[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
public sealed class EncryptableAttribute : Attribute
{
    /// <summary>
    /// Gets the classification of the data (e.g., "PII", "Financial").
    /// </summary>
    /// <value>
    /// A non-empty string representing the data category used for key derivation and access control policies.
    /// </value>
    public string DataClassification { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="EncryptableAttribute"/> class.
    /// </summary>
    /// <param name="dataClassification">
    /// The classification tag for the data (e.g., "PII", "PCI-DSS").
    /// Must not be null or whitespace.
    /// </param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="dataClassification"/> is null or whitespace.
    /// </exception>
    public EncryptableAttribute(string dataClassification)
    {
        if (string.IsNullOrWhiteSpace(dataClassification))
        {
            throw new ArgumentException("Data classification must be provided.", nameof(dataClassification));
        }
        DataClassification = dataClassification;
    }
}
