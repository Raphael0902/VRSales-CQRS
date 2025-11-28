using System.Net;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using StorIA.Core.Domain.Enums;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class ScriptingIntegrationTests
    {
        private readonly HttpClient _client;

        public ScriptingIntegrationTests()
        {
            _client = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:8080")
            };
        }

        private async Task<(HttpStatusCode, JsonElement)> ExecuteScript(ScriptLanguage language, string code)
        {
            var request = new
            {
                Language = language,
                Code = code,
                Context = new { testValue = 123 }
            };

            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            var response = await _client.PostAsync("/api/scripts/execute", content);
            var responseString = await response.Content.ReadAsStringAsync();
            var jsonResponse = JsonSerializer.Deserialize<JsonElement>(responseString);

            return (response.StatusCode, jsonResponse);
        }

        [Theory]
        [InlineData(ScriptLanguage.JavaScript, "function handle(ctx) { return 'Success from JS'; }")]
        [InlineData(ScriptLanguage.Python, "def handle(ctx): return 'Success from Python'")]
        public async Task Execute_Successful_Scripts(ScriptLanguage language, string code)
        {
            var (statusCode, json) = await ExecuteScript(language, code);

            statusCode.Should().Be(HttpStatusCode.OK);
            json.GetProperty("succeeded").GetBoolean().Should().BeTrue();
            json.GetProperty("returnValue").GetString().Should().NotBeNullOrEmpty();
        }

        [Theory]
        [InlineData(ScriptLanguage.JavaScript, "function handle(ctx) { System.IO.File.ReadAllText('//etc/passwd'); }")]
        [InlineData(ScriptLanguage.Python, "def handle(ctx): import os")]
        public async Task Execute_Sandbox_Failing_Scripts(ScriptLanguage language, string code)
        {
            var (statusCode, json) = await ExecuteScript(language, code);

            statusCode.Should().Be(HttpStatusCode.BadRequest);
            json.GetProperty("succeeded").GetBoolean().Should().BeFalse();
            json.GetProperty("errorMessage").GetString().Should().NotBeNullOrEmpty();
        }
    }
}
