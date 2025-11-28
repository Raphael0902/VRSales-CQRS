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
using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Common.Services;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Security;

/// <summary>
/// A transient, in-memory implementation of <see cref="IKeyManagementService"/> designed for local development and testing.
/// </summary>
/// <remarks>
/// <para>
/// <b>WARNING - NOT FOR PRODUCTION:</b>
/// <list type="bullet">
/// <item>Master keys are generated randomly on startup and lost on shutdown.</item>
/// <item>Any data encrypted with this service cannot be recovered after a process restart.</item>
/// </list>
/// </para>
/// <para>
/// <b>Behavior:</b>
/// Emulates the interface and behavior of a real KMS (including ABAC checks) but keeps all cryptographic material in RAM.
/// </para>
/// </remarks>
public class InMemoryKeyManagementService : IKeyManagementService
{
    private readonly ILogger<InMemoryKeyManagementService> _logger;
    private readonly IPolicyDecisionPoint _pdp;

    // Ephemeral key storage.
    private readonly ConcurrentDictionary<string, byte[]> _masterKeys = new();
    private const string DefaultMasterKeyId = "in-memory-master-key-01";

    /// <summary>
    /// Initializes a new instance of the <see cref="InMemoryKeyManagementService"/>.
    /// </summary>
    public InMemoryKeyManagementService(
        ILogger<InMemoryKeyManagementService> logger,
        IPolicyDecisionPoint pdp)
    {
        _logger = logger;
        _pdp = pdp;

        // Initialize with a fresh random key.
        _masterKeys.TryAdd(DefaultMasterKeyId, RandomNumberGenerator.GetBytes(32));
    }

    /// <summary>
    /// Encrypts data using a temporary in-memory key.
    /// </summary>
    public async Task<EncryptedData> EncryptAsync(StoriaPrincipal principal, string plainText, string dataClassification)
    {
        // Simulate real-world authorization check
        var policyInput = new
        {
            principal,
            action = "kms:encrypt",
            resource = new { classification = dataClassification }
        };

        if (!await _pdp.EvaluateAsync(policyInput))
        {
            throw new ForbiddenAccessException($"User '{principal.UserId}' is not authorized to encrypt data with classification '{dataClassification}'.");
        }

        // 1. Generate DEK
        var dek = RandomNumberGenerator.GetBytes(32); // AES-256

        // 2. Encrypt Data
        using var aes = Aes.Create();
        aes.Key = dek;
        var iv = aes.IV;
        using var encryptor = aes.CreateEncryptor();
        var plainTextBytes = Encoding.UTF8.GetBytes(plainText);
        var cipherTextBytes = encryptor.TransformFinalBlock(plainTextBytes, 0, plainTextBytes.Length);

        // Prepend IV
        var combinedCipherText = new byte[iv.Length + cipherTextBytes.Length];
        Buffer.BlockCopy(iv, 0, combinedCipherText, 0, iv.Length);
        Buffer.BlockCopy(cipherTextBytes, 0, combinedCipherText, iv.Length, cipherTextBytes.Length);

        // 3. Wrap DEK
        var masterKey = _masterKeys[DefaultMasterKeyId];
        var encryptedDek = Protect(dek, masterKey);

        _logger.LogInformation("Successfully encrypted data with classification '{DataClassification}' using master key '{MasterKeyId}'.", dataClassification, DefaultMasterKeyId);

        return new EncryptedData
        {
            MasterKeyId = DefaultMasterKeyId,
            DataClassification = dataClassification,
            EncryptedDataKey = Convert.ToBase64String(encryptedDek),
            CipherText = Convert.ToBase64String(combinedCipherText)
        };
    }

    /// <summary>
    /// Decrypts data using the temporary in-memory key.
    /// </summary>
    public async Task<string> DecryptAsync(StoriaPrincipal principal, EncryptedData encryptedData)
    {
        var policyInput = new
        {
            principal,
            action = "kms:decrypt",
            resource = new
            {
                masterKeyId = encryptedData.MasterKeyId,
                classification = encryptedData.DataClassification
            }
        };

        if (!await _pdp.EvaluateAsync(policyInput))
        {
            throw new ForbiddenAccessException($"User '{principal.UserId}' is not authorized to decrypt data with classification '{encryptedData.DataClassification}'.");
        }

        if (!_masterKeys.TryGetValue(encryptedData.MasterKeyId, out var masterKey))
        {
            throw new InvalidOperationException($"Master Key '{encryptedData.MasterKeyId}' not found. The service may have restarted, invalidating old keys.");
        }

        // 1. Unwrap DEK
        var dek = Unprotect(Convert.FromBase64String(encryptedData.EncryptedDataKey), masterKey);

        // 2. Decrypt Data
        var combinedCipherText = Convert.FromBase64String(encryptedData.CipherText);
        var iv = new byte[16];
        Buffer.BlockCopy(combinedCipherText, 0, iv, 0, iv.Length);

        using var aes = Aes.Create();
        aes.Key = dek;
        aes.IV = iv;
        using var decryptor = aes.CreateDecryptor();
        var cipherTextBytes = new byte[combinedCipherText.Length - iv.Length];
        Buffer.BlockCopy(combinedCipherText, iv.Length, cipherTextBytes, 0, cipherTextBytes.Length);

        var plainTextBytes = decryptor.TransformFinalBlock(cipherTextBytes, 0, cipherTextBytes.Length);

        _logger.LogInformation("Successfully decrypted data with classification '{DataClassification}' using master key '{MasterKeyId}'.", encryptedData.DataClassification, encryptedData.MasterKeyId);

        return Encoding.UTF8.GetString(plainTextBytes);
    }

    private byte[] Protect(byte[] data, byte[] key)
    {
        using var aesGcm = new AesGcm(key, AesGcm.TagByteSizes.MaxSize);
        var nonce = RandomNumberGenerator.GetBytes(AesGcm.NonceByteSizes.MaxSize);
        var tag = new byte[AesGcm.TagByteSizes.MaxSize];
        var cipherText = new byte[data.Length];
        aesGcm.Encrypt(nonce, data, cipherText, tag);

        var result = new byte[nonce.Length + tag.Length + cipherText.Length];
        Buffer.BlockCopy(nonce, 0, result, 0, nonce.Length);
        Buffer.BlockCopy(tag, 0, result, nonce.Length, tag.Length);
        Buffer.BlockCopy(cipherText, 0, result, nonce.Length + tag.Length, cipherText.Length);
        return result;
    }

    private byte[] Unprotect(byte[] protectedData, byte[] key)
    {
        using var aesGcm = new AesGcm(key, AesGcm.TagByteSizes.MaxSize);
        var nonce = protectedData[..AesGcm.NonceByteSizes.MaxSize];
        var tag = protectedData[AesGcm.NonceByteSizes.MaxSize..(AesGcm.NonceByteSizes.MaxSize + AesGcm.TagByteSizes.MaxSize)];
        var cipherText = protectedData[(AesGcm.NonceByteSizes.MaxSize + AesGcm.TagByteSizes.MaxSize)..];

        var decryptedData = new byte[cipherText.Length];
        aesGcm.Decrypt(nonce, cipherText, tag, decryptedData);
        return decryptedData;
    }
}
