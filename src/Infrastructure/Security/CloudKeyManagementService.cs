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
using Microsoft.Extensions.Options;

using StorIA.Core.Application.Common.Exceptions;
using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Common.Services;
using StorIA.Core.Application.Settings;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Security;

/// <summary>
/// A production-grade implementation of <see cref="IKeyManagementService"/> that adheres to strict data security standards.
/// Implements Envelope Encryption and integrates with Attribute-Based Access Control (ABAC).
/// </summary>
/// <remarks>
/// <para>
/// <b>Encryption Strategy:</b>
/// Uses the Envelope Encryption pattern:
/// <list type="number">
/// <item>Data Encryption Key (DEK) is generated for each payload (AES-256).</item>
/// <item>The payload is encrypted with the DEK.</item>
/// <item>The DEK is encrypted (wrapped) with a Master Key (KEK) corresponding to the data's classification.</item>
/// <item>The encrypted payload and wrapped DEK are stored together.</item>
/// </list>
/// </para>
/// <para>
/// <b>Authorization:</b>
/// Before any cryptographic operation, an ABAC check is performed via <see cref="IPolicyDecisionPoint"/>.
/// The policy input includes the user principal, the action (kms:encrypt/decrypt), and resource metadata (classification).
/// </para>
/// </remarks>
public class CloudKeyManagementService : IKeyManagementService
{
    private readonly ILogger<CloudKeyManagementService> _logger;
    private readonly IPolicyDecisionPoint _pdp;
    private readonly KmsSettings _kmsSettings;

    // Cache of Master Keys (Key Encryption Keys).
    // In a real deployment, this interacts with Azure Key Vault / AWS KMS.
    // Here, for demonstration, we simulate loaded keys.
    private readonly ConcurrentDictionary<string, byte[]> _masterKeys = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="CloudKeyManagementService"/>.
    /// </summary>
    public CloudKeyManagementService(
        ILogger<CloudKeyManagementService> logger,
        IPolicyDecisionPoint pdp,
        IOptions<KmsSettings> kmsSettings)
    {
        _logger = logger;
        _pdp = pdp;
        _kmsSettings = kmsSettings.Value;

        // Initialize master keys.
        // NOTE: In production, these bytes are never hardcoded or generated here;
        // they are fetched securely via Key Vault SDKs.
        _masterKeys.TryAdd("classification-pii-key", RandomNumberGenerator.GetBytes(32));
        _masterKeys.TryAdd("classification-financial-key", RandomNumberGenerator.GetBytes(32));
        _masterKeys.TryAdd("default-key", RandomNumberGenerator.GetBytes(32));
    }

    /// <summary>
    /// Encrypts plaintext using a key derived from the data's classification.
    /// </summary>
    /// <param name="principal">The user requesting encryption.</param>
    /// <param name="plainText">The sensitive data.</param>
    /// <param name="dataClassification">The security classification (e.g., PII, Financial).</param>
    /// <returns>An <see cref="EncryptedData"/> object containing the ciphertext and wrapped key.</returns>
    /// <exception cref="ForbiddenAccessException">Thrown if the policy denies access.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the required master key is missing.</exception>
    public async Task<EncryptedData> EncryptAsync(StoriaPrincipal principal, string plainText, string dataClassification)
    {
        var masterKeyId = GetMasterKeyIdForClassification(dataClassification);

        var policyInput = new
        {
            principal,
            action = "kms:encrypt",
            resource = new
            {
                type = "kms_key",
                id = masterKeyId,
                classification = dataClassification
            },
            context = new
            {
                requestTime = DateTime.UtcNow,
                requestRegion = Environment.GetEnvironmentVariable("CURRENT_REGION") ?? "default-region"
            }
        };

        // ABAC Enforcement Point
        if (!await _pdp.EvaluateAsync(policyInput))
        {
            throw new ForbiddenAccessException($"User '{principal.UserId}' is not authorized to encrypt data with classification '{dataClassification}' (key '{masterKeyId}').");
        }

        if (!_masterKeys.TryGetValue(masterKeyId, out var masterKey))
        {
            throw new InvalidOperationException($"Master key '{masterKeyId}' not found.");
        }

        // 1. Generate DEK (AES-256)
        var dek = RandomNumberGenerator.GetBytes(32);

        // 2. Encrypt Data with DEK
        using var aes = Aes.Create();
        aes.Key = dek;
        var iv = aes.IV;
        using var encryptor = aes.CreateEncryptor();
        var plainTextBytes = Encoding.UTF8.GetBytes(plainText);
        var cipherTextBytes = encryptor.TransformFinalBlock(plainTextBytes, 0, plainTextBytes.Length);

        // Combine IV + Ciphertext
        var combinedCipherText = new byte[iv.Length + cipherTextBytes.Length];
        Buffer.BlockCopy(iv, 0, combinedCipherText, 0, iv.Length);
        Buffer.BlockCopy(cipherTextBytes, 0, combinedCipherText, iv.Length, cipherTextBytes.Length);

        // 3. Wrap DEK with Master Key
        var encryptedDek = Protect(dek, masterKey);

        _logger.LogInformation("Encrypted data with classification '{DataClassification}' using master key '{MasterKeyId}'.", dataClassification, masterKeyId);

        return new EncryptedData
        {
            MasterKeyId = masterKeyId,
            DataClassification = dataClassification,
            EncryptedDataKey = Convert.ToBase64String(encryptedDek),
            CipherText = Convert.ToBase64String(combinedCipherText)
        };
    }

    /// <summary>
    /// Decrypts encrypted data.
    /// </summary>
    /// <param name="principal">The user requesting decryption.</param>
    /// <param name="encryptedData">The encrypted payload.</param>
    /// <returns>The original plaintext string.</returns>
    public async Task<string> DecryptAsync(StoriaPrincipal principal, EncryptedData encryptedData)
    {
        var policyInput = new
        {
            principal,
            action = "kms:decrypt",
            resource = new
            {
                type = "kms_key",
                id = encryptedData.MasterKeyId,
                classification = encryptedData.DataClassification
            },
            context = new
            {
                requestTime = DateTime.UtcNow,
                requestRegion = Environment.GetEnvironmentVariable("CURRENT_REGION") ?? "default-region"
            }
        };

        if (!await _pdp.EvaluateAsync(policyInput))
        {
            throw new ForbiddenAccessException($"User '{principal.UserId}' is not authorized to decrypt data with classification '{encryptedData.DataClassification}' (key '{encryptedData.MasterKeyId}').");
        }

        if (!_masterKeys.TryGetValue(encryptedData.MasterKeyId, out var masterKey))
        {
            throw new InvalidOperationException($"Master Key '{encryptedData.MasterKeyId}' not found.");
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

        return Encoding.UTF8.GetString(plainTextBytes);
    }

    private string GetMasterKeyIdForClassification(string dataClassification)
    {
        if (_kmsSettings.DataClassificationKeyMappings != null &&
            _kmsSettings.DataClassificationKeyMappings.TryGetValue(dataClassification, out var keyId))
        {
            return keyId;
        }
        return "default-key";
    }

    // AES-GCM for Key Wrapping (Authenticated Encryption)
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
