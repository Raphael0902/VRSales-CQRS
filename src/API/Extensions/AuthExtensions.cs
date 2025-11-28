using System.Text;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

using StorIA.Api.Security;
using StorIA.Infrastructure.Authorization;
using StorIA.Infrastructure.Security;

using Sustainsys.Saml2.AspNetCore2;

namespace StorIA.Api.Extensions
{
    /// <summary>
    /// Extension methods for configuring authentication and authorization services.
    /// </summary>
    public static class AuthExtensions
    {
        /// <summary>
        /// Configures JWT and SAML2 authentication schemes, and registers authorization policies.
        /// </summary>
        /// <remarks>
        /// <para>
        /// This method sets up:
        /// 1. JWT Bearer authentication with parameters loaded from configuration.
        /// 2. SAML2 authentication with dynamic options support for multi-tenancy.
        /// 3. Policy-based authorization, including permission-based checks and special JIT provisioning policies.
        /// </para>
        /// </remarks>
        /// <param name="services">The service collection to add services to.</param>
        /// <param name="configuration">The application configuration.</param>
        /// <returns>The updated service collection.</returns>
        public static IServiceCollection AddConfiguredAuthenticationAndAuthorization(
            this IServiceCollection services, IConfiguration configuration)
        {
            // AUTHENTICATION SCHEMES:
            // Configure the default schemes. JWT is the primary scheme for API access.
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                // JWT VALIDATION:
                // Strict validation of issuer, audience, lifetime, and signing key.
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["JwtSettings:Issuer"],
                    ValidAudience = configuration["JwtSettings:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:Secret"]!))
                };
            })
            .AddSaml2(options =>
            {
                // STATIC OPTIONS:
                // Default options can be configured here.
                // However, for multi-tenancy, we rely on ConfigureDynamicSaml2Options to set these per request.
            });

            // DYNAMIC CONFIGURATION:
            // Register the named options configurer for SAML2. This allows loading IdP settings
            // from the database based on the tenant context at runtime.
            services.AddSingleton<IConfigureNamedOptions<Saml2Options>, ConfigureDynamicSaml2Options>();

            // AUTHORIZATION HANDLERS:
            // Register custom handlers for permission-based authorization.
            services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();

            // POLICIES:
            // Define named policies for use with the [Authorize] attribute.
            services.AddAuthorization(options =>
            {
                // ABAC POLICY:
                // Checks if the user has the required permission using the ABAC engine.
                options.AddPolicy("HasPermission", policy =>
                    policy.Requirements.Add(new HasPermissionRequirement("")));

                // JIT POLICY:
                // A special policy used during the Just-in-Time provisioning flow.
                // It requires a temporary claim ("storia:action" = "provision_jit") which is present
                // only in the temporary principal created after a successful IdP login but before local user creation.
                options.AddPolicy("RequiresJitProvisioning", policy =>
                    policy.RequireClaim("storia:action", "provision_jit"));
            });

            return services;
        }
    }
}
