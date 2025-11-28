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

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Security;

/// <summary>
/// A facade service that simplifies interaction with the configured <see cref="IKeyManagementService"/>.
/// </summary>
/// <remarks>
/// <para>
/// <b>Architecture:</b>
/// This service acts as a proxy to the active KMS implementation (Cloud, InMemory, or NoOp).
/// It allows the application layer to depend on a high-level abstraction (<see cref="ICryptoService"/>)
/// rather than managing the complexity of KMS key rotation or policy evaluation directly.
/// </para>
/// </remarks>
public class CryptoService : ICryptoService
{
    private readonly IKeyManagementService _keyManagementService;

    /// <summary>
    /// Initializes a new instance of the <see cref="CryptoService"/>.
    /// </summary>
    /// <param name="keyManagementService">The concrete KMS implementation.</param>
    public CryptoService(IKeyManagementService keyManagementService)
    {
        _keyManagementService = keyManagementService;
    }

    /// <inheritdoc />
    public Task<EncryptedData> EncryptAsync(StoriaPrincipal principal, string plainText, string dataClassification)
    {
        return _keyManagementService.EncryptAsync(principal, plainText, dataClassification);
    }

    /// <inheritdoc />
    public Task<string> DecryptAsync(StoriaPrincipal principal, EncryptedData encryptedData)
    {
        return _keyManagementService.DecryptAsync(principal, encryptedData);
    }
}
