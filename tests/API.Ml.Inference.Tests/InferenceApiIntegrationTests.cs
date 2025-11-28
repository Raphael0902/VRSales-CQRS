using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Threading.Tasks;
using StorIA.Api.Ml.Inference;
using System.Linq;
using Microsoft.ML;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

public class InferenceApiIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly Mock<IModelService> _mockModelService;

    public InferenceApiIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _mockModelService = factory.MockModelService;
    }

    [Fact]
    public async Task Health_WhenModelIsLoaded_ReturnsOk()
    {
        // Arrange
        _mockModelService.Setup(s => s.IsModelLoaded()).Returns(true);
        _mockModelService.Setup(s => s.GetModelVersion()).Returns("test-version");
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/health");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadFromJsonAsync<HealthCheckResponse>();
        Assert.NotNull(content);
        Assert.Equal("ok", content.Status);
    }

    [Fact]
    public async Task Health_WhenModelIsNotLoaded_ReturnsDegraded()
    {
        // Arrange
        _mockModelService.Setup(s => s.IsModelLoaded()).Returns(false);
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/health");

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.ServiceUnavailable, response.StatusCode);
        var content = await response.Content.ReadFromJsonAsync<HealthCheckResponse>();
        Assert.NotNull(content);
        Assert.Equal("degraded", content.Status);
    }

    [Fact]
    public async Task Predict_WhenModelIsLoaded_ReturnsPrediction()
    {
        // Arrange
        var mlContext = new MLContext();
        var predictionEngine = mlContext.Model.CreatePredictionEngine<OrderData, FraudPrediction>(mlContext.Model.Load("FakeModel.zip", out _));

        _mockModelService.Setup(s => s.IsModelLoaded()).Returns(true);
        _mockModelService.Setup(s => s.GetModelVersion()).Returns("test-version");
        _mockModelService.Setup(s => s.GetPredictionEngine()).Returns(predictionEngine);

        var client = _factory.CreateClient();
        var orderData = new OrderData { OrderAmount = 100f };

        // Act
        var response = await client.PostAsJsonAsync("/v1/predict/fraud", orderData);

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadFromJsonAsync<PredictionResponse>();
        Assert.NotNull(content);
        Assert.Equal("test-version", content.ModelVersion);
    }

    [Fact]
    public async Task Predict_WhenModelIsNotLoaded_ReturnsServiceUnavailable()
    {
        // Arrange
        _mockModelService.Setup(s => s.IsModelLoaded()).Returns(false);
        var client = _factory.CreateClient();
        var orderData = new OrderData { OrderAmount = 100f };

        // Act
        var response = await client.PostAsJsonAsync("/v1/predict/fraud", orderData);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    [Fact]
    public async Task Predict_WhenRequestBodyIsInvalid_ReturnsBadRequest()
    {
        // Arrange
        _mockModelService.Setup(s => s.IsModelLoaded()).Returns(true);
        var client = _factory.CreateClient();
        var malformedJson = new StringContent("{ \"orderAmount\": \"not a float\" }", System.Text.Encoding.UTF8, "application/json");

        // Act
        var response = await client.PostAsync("/v1/predict/fraud", malformedJson);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }
}

internal class PredictionResponse
{
    [JsonPropertyName("model_version")]
    public string ModelVersion { get; set; }
    [JsonPropertyName("fraud_score")]
    public float FraudScore { get; set; }
}

internal class HealthCheckResponse
{
    public string Status { get; set; }
    public bool ModelLoaded { get; set; }
    public string ModelVersion { get; set; }
}

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    public Mock<IModelService> MockModelService { get; } = new Mock<IModelService>();

    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            // Remove all real IHostedService registrations
            var hostedServices = services.Where(d => d.ServiceType == typeof(IHostedService)).ToList();
            foreach (var service in hostedServices)
            {
                services.Remove(service);
            }

            // Add our mock and a no-op hosted service
            services.AddSingleton(MockModelService.Object);
            services.AddSingleton<IHostedService, NoOpHostedService>();
        });
    }
}

// A dummy hosted service that does nothing.
public class NoOpHostedService : IHostedService
{
    public Task StartAsync(System.Threading.CancellationToken cancellationToken) => Task.CompletedTask;
    public Task StopAsync(System.Threading.CancellationToken cancellationToken) => Task.CompletedTask;
}
