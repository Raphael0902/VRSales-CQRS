using Xunit;
using Moq;
using StorIA.Infrastructure.Services;
using StorIA.Core.Domain.Entities;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Threading;
using Moq.Protected;
using System.Text.Json;
using System;
using System.Text;
using System.Security.Cryptography;

namespace Infrastructure.Tests.Services
{
    public class WebhookSenderTests
    {
        private readonly Mock<IHttpClientFactory> _mockHttpClientFactory;
        private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
        private readonly Mock<ILogger<WebhookSender>> _mockLogger;
        private readonly WebhookSender _sut;

        public WebhookSenderTests()
        {
            _mockHttpClientFactory = new Mock<IHttpClientFactory>();
            _mockHttpMessageHandler = new Mock<HttpMessageHandler>();
            _mockLogger = new Mock<ILogger<WebhookSender>>();

            var client = new HttpClient(_mockHttpMessageHandler.Object);
            _mockHttpClientFactory.Setup(f => f.CreateClient("WebhookClient")).Returns(client);

            _sut = new WebhookSender(_mockHttpClientFactory.Object, _mockLogger.Object);
        }

        private string ComputeHmacSha256(string data, string secret)
        {
            var encoding = new UTF8Encoding();
            var keyByte = encoding.GetBytes(secret);
            using var hmacsha256 = new HMACSHA256(keyByte);
            var messageBytes = encoding.GetBytes(data);
            var hashmessage = hmacsha256.ComputeHash(messageBytes);
            return BitConverter.ToString(hashmessage).Replace("-", "").ToLower();
        }

        [Fact]
        public async Task SendWebhookAsync_WhenSuccessful_ShouldSendCorrectRequestAndReturnSuccess()
        {
            // Arrange
            var subscription = new WebhookSubscription { TargetUrl = "https://example.com/webhook", Secret = "my-secret" };
            var payload = new { Event = "test.event", Data = "some-data" };
            var jsonPayload = JsonSerializer.Serialize(payload);
            var expectedSignature = ComputeHmacSha256(jsonPayload, subscription.Secret);

            _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req =>
                        req.Method == HttpMethod.Post &&
                        req.RequestUri == new Uri(subscription.TargetUrl) &&
                        req.Content.ReadAsStringAsync().Result == jsonPayload &&
                        req.Headers.GetValues("X-Stori-Signature").First() == expectedSignature
                    ),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = System.Net.HttpStatusCode.OK,
                    Content = new StringContent("Success")
                });

            // Act
            var (success, statusCode, responseBody) = await _sut.SendWebhookAsync(subscription, payload);

            // Assert
            success.Should().BeTrue();
            statusCode.Should().Be(200);
            responseBody.Should().Be("Success");
             _mockHttpMessageHandler.Protected().Verify(
                "SendAsync",
                Times.Once(),
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            );
        }

        [Fact]
        public async Task SendWebhookAsync_WhenFails_ShouldReturnFailure()
        {
            // Arrange
            var subscription = new WebhookSubscription { TargetUrl = "https://example.com/webhook", Secret = "my-secret" };
            var payload = new { Event = "test.event", Data = "some-data" };

             _mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = System.Net.HttpStatusCode.InternalServerError,
                    Content = new StringContent("Error")
                });

            // Act
            var (success, statusCode, responseBody) = await _sut.SendWebhookAsync(subscription, payload);

            // Assert
            success.Should().BeFalse();
            statusCode.Should().Be(500);
            responseBody.Should().Be("Error");
        }
    }
}
