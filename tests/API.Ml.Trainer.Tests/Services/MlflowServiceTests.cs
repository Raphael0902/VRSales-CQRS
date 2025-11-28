using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Amazon.S3;
using API.Ml.Trainer.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.ML;
using Microsoft.ML.Data;
using Moq;
using Moq.Protected;
using Xunit;
using System;

namespace API.Ml.Trainer.Tests.Services
{
    public class MlflowServiceTests
    {
        private readonly Mock<HttpMessageHandler> _handlerMock;
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly Mock<IAmazonS3> _s3ClientMock;
        private readonly MlflowService _mlflowService;
        private readonly CalibratedBinaryClassificationMetrics _dummyMetrics;

        public MlflowServiceTests()
        {
            _handlerMock = new Mock<HttpMessageHandler>();
            _httpClient = new HttpClient(_handlerMock.Object) { BaseAddress = new Uri("http://fake-mlflow:5000") };

            var inMemorySettings = new Dictionary<string, string> { {"MLFLOW_TRACKING_URI", "http://fake-mlflow:5000"} };
            _configuration = new ConfigurationBuilder().AddInMemoryCollection(inMemorySettings).Build();

            _s3ClientMock = new Mock<IAmazonS3>();
            _mlflowService = new MlflowService(_httpClient, _configuration, _s3ClientMock.Object);

            // Create a reusable dummy metrics object
            var mlContext = new MLContext();
            var data = mlContext.Data.LoadFromEnumerable(new[]
            {
                new OrderData { OrderAmount = 1, IsFraud = true },
                new OrderData { OrderAmount = 2, IsFraud = false }
            });
            var pipeline = mlContext.Transforms.Concatenate("Features", "OrderAmount").Append(mlContext.BinaryClassification.Trainers.FastTree());
            var model = pipeline.Fit(data);
            var predictions = model.Transform(data);
            _dummyMetrics = mlContext.BinaryClassification.Evaluate(predictions);
        }

        private void SetupMockHttpResponse(string requestUriContains, HttpStatusCode statusCode, string content)
        {
            _handlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.RequestUri.ToString().Contains(requestUriContains)),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage { StatusCode = statusCode, Content = new StringContent(content) });
        }

        private void SetupCompleteSuccessfulMock()
        {
            SetupMockHttpResponse("/api/2.0/mlflow/experiments/list", HttpStatusCode.OK, "{'experiments': [{'name': 'Fraud Detection', 'experiment_id': '123'}]}");
            SetupMockHttpResponse("/api/2.0/mlflow/runs/create", HttpStatusCode.OK, "{'run': {'info': {'run_id': 'run1'}}}");
            SetupMockHttpResponse("/api/2.0/mlflow/runs/log-metric", HttpStatusCode.OK, "{}");
            SetupMockHttpResponse("/api/2.0/mlflow/runs/log-param", HttpStatusCode.OK, "{}");
            SetupMockHttpResponse("/api/2.0/mlflow/artifacts/list", HttpStatusCode.OK, "{'root_uri': 's3://mlflow/'}");
            SetupMockHttpResponse("/api/2.0/mlflow/registered-models/create", HttpStatusCode.OK, "{}");
            SetupMockHttpResponse("/api/2.0/mlflow/model-versions/create", HttpStatusCode.OK, "{'model_version': {'version': '1'}}");
        }

        [Fact]
        public async Task GetOrCreateExperimentAsync_ShouldReturnExistingExperimentId()
        {
            // Arrange
            SetupCompleteSuccessfulMock();

            // Act
            await _mlflowService.LogToMlflowAsync(_dummyMetrics);

            // Assert: Verify that a new experiment was NOT created
            _handlerMock.Protected().Verify(
                "SendAsync",
                Times.Never(),
                ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Post && req.RequestUri.ToString().Contains("experiments/create")),
                ItExpr.IsAny<CancellationToken>());
        }

        [Fact]
        public async Task GetOrCreateExperimentAsync_ShouldCreateNewExperiment_WhenNotFound()
        {
            // Arrange
            SetupMockHttpResponse("/api/2.0/mlflow/experiments/list", HttpStatusCode.OK, "{'experiments': []}");
            SetupMockHttpResponse("/api/2.0/mlflow/experiments/create", HttpStatusCode.OK, "{'experiment_id': '456'}");
            SetupMockHttpResponse("/api/2.0/mlflow/runs/create", HttpStatusCode.OK, "{'run': {'info': {'run_id': 'run1'}}}");
            SetupMockHttpResponse("/api/2.0/mlflow/runs/log-metric", HttpStatusCode.OK, "{}");
            SetupMockHttpResponse("/api/2.0/mlflow/runs/log-param", HttpStatusCode.OK, "{}");
            SetupMockHttpResponse("/api/2.0/mlflow/artifacts/list", HttpStatusCode.OK, "{'root_uri': 's3://mlflow/'}");
            SetupMockHttpResponse("/api/2.0/mlflow/registered-models/create", HttpStatusCode.OK, "{}");
            SetupMockHttpResponse("/api/2.0/mlflow/model-versions/create", HttpStatusCode.OK, "{'model_version': {'version': '1'}}");


            // Act
            await _mlflowService.LogToMlflowAsync(_dummyMetrics);

            // Assert
             _handlerMock.Protected().Verify(
                "SendAsync",
                Times.Once(),
                ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Post && req.RequestUri.ToString().Contains("experiments/create")),
                ItExpr.IsAny<CancellationToken>());
        }

        [Theory]
        [InlineData("experiments/create")]
        [InlineData("runs/create")]
        [InlineData("runs/log-metric")]
        [InlineData("runs/log-param")]
        [InlineData("registered-models/create")]
        [InlineData("model-versions/create")]
        public async Task LogToMlflowAsync_ShouldThrowHttpRequestException_OnApiFailure(string failingEndpoint)
        {
            // Arrange
            SetupMockHttpResponse("/api/2.0/mlflow/experiments/list", HttpStatusCode.OK, "{'experiments': []}");
            SetupMockHttpResponse("/api/2.0/mlflow/experiments/create", failingEndpoint == "experiments/create" ? HttpStatusCode.InternalServerError : HttpStatusCode.OK, "{'experiment_id': '456'}");
            SetupMockHttpResponse("/api/2.0/mlflow/runs/create", failingEndpoint == "runs/create" ? HttpStatusCode.InternalServerError : HttpStatusCode.OK, "{'run': {'info': {'run_id': 'run1'}}}");
            SetupMockHttpResponse("/api/2.0/mlflow/runs/log-metric", failingEndpoint == "runs/log-metric" ? HttpStatusCode.InternalServerError : HttpStatusCode.OK, "{}");
            SetupMockHttpResponse("/api/2.0/mlflow/runs/log-param", failingEndpoint == "runs/log-param" ? HttpStatusCode.InternalServerError : HttpStatusCode.OK, "{}");
            SetupMockHttpResponse("/api/2.0/mlflow/artifacts/list", HttpStatusCode.OK, "{'root_uri': 's3://mlflow/'}");
            SetupMockHttpResponse("/api/2.0/mlflow/registered-models/create", failingEndpoint == "registered-models/create" ? HttpStatusCode.InternalServerError : HttpStatusCode.OK, "{}");
            SetupMockHttpResponse("/api/2.0/mlflow/model-versions/create", failingEndpoint == "model-versions/create" ? HttpStatusCode.InternalServerError : HttpStatusCode.OK, "{'model_version': {'version': '1'}}");

            // Act & Assert
            await Assert.ThrowsAsync<HttpRequestException>(() => _mlflowService.LogToMlflowAsync(_dummyMetrics));
        }

        [Theory]
        [InlineData("{'experiments': []}", "experiments/create", "{'NO_experiment_id': '456'}")] // Missing experiment_id
        [InlineData("{'experiments': [{'name': 'Fraud Detection', 'experiment_id': '123'}]}", "runs/create", "{'run': {'info': {'NO_run_id': 'run1'}}}")] // Missing run_id
        [InlineData("{'experiments': [{'name': 'Fraud Detection', 'experiment_id': '123'}]}", "model-versions/create", "{'model_version': {'NO_version': '1'}}")] // Missing version
        public async Task LogToMlflowAsync_ShouldThrowInvalidOperationException_OnMalformedJsonResponse(string listExpContent, string createEndpoint, string createContent)
        {
            // Arrange
            SetupCompleteSuccessfulMock(); // Start with a fully successful mock setup
            // Now, override the specific endpoint that should return malformed data
            SetupMockHttpResponse(createEndpoint, HttpStatusCode.OK, createContent);

            // If the experiment list is different for a particular scenario
            if (listExpContent != "{'experiments': [{'name': 'Fraud Detection', 'experiment_id': '123'}]}")
            {
                SetupMockHttpResponse("/api/2.0/mlflow/experiments/list", HttpStatusCode.OK, listExpContent);
            }

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _mlflowService.LogToMlflowAsync(_dummyMetrics));
        }

        [Fact]
        public async Task CreateRegisteredModelAsync_ShouldNotThrow_WhenModelAlreadyExists()
        {
            // Arrange
            SetupCompleteSuccessfulMock(); // Start with a success path
            // Override the specific endpoint to throw the expected exception
            var httpException = new HttpRequestException("some error RESOURCE_ALREADY_EXISTS more text");
            _handlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.RequestUri.ToString().Contains("registered-models/create")),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ThrowsAsync(httpException);

            // Act
            await _mlflowService.LogToMlflowAsync(_dummyMetrics);

            // Assert: No exception should be thrown, as the catch block is expected to handle this.
            // If an exception was thrown, the test would fail here.
        }
    }
}
