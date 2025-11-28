using FluentValidation;
using FluentValidation.AspNetCore;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;

using StorIA.Core.Application.Interfaces;
using StorIA.Infrastructure.Services;

using Swashbuckle.AspNetCore.SwaggerGen;

namespace StorIA.Api.Extensions
{
    /// <summary>
    /// Extension methods for configuring standard API services.
    /// </summary>
    public static class ApiExtensions
    {
        /// <summary>
        /// Registers controllers, validation, CORS, API versioning, and Swagger services.
        /// </summary>
        /// <param name="services">The service collection to add services to.</param>
        /// <returns>The updated service collection.</returns>
        public static IServiceCollection AddApiServices(this IServiceCollection services)
        {
            // CONTROLLERS:
            services.AddControllers();

            // FLUENT VALIDATION:
            // Automatically discover and register validators from the assembly containing IAuthService (Application layer).
            services.AddValidatorsFromAssemblyContaining<IAuthService>();
            services.AddFluentValidationAutoValidation();

            // CORS:
            // Configure a permissive CORS policy.
            // TODO: In production, this should be restricted to specific allowed origins.
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAnyOrigin",
                    policy =>
                    {
                        policy.AllowAnyOrigin()
                                .AllowAnyMethod()
                                .AllowAnyHeader();
                    });
            });

            // API EXPLORER:
            services.AddEndpointsApiExplorer();

            // API VERSIONING:
            // Configure support for API versioning via URL, header, or query string.
            services.AddApiVersioning(options =>
            {
                options.ReportApiVersions = true;
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.DefaultApiVersion = new ApiVersion(1, 0);
            });

            // SWAGGER VERSIONING:
            // Explore API versions to generate Swagger documents with versioned URLs (e.g., /v1/...).
            services.AddVersionedApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });

            // SWAGGER GENERATION:
            services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();
            services.AddSwaggerGen(options =>
            {
                // SECURITY DEFINITION:
                // Define the Bearer token scheme for Swagger UI.
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                // SECURITY REQUIREMENT:
                // Apply the Bearer scheme globally to all endpoints in Swagger.
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                        },
                        new string[] {}
                    }
                });
            });

            return services;
        }
    }
}
