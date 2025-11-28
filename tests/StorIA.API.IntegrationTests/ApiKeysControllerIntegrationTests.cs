
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc.Testing;

using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class ApiKeysControllerIntegrationTests : BaseIntegrationTests
    {
        public ApiKeysControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task PostApiKey_CreatesAndReturnsApiKey()
        {
            // Arrange
            var request = new { Description = "Test Key" };

            // Act
            var response = await PostAsync("/api/apikeys", request);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var apiKey = await DeserializeResponse<ApiKey>(response);
            Assert.NotNull(apiKey);
            Assert.Equal("Test Key", apiKey.Description);
            Assert.False(string.IsNullOrEmpty(apiKey.Key));
        }

        [Fact]
        public async Task GetApiKeys_ReturnsAllApiKeys()
        {
            // Arrange
            await PostAsync("/api/apikeys", new { Description = "Key 1" });
            await PostAsync("/api/apikeys", new { Description = "Key 2" });

            // Act
            var response = await GetAsync("/api/apikeys");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var apiKeys = await DeserializeResponse<List<ApiKey>>(response);
            Assert.NotNull(apiKeys);
            Assert.True(apiKeys.Count >= 2);
        }

        [Fact]
        public async Task GetApiKey_WithExistingId_ReturnsApiKey()
        {
            // Arrange
            var createResponse = await PostAsync("/api/apikeys", new { Description = "Get Me" });
            var createdApiKey = await DeserializeResponse<ApiKey>(createResponse);

            // Act
            var response = await GetAsync($"/api/apikeys/{createdApiKey.Id}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var apiKey = await DeserializeResponse<ApiKey>(response);
            Assert.NotNull(apiKey);
            Assert.Equal(createdApiKey.Id, apiKey.Id);
        }

        [Fact]
        public async Task GetApiKey_WithNonExistentId_ReturnsNotFound()
        {
            // Act
            var response = await GetAsync("/api/apikeys/99999");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task DeleteApiKey_WithExistingId_ReturnsNoContent()
        {
            // Arrange
            var createResponse = await PostAsync("/api/apikeys", new { Description = "Delete Me" });
            var createdApiKey = await DeserializeResponse<ApiKey>(createResponse);

            // Act
            var deleteResponse = await DeleteAsync($"/api/apikeys/{createdApiKey.Id}");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

            // Verify
            var getResponse = await GetAsync($"/api/apikeys/{createdApiKey.Id}");
            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        }

        [Fact]
        public async Task DeleteApiKey_WithNonExistentId_ReturnsNotFound()
        {
            // Act
            var response = await DeleteAsync("/api/apikeys/99999");

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task ApiKeyEndpoints_WithoutAdminRole_ReturnsUnauthorized()
        {
            // Arrange
            var client = _factory.CreateClient(); // No auth header

            // Act
            var getResponse = await client.GetAsync("/api/apikeys");
            var postResponse = await client.PostAsync("/api/apikeys", null);
            var deleteResponse = await client.DeleteAsync("/api/apikeys/1");

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, getResponse.StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, postResponse.StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, deleteResponse.StatusCode);
        }

        [Fact]
        public async Task GeneratedApiKey_IsBase64AndReasonablyRandom()
        {
            // Arrange
            var request = new { Description = "Randomness Test" };

            // Act
            var response = await PostAsync("/api/apikeys", request);
            var apiKey = await DeserializeResponse<ApiKey>(response);

            // Assert
            Assert.NotNull(apiKey.Key);
            var keyBytes = Convert.FromBase64String(apiKey.Key);
            Assert.Equal(32, keyBytes.Length); // 256 bits

            // Check for non-zero bytes to ensure it's not a blank key
            Assert.True(keyBytes.Any(b => b != 0));
        }

        public class ApiKey
        {
            public int Id { get; set; }
            public string Key { get; set; }
            public string Description { get; set; }
        }
    }
}
