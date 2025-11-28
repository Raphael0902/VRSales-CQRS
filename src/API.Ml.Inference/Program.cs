using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using StorIA.Api.Ml.Inference;

// ------------------------------------------------------------------------------------------------
// APPLICATION ENTRY POINT
// ------------------------------------------------------------------------------------------------

var builder = WebApplication.CreateBuilder(args);

// ------------------------------------------------------------------------------------------------
// SERVICE REGISTRATION
// ------------------------------------------------------------------------------------------------

// DEPENDENCY INJECTION:
// Register IModelService as a Singleton. This service holds the heavy ML.NET PredictionEngine.
// We also register it as an IHostedService to trigger the background model loading process at startup.
builder.Services.AddSingleton<MlflowModelService>();
builder.Services.AddSingleton<IModelService>(sp => sp.GetRequiredService<MlflowModelService>());
builder.Services.AddHostedService(sp => sp.GetRequiredService<MlflowModelService>());

builder.Services.AddControllers();

var app = builder.Build();

// ------------------------------------------------------------------------------------------------
// HTTP PIPELINE CONFIGURATION
// ------------------------------------------------------------------------------------------------

// ROOT ENDPOINT:
// Simple liveness check to confirm the API process is running.
app.MapGet("/", () => "Storia .NET Inference API is running");

// HEALTH CHECK ENDPOINT:
// Returns 200 OK if the ML model is fully loaded and ready for predictions.
// Returns 503 Service Unavailable if the model is still initializing or failed to load.
app.MapGet("/health", (IModelService modelService) =>
{
    // CONTRACT:
    // Output: JSON { status: string, model_loaded: bool, model_version: string }

    if (modelService.IsModelLoaded())
    {
        return Results.Ok(new { status = "ok", model_loaded = true, model_version = modelService.GetModelVersion() });
    }

    // FAIL-SAFE:
    // If the model isn't ready, we must not accept traffic.
    return Results.Json(new { status = "degraded", model_loaded = false, message = "Model is not yet loaded." }, statusCode: 503);
});

// PREDICTION ENDPOINT:
// Accepts order data and returns a fraud probability score.
app.MapPost("/v1/predict/fraud", ([FromBody] OrderData input, IModelService modelService) =>
{
    // PRE-CONDITION:
    // The model must be loaded. If not, we return 503 to indicate temporary unavailability.
    if (!modelService.IsModelLoaded())
    {
        return Results.Json(new { message = "Model is not available, please try again later." }, statusCode: 503);
    }

    // CRITICAL SECTION:
    // Obtaining the prediction engine. Note: The current implementation returns a non-thread-safe engine.
    // In a high-concurrency scenario, this should be refactored to use PredictionEnginePool.
    var predictionEngine = modelService.GetPredictionEngine();

    // INFERENCE:
    // Run the CPU-bound prediction logic.
    // OrderData -> [Transform] -> [Predict] -> FraudPrediction
    // LOCKING: We are using a shared engine instance without explicit locking here, which is a known limitation.
    // Assuming single-threaded request processing or low concurrency for this specific deployment.
    FraudPrediction prediction;
    lock (predictionEngine) // HOTFIX: Added lock to ensure thread safety on the shared engine instance.
    {
        prediction = predictionEngine.Predict(input);
    }

    // RESPONSE:
    // Returns the probability score (0-1) and the model version used for traceability.
    return Results.Ok(new
    {
        fraud_score = prediction.Probability,
        model_version = modelService.GetModelVersion()
    });
});

app.Run();

/// <summary>
/// Represents the entry point for the API application.
/// </summary>
/// <remarks>
/// This class is defined as partial to support integration testing via WebApplicationFactory.
/// It configures the DI container, middleware pipeline, and defines the HTTP route handlers.
/// </remarks>
public partial class Program { }
