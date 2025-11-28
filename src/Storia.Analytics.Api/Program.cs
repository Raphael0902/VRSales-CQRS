using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StorIA.Analytics.Api.Application.Abstractions;
using StorIA.Analytics.Api.Features.HRM.Queries;
using Storia.Analytics.Api.Infrastructure;
using StorIA.Analytics.Api.Infrastructure.Persistence;
using ClickHouse.Client.ADO;
using Microsoft.Extensions.Configuration;
using StorIA.Analytics.Api.Features;
using StorIA.Storia.Analytics.Api.Features.Losses;
using StorIA.Storia.Analytics.Api.Features.Procurement.Queries;
using Microsoft.AspNetCore.Http;

// ------------------------------------------------------------------------------------------------
// APPLICATION BUILDER CONFIGURATION
// ------------------------------------------------------------------------------------------------

var builder = WebApplication.CreateBuilder(args);

// SERVICES CONFIGURATION:
// Register core dependencies, infrastructure services, and the MediatR pipeline.

// Enable API exploration and Swagger generation for documentation.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register MediatR:
// Scans the assembly containing GetHeadcountQuery to automatically register all Requests and Handlers.
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(GetHeadcountQuery).Assembly));

// INFRASTRUCTURE REGISTRATION:
// Bind the abstract IAnalyticsRepository to the concrete ClickHouse implementation.
builder.Services.AddScoped<IAnalyticsRepository, ClickHouseAnalyticsRepository>();

// Register ClickHouse Connection:
// Resolves the connection string from configuration and provides a scoped connection instance.
builder.Services.AddScoped(_ =>
{
    var connectionString = builder.Configuration.GetConnectionString("ClickHouse");
    // Ensure the connection string is valid or throw an informative exception in a real scenario.
    return new ClickHouseConnection(connectionString);
});

// CACHING CONFIGURATION:
// Configure Redis as the distributed cache provider.
// This is essential for the CachingPipelineBehavior to function.
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "Storia.Analytics.Api:";
});

// PIPELINE BEHAVIORS:
// Register the generic caching behavior to intercept cacheable queries.
// This runs before the handler is executed.
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(CachingPipelineBehavior<,>));

// ------------------------------------------------------------------------------------------------
// REQUEST PIPELINE CONFIGURATION
// ------------------------------------------------------------------------------------------------

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Enable Swagger UI in development for easy API testing.
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ------------------------------------------------------------------------------------------------
// MINIMAL API ENDPOINTS
// ------------------------------------------------------------------------------------------------

// HRM: Headcount
// Retrieves headcount statistics based on query parameters.
app.MapGet("/api/hrm/headcount", async (IMediator mediator, [AsParameters] GetHeadcountQuery query) =>
{
    var result = await mediator.Send(query);
    return Results.Ok(result);
})
.WithName("GetHeadcount")
.WithOpenApi(operation => new(operation)
{
    Summary = "Retrieve Headcount Statistics",
    Description = "Returns a list of headcount metrics filtered by department, location, and date."
});

// HRM: Labor Cost
// Retrieves labor cost analysis.
app.MapGet("/api/hrm/labor-cost", async (IMediator mediator, [AsParameters] GetLaborCostQuery query) =>
{
    var result = await mediator.Send(query);
    return Results.Ok(result);
})
.WithName("GetLaborCost")
.WithOpenApi(operation => new(operation)
{
    Summary = "Retrieve Labor Costs",
    Description = "Returns labor cost breakdowns filtered by cost center and period."
});

// LOSSES: Summary
// Retrieves loss summary data.
app.MapGet("/api/losses/summary", async (IMediator mediator, [AsParameters] GetLossSummaryQuery query) =>
{
    var result = await mediator.Send(query);
    return Results.Ok(result);
})
.WithName("GetLossSummary")
.WithOpenApi(operation => new(operation)
{
    Summary = "Retrieve Loss Summary",
    Description = "Returns a summary of losses within a specified date range."
});

// PROCUREMENT: Payables Aging
// Retrieves accounts payable aging report.
app.MapGet("/api/procurement/payables-aging", async (IMediator mediator, [AsParameters] GetPayablesAgingQuery query) =>
{
    var result = await mediator.Send(query);
    return Results.Ok(result);
})
.WithName("GetPayablesAging")
.WithOpenApi(operation => new(operation)
{
    Summary = "Retrieve Payables Aging",
    Description = "Returns accounts payable aging buckets (e.g., 0-30 days, 30-60 days)."
});

// PROCUREMENT: Spend Analysis
// Retrieves spend analysis data.
app.MapGet("/api/procurement/spend-analysis", async (IMediator mediator, [AsParameters] GetSpendAnalysisQuery query) =>
{
    var result = await mediator.Send(query);
    return Results.Ok(result);
})
.WithName("GetSpendAnalysis")
.WithOpenApi(operation => new(operation)
{
    Summary = "Retrieve Spend Analysis",
    Description = "Returns procurement spend analysis filtered by date range."
});

app.Run();

/// <summary>
/// Entry point for the integration tests.
/// </summary>
public partial class Program { }
