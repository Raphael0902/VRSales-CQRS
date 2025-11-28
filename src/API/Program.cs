using System.IO;
using System.Text;
using System.Text.Json;

using ClickHouse.Client.ADO;

using FluentValidation;
/*
 * Copyright (C) 2025 Vyst Enterprise. / Vyst Software.
 * Original File Author: Pedro Henrique (phkaiser13)
 *
 * License:
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at:
 * http://www.apache.org/licenses/LICENSE-2.0
 * This software is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS
 * OF ANY KIND, either express or implied. See the License for the specific language
 * governing permissions and limitations under the License.
 *
 * Distribution & Contribution:
 * This project is open-source and contributions are welcome. Please visit
 * https://github.com/phkaiser13/Storia-LITE for documentation, issue tracking, and contribution guidelines.
 *
 * SPDX-License-Identifier: Apache-2.0
*/
using FluentValidation.AspNetCore;

using MassTransit;
using MassTransit.Topology;

using MediatR;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

using Prometheus;

using Scrutor;

using Serilog;
using Serilog.Events;

using StorIA.Api.Extensions;
using StorIA.Api.Extensions.Modules;
using StorIA.Api.Security;
using StorIA.API.Middleware;
using StorIA.Core.Application;
using StorIA.Core.Application.Common.Interfaces;
using StorIA.Core.Application.Common.Services;
using StorIA.Core.Application.DTOs.Audit;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Application.Interfaces.Actions;
using StorIA.Core.Application.Interfaces.Events;
using StorIA.Core.Application.Mappings;
using StorIA.Core.Application.Sagas;
using StorIA.Core.Application.Services;
using StorIA.Core.Domain.Events;
using StorIA.Core.Domain.Events.Sales;
using StorIA.Core.Domain.Interfaces;
using StorIA.Core.Infrastructure.Consumers;
using StorIA.Core.Infrastructure.Services;
using StorIA.Infrastructure;
using StorIA.Infrastructure.Actions;
using StorIA.Infrastructure.Analytics;
using StorIA.Infrastructure.Authorization;
using StorIA.Infrastructure.Background;
using StorIA.Infrastructure.Consumers;
using StorIA.Infrastructure.EventSourcing;
using StorIA.Infrastructure.Extensions;
using StorIA.Infrastructure.MessageBrokers;
using StorIA.Infrastructure.Observability;
using StorIA.Infrastructure.Persistence.Decorators;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using StorIA.Infrastructure.Projections;
using StorIA.Infrastructure.Security;
using StorIA.Infrastructure.Services;
using StorIA.Api.Workers.HRM;

using StorIA_Lite.Api.Loaders;

using Sustainsys.Saml2.AspNetCore2;

using Swashbuckle.AspNetCore.SwaggerGen;

using Tomlyn.Extensions.Configuration;

using VaultSharp.Extensions.Configuration;

using ApplicationIUnitOfWork = StorIA.Core.Application.Interfaces.IUnitOfWork;
using DomainIUnitOfWork = StorIA.Core.Domain.Interfaces.IUnitOfWork;

// BOOTSTRAP LOGGER:
// Configures a minimal logger for startup diagnostics. This logger captures issues
// that occur before the main application host and its configured logger are available.
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning) // Reduce noise from Microsoft components
    .Enrich.FromLogContext()
    .WriteTo.Console() // Log to console for immediate feedback during startup
    .CreateBootstrapLogger();

try
{
    // CUSTOM ASSEMBLY LOADER:
    // In a published layout, this hooks up a custom loader to find DLLs inside the 'lib' folder.
    // This is essential for modular deployments where plugins or extensions reside in specific directories.
    var baseDirectory = AppContext.BaseDirectory;
    if (Directory.Exists(Path.Combine(baseDirectory, "lib")))
    {
        new LibResolver(baseDirectory);
    }

    Log.Information("Starting StorIA-LITE API");

    var builder = WebApplication.CreateBuilder(args);

    // LOGGING SETUP:
    // Clear default providers to enforce Serilog as the primary logging mechanism.
    builder.Logging.ClearProviders();
    builder.Logging.AddConsole();

    // CONFIGURATION SOURCES:
    // Clear default configuration providers (e.g., appsettings.json) and set up TOML support.
    // We prioritize 'appsettings.toml' and environment-specific overrides.
    builder.Configuration.Sources.Clear();
    builder.Configuration
        .AddTomlFile("appsettings.toml", optional: false, reloadOnChange: true)
        .AddTomlFile($"appsettings.{builder.Environment.EnvironmentName}.toml", optional: true, reloadOnChange: true)
        .AddEnvironmentVariables();

    // VAULT INTEGRATION:
    // Conditionally configure HashiCorp Vault if enabled in settings.
    // This provides secure secret management for sensitive configuration values.
    if (builder.Configuration.GetValue<bool>("Vault:Enabled"))
    {
        var vaultEndpoint = builder.Configuration["Vault:Url"];
        var vaultToken = builder.Configuration["Vault:Token"];

        // VALIDATION: Fail fast if Vault is enabled but misconfigured.
        if (string.IsNullOrEmpty(vaultEndpoint) || string.IsNullOrEmpty(vaultToken))
        {
            throw new InvalidOperationException("Vault is enabled, but Vault:Url or Vault:Token is not configured. Please check your appsettings.toml.");
        }

        builder.Configuration.AddVaultConfiguration(() => new VaultOptions(vaultEndpoint, vaultToken), "storia-lite/api", "secret");
    }

    // --- 1. Service Configuration (Dependency Injection) ---

    // OBSERVABILITY:
    // Register OpenTelemetry, Prometheus, and other monitoring services.
    builder.Services.AddObservabilityServices(builder.Configuration);

    // API & SWAGGER:
    // Register standard API services (Controllers, Endpoints) and Swagger generation.
    builder.Services.AddApiServices();

    // LAYER REGISTRATION:
    // Follows Clean Architecture by registering services from Application and Infrastructure layers.
    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    // SETTINGS BINDING:
    // Bind strong-typed settings classes from the configuration system.
    builder.Services.Configure<StorIA.Core.Application.Settings.SnapshotSettings>(builder.Configuration.GetSection("SnapshotSettings"));
    builder.Services.Configure<StorIA.Core.Application.Settings.ScriptingSettings>(builder.Configuration.GetSection("ScriptingSettings"));

    // MODULAR SERVICES:
    // Register modular components (Cache, Search, Messaging) based on configuration.
    // These extensions internally handle the logic to choose specific implementations (e.g., Redis vs Memory).
    builder.Services.AddConfiguredCache(builder.Configuration);
    builder.Services.AddConfiguredSearch(builder.Configuration);
    builder.Services.AddConfiguredMessageBroker(builder.Configuration);

    // DATABASE PROVIDER:
    // Configure the database provider based on the "DatabaseProvider" setting.
    // This allows switching between PostgreSQL, SQL Server, etc., without code changes.
    builder.Services.AddDatabaseProvider(builder.Configuration);

    // AUTHENTICATION & AUTHORIZATION:
    // Configure Identity, JWT, SAML, OIDC, and Policy-based authorization.
    builder.Services.AddConfiguredAuthenticationAndAuthorization(builder.Configuration);

    // WORKERS:
    // Register background services (HostedServices) for async processing (e.g., HRM calculations).
    builder.Services.AddHostedService<CalculateNetPayWorker>();
    builder.Services.AddHostedService<CreatePayrollJournalEntryWorker>();
    builder.Services.AddHostedService<GenerateBankFileWorker>();

    var app = builder.Build();

    // PATH BASE:
    // Reads the PathBase from configuration to correctly handle reverse proxy scenarios (e.g., behind Nginx/Ingress).
    // This ensures that Swagger UI and other path-sensitive components work correctly.
    var pathBase = app.Configuration.GetValue<string>("ApplicationSettings:PathBase");
    if (!string.IsNullOrEmpty(pathBase))
    {
        app.UsePathBase(pathBase);
        Log.Information("Using PathBase: {PathBase}", pathBase);
    }
    
    // --- 2. HTTP Request Pipeline Configuration ---

    // OBSERVABILITY MIDDLEWARE:
    // Starts the observability scope for the request.
    app.UseObservability();

    // EXCEPTION HANDLING:
    // Configure a global exception handler to return standardized JSON error responses.
    app.UseExceptionHandler(appError =>
    {
        appError.Run(async context =>
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";
            var contextFeature = context.Features.Get<IExceptionHandlerFeature>();
            if (contextFeature != null)
            {
                // ERROR DETAILS:
                // In development/release, provide detailed error messages including stack traces for debugging.
                // In production (implied else), use a generic message to avoid leaking sensitive info.
                // Note: This logic checks for specific environment names.
                var errorResponse = new
                {
                    StatusCode = context.Response.StatusCode,
                    Message = (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Release"))
                        ? $"Internal Server Error: {contextFeature.Error.Message} {contextFeature.Error.StackTrace}"
                        : "An unexpected error occurred. Please try again later."
                };
                await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
            }
        });
    });

    // SWAGGER UI:
    // Enable Swagger and Swagger UI for API testing and documentation.
    // Enabled in Development and Release environments.
    if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Release"))
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
            foreach (var description in provider.ApiVersionDescriptions)
            {
                options.SwaggerEndpoint($"/swagger/{description.GroupName}/swagger.json", description.GroupName.ToUpperInvariant());
            }
        });
    }

    // HTTPS REDIRECTION:
    // Force HTTPS for all requests.
    app.UseHttpsRedirection();

    // CORS:
    // Apply the "AllowAnyOrigin" policy defined in AddApiServices.
    app.UseCors("AllowAnyOrigin");

    // ROUTING:
    // Enable endpoint routing.
    app.UseRouting();

    // AUTHENTICATION:
    // Enable authentication middleware to validate credentials (JWT, Cookies, etc.).
    app.UseAuthentication();

    // AUTHORIZATION:
    // Enable authorization middleware to enforce access control policies.
    app.UseAuthorization();

    // CUSTOM MIDDLEWARE:
    // 1. TenantRoutingMiddleware: Resolves tenant context and home region.
    // 2. IdempotencyMiddleware: Enforces idempotency for specific endpoints.
    // 3. HmacValidationMiddleware: Validates HMAC signatures for webhooks.
    app.UseMiddleware<TenantRoutingMiddleware>();
    app.UseMiddleware<StorIA.API.Middleware.IdempotencyMiddleware>();
    app.UseMiddleware<StorIA.API.Middleware.HmacValidationMiddleware>();

    app.MapControllers();

    Log.Information("Application configured. Running...");

    // STARTUP:
    // Start the application and block the calling thread until the host shuts down.
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application failed to start.");

    // FATAL ERROR FEEDBACK:
    // Print the exception to the console to ensure visibility even if logging fails.
    Console.WriteLine("-----------------------------------");
    Console.WriteLine("Application failed to start (FATAL):");
    Console.WriteLine(ex.ToString());
    Console.WriteLine("-----------------------------------");
    throw;
}
finally
{
    // CLEANUP:
    // Ensure all logs are flushed before the process exits.
    Log.CloseAndFlush();
}

/// <summary>
/// Represents the entry point for the StorIA-LITE API application.
/// </summary>
/// <remarks>
/// This class is declared as partial to allow for integration testing using WebApplicationFactory.
/// </remarks>
public partial class Program { }
