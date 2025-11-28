using Xunit;
using Moq;
using StorIA.Infrastructure.Authorization;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Threading;
using Moq.Protected;
using System.Text.Json;
using System;
using System.Net;

namespace Infrastructure.Tests.Authorization
{
    public class OpaPolicyDecisionPointTests
    {
        private readonly Mock<IHttpClientFactory> _mockHttpClientFactory;
        private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
        private readonly Mock<ILogger<OpaPolicyDecisionPoint>> _mockLogger;
        private readonly OpaPolicyDecisionPoint _sut;

        public OpaPolicyDecisionPointTests()
        {
            _mockHttpClientFactory = new Mock<IHttpClientFactory>();
            _mockHttpMessageHandler = new Mock<HttpMessageHandler>();
            _mockLogger = new Mock<ILogger<OpaPolicyDecisionPoint>>();

            var client = new HttpClient(_mockHttpMessageHandler.Object);
            client.BaseAddress = new Uri("http://opa-server");
            _mockHttpClientFactory.Setup(f => f.CreateClient("OPA")).Returns(client);

            _sut = new OpaPolicyDecisionPoint(_mockHttpClientFactory.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task EvaluateAsync_WhenOpaAllows_ShouldReturnTrue()
        {
            // Arrange
            var request = new { Action = "read", Resource = "data" };
            var opaResponse = new { result = true };
            var responseMessage = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(JsonSerializer.Serialize(opaResponse))
            };

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(responseMessage);

            // Act
            var result = await _sut.EvaluateAsync(request);

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task EvaluateAsync_WhenOpaDenies_ShouldReturnFalse()
        {
            // Arrange
            var request = new { Action = "write", Resource = "data" };
            var opaResponse = new { result = false };
            var responseMessage = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(JsonSerializer.Serialize(opaResponse))
            };

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(responseMessage);

            // Act
            var result = await _sut.EvaluateAsync(request);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task EvaluateAsync_WhenOpaReturnsError_ShouldReturnFalseAndLog()
        {
            // Arrange
            var request = new { Action = "delete", Resource = "data" };
            var responseMessage = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.InternalServerError,
                Content = new StringContent("OPA Error")
            };

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(responseMessage);

            // Act
            var result = await _sut.EvaluateAsync(request);

            // Assert
            result.Should().BeFalse();
            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("OPA server returned an error")),
                    null,
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once
            );
        }

        [Fact]
        public async Task EvaluateAsync_WhenConnectionFails_ShouldReturnFalseAndLog()
        {
            // Arrange
            var request = new { Action = "admin", Resource = "system" };
            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .Throws(new HttpRequestException("Connection failed"));

            // Act
            var result = await _sut.EvaluateAsync(request);

            // Assert
            result.Should().BeFalse();
            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Failed to connect to OPA server")),
                    It.IsAny<HttpRequestException>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once
            );
        }
    }
}
