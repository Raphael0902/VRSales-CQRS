using System;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Http;

using StorIA.Core.Application.Common.Interfaces;

namespace StorIA.API.Middleware
{
    /// <summary>
    /// Middleware responsible for tenant identification and data residency context setup.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This middleware extracts the <c>X-Tenant-ID</c> header from the incoming request, resolves the tenant's
    /// home region using the <see cref="ITenantMetadataService"/>, and enriches the <see cref="IPrincipalContext"/>.
    /// </para>
    /// <para>
    /// This enrichment is critical for the application's data residency compliance, allowing downstream services
    /// and repositories to enforce region-specific access controls or routing without direct dependency on the HTTP context.
    /// </para>
    /// </remarks>
    public class TenantRoutingMiddleware
    {
        private readonly RequestDelegate _next;

        /// <summary>
        /// Initializes a new instance of the <see cref="TenantRoutingMiddleware"/> class.
        /// </summary>
        /// <param name="next">The next middleware in the pipeline.</param>
        public TenantRoutingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        /// <summary>
        /// Invokes the middleware logic.
        /// </summary>
        /// <param name="context">The current HTTP context.</param>
        /// <param name="metadataService">The service used to retrieve tenant metadata (e.g., home region).</param>
        /// <param name="principalContext">The context provider for the current principal, used to store the resolved region.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task InvokeAsync(HttpContext context, ITenantMetadataService metadataService, IPrincipalContext principalContext)
        {
            // EXTRACTION:
            // Attempt to retrieve the Tenant ID from the custom header.
            // Note: In a production environment, this might also be extracted from the JWT or subdomain.
            if (context.Request.Headers.TryGetValue("X-Tenant-ID", out var tenantIdHeader) &&
                Guid.TryParse(tenantIdHeader, out var tenantId))
            {
                // RESOLUTION:
                // Fetch the home region for the tenant. This call is typically cached by the implementation
                // to minimize latency impact on the request hot-path.
                var homeRegion = await metadataService.GetTenantHomeRegionAsync(tenantId);

                if (!string.IsNullOrEmpty(homeRegion))
                {
                    // CONTEXT ENRICHMENT:
                    // Inject the 'home_region' claim into the principal context.
                    // This allows the AuthorizeAttribute and other components to access this information
                    // uniformly via IPrincipalContext.
                    principalContext.SetClaim("home_region", homeRegion);
                }
            }

            // NEXT:
            // Proceed with the request pipeline.
            await _next(context);
        }
    }
}
