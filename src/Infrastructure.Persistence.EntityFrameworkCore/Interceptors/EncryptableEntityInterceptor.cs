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
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore.Diagnostics;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Common.Services;
using StorIA.Core.Domain.Attributes;
using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Infrastructure.Persistence.EntityFrameworkCore.Interceptors
{
    /// <summary>
    /// An EF Core interceptor that handles automatic encryption and decryption of entity properties.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This interceptor implements two distinct phases of the encryption lifecycle:
    /// <list type="bullet">
    /// <item>
    /// <description><b>Encryption (Write):</b> Intercepts <see cref="SavingChangesAsync"/> to detect properties decorated with <see cref="EncryptableAttribute"/>.
    /// It encrypts the plain text value using <see cref="ICryptoService"/> and replaces it with a JSON-serialized <see cref="EncryptedData"/> object.</description>
    /// </item>
    /// <item>
    /// <description><b>Decryption (Read):</b> Intercepts <see cref="InitializedInstance"/> during entity materialization.
    /// It detects JSON-serialized encrypted data, decrypts it, and restores the original plain text value into the property.</description>
    /// </item>
    /// </list>
    /// </para>
    /// <para>
    /// <b>Security Note:</b> Encryption operations are policy-driven and require a valid user context provided by <see cref="IStoriaPrincipalResolver"/>.
    /// </para>
    /// </remarks>
    public class EncryptableEntityInterceptor : SaveChangesInterceptor, IMaterializationInterceptor
    {
        private readonly ICryptoService _cryptoService;
        private readonly IStoriaPrincipalResolver _principalResolver;

        /// <summary>
        /// Initializes a new instance of the <see cref="EncryptableEntityInterceptor"/> class.
        /// </summary>
        /// <param name="cryptoService">The cryptographic service used for encryption and decryption.</param>
        /// <param name="principalResolver">The resolver for the current security principal.</param>
        public EncryptableEntityInterceptor(ICryptoService cryptoService, IStoriaPrincipalResolver principalResolver)
        {
            _cryptoService = cryptoService;
            _principalResolver = principalResolver;
        }

        /// <summary>
        /// Intercepts the instantiation of an entity during query materialization to decrypt sensitive properties.
        /// </summary>
        /// <param name="materializationData">Contextual information about the materialization.</param>
        /// <param name="entity">The entity instance being created.</param>
        /// <returns>The entity instance, potentially with decrypted property values.</returns>
        /// <remarks>
        /// <para>
        /// This method scans for string properties with the <see cref="EncryptableAttribute"/>. If the value is a valid
        /// JSON representation of <see cref="EncryptedData"/>, it attempts to decrypt it.
        /// </para>
        /// <para>
        /// <b>Warning:</b> This method invokes asynchronous code synchronously (`.GetAwaiter().GetResult()`) because EF Core's
        /// materialization pipeline is synchronous. This is a necessary trade-off but should be monitored for performance implications.
        /// </para>
        /// </remarks>
        public object InitializedInstance(MaterializationInterceptionData materializationData, object entity)
        {
            var principal = _principalResolver.GetCurrentPrincipal();
            if (principal is null) return entity;

            var properties = entity.GetType().GetProperties()
                .Where(p => p.PropertyType == typeof(string) && p.IsDefined(typeof(EncryptableAttribute), false));

            foreach (var property in properties)
            {
                if (property.GetValue(entity) is string value && !string.IsNullOrWhiteSpace(value))
                {
                    try
                    {
                        var encryptedData = JsonSerializer.Deserialize<EncryptedData>(value);
                        if (encryptedData != null)
                        {
                            // SYNC-OVER-ASYNC WARNING:
                            // The IMaterializationInterceptor interface does not support async operations.
                            // We must block here to decrypt the data before the entity is returned to the application.
                            // This is a known constraint of the current EF Core architecture for this specific use case.
                            var decryptedValue = _cryptoService.DecryptAsync(principal, encryptedData).GetAwaiter().GetResult();
                            property.SetValue(entity, decryptedValue);
                        }
                    }
                    catch (JsonException)
                    {
                        // The property value is not a valid JSON object for EncryptedData.
                        // This implies the data is either legacy (unencrypted) or already plaintext.
                        // We safely ignore the error and leave the value as is.
                    }
                }
            }
            return entity;
        }

        /// <summary>
        /// Asynchronously intercepts the saving of changes to encrypt sensitive properties.
        /// </summary>
        /// <param name="eventData">Contextual information about the database event.</param>
        /// <param name="result">The result of the interception.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        /// <remarks>
        /// This method scans <c>Added</c> or <c>Modified</c> entities for properties with <see cref="EncryptableAttribute"/>.
        /// If found, it encrypts the value using the specified classification and updates the property with the encrypted JSON blob
        /// before the command is sent to the database.
        /// </remarks>
        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            if (eventData.Context is null)
                return await base.SavingChangesAsync(eventData, result, cancellationToken);

            var principal = _principalResolver.GetCurrentPrincipal();
            // If we cannot resolve a principal, we cannot securely encrypt.
            // Depending on policy, this might should throw, but here we proceed without encryption (or existing logic).
            if (principal is null) return await base.SavingChangesAsync(eventData, result, cancellationToken);

            var entries = eventData.Context.ChangeTracker.Entries()
                .Where(e => e.State == Microsoft.EntityFrameworkCore.EntityState.Added || e.State == Microsoft.EntityFrameworkCore.EntityState.Modified);

            foreach (var entry in entries)
            {
                var properties = entry.Entity.GetType().GetProperties()
                    .Where(p => p.PropertyType == typeof(string) && p.IsDefined(typeof(EncryptableAttribute), false));

                foreach (var property in properties)
                {
                    var attribute = property.GetCustomAttribute<EncryptableAttribute>();
                    if (attribute == null) continue;

                    // We only encrypt if the value is not already an EncryptedData JSON blob.
                    // This prevents double-encryption.
                    if (property.GetValue(entry.Entity) is string plainTextValue && !string.IsNullOrEmpty(plainTextValue) && !IsJsonEncryptedData(plainTextValue))
                    {
                        var encryptedDataObject = await _cryptoService.EncryptAsync(principal, plainTextValue, attribute.DataClassification);
                        var encryptedJson = JsonSerializer.Serialize(encryptedDataObject);
                        property.SetValue(entry.Entity, encryptedJson);
                    }
                }
            }

            return await base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        /// <summary>
        /// Checks if a string value resembles a JSON serialization of an <see cref="EncryptedData"/> object.
        /// </summary>
        /// <param name="value">The string to check.</param>
        /// <returns><c>true</c> if the string is a valid JSON object containing required encryption fields; otherwise, <c>false</c>.</returns>
        private static bool IsJsonEncryptedData(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || !value.TrimStart().StartsWith("{") || !value.TrimEnd().EndsWith("}"))
            {
                return false;
            }

            try
            {
                using var doc = JsonDocument.Parse(value);
                var root = doc.RootElement;
                return root.TryGetProperty(nameof(EncryptedData.MasterKeyId), out _) &&
                       root.TryGetProperty(nameof(EncryptedData.CipherText), out _);
            }
            catch (JsonException)
            {
                return false;
            }
        }
    }
}
