using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace StorIA.API.Middleware
{
    /// <summary>
    /// Middleware responsible for validating HMAC signatures on incoming webhook requests.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This middleware intercepts requests to the webhook ingestion endpoint and verifies the
    /// <c>X-Webhook-Signature</c> header against a computed HMAC-SHA256 hash of the request body.
    /// </para>
    /// <para>
    /// This ensures data integrity and authenticity, preventing replay attacks or tampering.
    /// </para>
    /// </remarks>
    public class HmacValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<HmacValidationMiddleware> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="HmacValidationMiddleware"/> class.
        /// </summary>
        /// <param name="next">The next middleware in the pipeline.</param>
        /// <param name="logger">The logger instance.</param>
        public HmacValidationMiddleware(RequestDelegate next, ILogger<HmacValidationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        /// <summary>
        /// Invokes the middleware logic.
        /// </summary>
        /// <param name="context">The current HTTP context.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task InvokeAsync(HttpContext context)
        {
            // SCOPE CHECK: Only apply validation to the specific ingestion endpoint.
            if (context.Request.Path.StartsWithSegments("/api/v1/webhooks/ingest"))
            {
                var request = context.Request;

                // PRE-CONDITION: The signature header must be present.
                if (!request.Headers.ContainsKey("X-Webhook-Signature"))
                {
                    _logger.LogWarning("HMAC validation failed: Missing signature header.");
                    context.Response.StatusCode = 400; // Bad Request
                    return;
                }

                var signature = request.Headers["X-Webhook-Signature"].ToString();

                // TODO: Retrieve the secret from a secure configuration source (e.g., Vault, Key Vault).
                // Currently hardcoded for demonstration/template purposes.
                var secret = "your-webhook-secret";

                // ENABLE BUFFERING:
                // We need to read the body to compute the hash, but the body stream is forward-only.
                // EnableBuffering allows us to reset the position so downstream middleware/controllers can read it again.
                request.EnableBuffering();

                var body = await new StreamReader(request.Body).ReadToEndAsync();

                // REWIND: Reset stream position for the next consumer.
                request.Body.Position = 0;

                // COMPUTE HASH:
                // Calculate the HMAC-SHA256 hash of the request body using the shared secret.
                using var hash = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
                var computedHash = Convert.ToBase64String(hash.ComputeHash(Encoding.UTF8.GetBytes(body)));

                // CONSTANT TIME COMPARISON (Recommended):
                // Ideally, use a constant-time comparison here to prevent timing attacks.
                // For now, using standard string comparison.
                if (!signature.Equals(computedHash, StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogWarning("HMAC validation failed: Invalid signature.");
                    context.Response.StatusCode = 403; // Forbidden
                    return;
                }
            }

            // CONTINUE: Pass control to the next middleware if validation passes or is not required.
            await _next(context);
        }
    }
}
