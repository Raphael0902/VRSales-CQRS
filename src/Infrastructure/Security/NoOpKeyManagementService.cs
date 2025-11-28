using System;
using System.Threading.Tasks;

using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Security
{
    /// <summary>
    /// A "Null Object" implementation of the <see cref="IKeyManagementService"/> used when cryptography is explicitly disabled.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Purpose:</b>
    /// Prevents the application from running in an unsafe state where keys are expected but not configured.
    /// Instead of silently failing or using a weak default, this implementation throws explicit exceptions
    /// if any code attempts to use it.
    /// </para>
    /// <para>
    /// <b>Design:</b>
    /// Fail-Secure. Calling any method results in a runtime exception, alerting the operator immediately.
    /// </para>
    /// </remarks>
    public class NoOpKeyManagementService : IKeyManagementService
    {
        /// <summary>
        /// Always throws <see cref="NotSupportedException"/>.
        /// </summary>
        public Task<EncryptedData> EncryptAsync(StoriaPrincipal principal, string plainText, string dataClassification)
        {
            // Fail securely: If encryption is attempted, it means a feature is misconfigured.
            throw new NotSupportedException("Key Management Service is not configured. Encryption is disabled in this environment.");
        }

        /// <summary>
        /// Always throws <see cref="NotSupportedException"/>.
        /// </summary>
        public Task<string> DecryptAsync(StoriaPrincipal principal, EncryptedData encryptedData)
        {
            // Fail securely: If decryption is attempted, it means a feature is misconfigured.
            throw new NotSupportedException("Key Management Service is not configured. Decryption is disabled in this environment.");
        }
    }
}
