
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using StorIA.Api;

namespace StorIA.API.IntegrationTests
{
    public abstract class BaseIntegrationTests : IClassFixture<IntegrationTestWebAppFactory<Program>>
    {
        protected readonly IntegrationTestWebAppFactory<Program> _factory;
        protected readonly HttpClient _client;

        protected BaseIntegrationTests(IntegrationTestWebAppFactory<Program> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Test");
        }

        protected async Task<HttpResponseMessage> GetAsync(string url)
        {
            return await _client.GetAsync(url);
        }

        protected async Task<HttpResponseMessage> PostAsync<T>(string url, T content)
        {
            var json = JsonSerializer.Serialize(content);
            var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
            return await _client.PostAsync(url, stringContent);
        }

        protected async Task<HttpResponseMessage> PutAsync<T>(string url, T content)
        {
            var json = JsonSerializer.Serialize(content);
            var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
            return await _client.PutAsync(url, stringContent);
        }

        protected async Task<HttpResponseMessage> DeleteAsync(string url)
        {
            return await _client.DeleteAsync(url);
        }

        protected async Task<T> DeserializeResponse<T>(HttpResponseMessage response)
        {
            var stringResponse = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(stringResponse, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
    }
}
