using System;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;

using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;

namespace StorIA.Infrastructure.Services
{
    /// <summary>
    /// Implements the <see cref="IWebhookSender"/> interface to deliver event notifications to external subscribers.
    /// Incorporates security best practices like HMAC signing and structured logging.
    /// </summary>
    public class WebhookSender : IWebhookSender
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<WebhookSender> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="WebhookSender"/>.
        /// </summary>
        /// <param name="httpClientFactory">Factory for creating named HttpClient instances.</param>
        /// <param name="logger">Logger for delivery telemetry.</param>
        public WebhookSender(IHttpClientFactory httpClientFactory, ILogger<WebhookSender> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        /// <summary>
        /// Asynchronously sends a webhook payload to the subscriber's target URL.
        /// </summary>
        /// <param name="subscription">The subscription details, including target URL and signing secret.</param>
        /// <param name="payload">The event data to be serialized and sent.</param>
        /// <returns>
        /// A tuple containing:
        /// <list type="bullet">
        /// <item><b>success:</b> Boolean indicating if the delivery succeeded (2xx status).</item>
        /// <item><b>statusCode:</b> The HTTP status code returned by the receiver.</item>
        /// <item><b>responseBody:</b> The content of the receiver's response (useful for debugging).</item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// <para>
        /// <b>Security:</b>
        /// Every request includes an `X-Stori-Signature` header containing an HMAC-SHA256 hash of the payload,
        /// keyed with the subscription's shared secret. This allows the receiver to verify authenticity.
        /// </para>
        /// </remarks>
        public async Task<(bool success, int statusCode, string responseBody)> SendWebhookAsync(WebhookSubscription subscription, object payload)
        {
            var client = _httpClientFactory.CreateClient("WebhookClient");
            var jsonPayload = JsonSerializer.Serialize(payload);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Post, subscription.TargetUrl)
            {
                Content = content
            };

            // Sign the payload
            var signature = ComputeHmacSha256(jsonPayload, subscription.Secret);
            request.Headers.Add("X-Stori-Signature", signature);

            _logger.LogInformation("Sending webhook for event {EventType} to {TargetUrl}", payload.GetType().Name, subscription.TargetUrl);

            var response = await client.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Webhook delivery failed with status code {StatusCode} for event {EventType} to {TargetUrl}", response.StatusCode, payload.GetType().Name, subscription.TargetUrl);
            }
            else
            {
                _logger.LogInformation("Webhook for event {EventType} delivered successfully to {TargetUrl}", payload.GetType().Name, subscription.TargetUrl);
            }

            return (response.IsSuccessStatusCode, (int)response.StatusCode, responseBody);
        }

        /// <summary>
        /// Computes the HMAC-SHA256 signature for the given data using the provided secret.
        /// </summary>
        /// <param name="data">The request body content.</param>
        /// <param name="secret">The shared secret key.</param>
        /// <returns>A hexadecimal string representation of the hash.</returns>
        private string ComputeHmacSha256(string data, string secret)
        {
            var encoding = new UTF8Encoding();
            var keyByte = encoding.GetBytes(secret);
            using var hmacsha256 = new HMACSHA256(keyByte);
            var messageBytes = encoding.GetBytes(data);
            var hashmessage = hmacsha256.ComputeHash(messageBytes);
            return BitConverter.ToString(hashmessage).Replace("-", "").ToLower();
        }
    }
}
