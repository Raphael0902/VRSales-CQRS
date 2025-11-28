using System;
using System.IO;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Http;

using StorIA.API.Extensions;
using StorIA.Core.Application.Common.Interfaces;

namespace StorIA.API.Middleware
{
    /// <summary>
    /// Middleware that enforces idempotency for critical API operations.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This middleware intercepts requests to specific paths (e.g., event ingestion) and checks for the presence
    /// of an <c>Idempotency-Key</c> header.
    /// </para>
    /// <para>
    /// If the key exists and a response has already been cached for it, the cached response is returned immediately.
    /// Otherwise, the request is processed, and the response is cached for a configurable duration.
    /// </para>
    /// </remarks>
    public class IdempotencyMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ICacheService _cache;

        /// <summary>
        /// Initializes a new instance of the <see cref="IdempotencyMiddleware"/> class.
        /// </summary>
        /// <param name="next">The next middleware in the pipeline.</param>
        /// <param name="cache">The distributed cache service used to store idempotent responses.</param>
        public IdempotencyMiddleware(RequestDelegate next, ICacheService cache)
        {
            _next = next;
            _cache = cache;
        }

        /// <summary>
        /// Invokes the middleware logic.
        /// </summary>
        /// <param name="context">The current HTTP context.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task InvokeAsync(HttpContext context)
        {
            // FILTER: Only apply idempotency logic to the events API.
            if (!context.Request.Path.StartsWithSegments("/api/v1/events"))
            {
                await _next(context);
                return;
            }

            // VALIDATION: Ensure the Idempotency-Key header is present.
            if (!context.Request.Headers.TryGetValue("Idempotency-Key", out var idempotencyKeyHeader))
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Idempotency-Key header is required.");
                return;
            }

            var idempotencyKey = idempotencyKeyHeader.ToString();

            // CACHE HIT:
            // Check if we have already processed this key.
            var cachedResponse = await _cache.GetAsync<string>(idempotencyKey);

            if (cachedResponse != null)
            {
                // SHORT-CIRCUIT: Return the cached response without executing the controller action.
                context.Response.StatusCode = 200; // OK
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(cachedResponse);
                return;
            }

            // RESPONSE CAPTURE:
            // We need to capture the response body to cache it.
            // We replace the original response body stream with a MemoryStream.
            var originalBodyStream = context.Response.Body;
            using (var responseBody = new MemoryStream())
            {
                context.Response.Body = responseBody;

                // EXECUTE PIPELINE:
                await _next(context);

                // READ & CACHE:
                // Read the generated response from our temporary memory stream.
                var response = await context.Response.ReadFromResponseBodyAsync();

                // TTL: Cache the response for 10 minutes.
                await _cache.SetAsync(idempotencyKey, response, TimeSpan.FromMinutes(10));

                // FLUSH:
                // Copy the captured response back to the original stream so the client receives it.
                responseBody.Seek(0, SeekOrigin.Begin);
                await responseBody.CopyToAsync(originalBodyStream);
            }
        }
    }
}
