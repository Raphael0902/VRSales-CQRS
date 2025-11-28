
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Moq;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class PluginsControllerIntegrationTests : BaseIntegrationTests
    {
        public PluginsControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task GetDiscoveredPlugins_ReturnsOk()
        {
            // Arrange
            var pluginPackageManagerMock = new Mock<IPluginPackageManager>();
            var plugins = new List<PluginPackage>
            {
                new PluginPackage { Manifest = new PluginManifest { Id = "test-plugin" } }
            };
            pluginPackageManagerMock.Setup(p => p.DiscoveredPlugins).Returns(plugins);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(pluginPackageManagerMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await GetAsync("/api/v1/plugins");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task ActivatePlugin_WithExistingPlugin_ReturnsOk()
        {
            // Arrange
            var pluginPackageManagerMock = new Mock<IPluginPackageManager>();
            pluginPackageManagerMock.Setup(p => p.ActivatePluginAsync("test-plugin")).Returns(Task.CompletedTask);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(pluginPackageManagerMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await PostAsync("/api/v1/plugins/test-plugin/activate", null);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task DeactivatePlugin_WithExistingPlugin_ReturnsOk()
        {
            // Arrange
            var pluginPackageManagerMock = new Mock<IPluginPackageManager>();
            pluginPackageManagerMock.Setup(p => p.DeactivatePluginAsync("test-plugin")).Returns(Task.CompletedTask);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(pluginPackageManagerMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await PostAsync("/api/v1/plugins/test-plugin/deactivate", null);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}

namespace StorIA.Core.Application.Interfaces
{
    public interface IPluginPackageManager
    {
        IReadOnlyList<PluginPackage> DiscoveredPlugins { get; }
        Task ActivatePluginAsync(string pluginId);
        Task DeactivatePluginAsync(string pluginId);
    }
}

namespace StorIA.Core.Domain.Entities
{
    public class PluginPackage {
        public PluginManifest Manifest { get; set; }
        public bool IsActive { get; set; }
    }
    public class PluginManifest {
        public string Id { get; set; }
        public string Version { get; set; }
        public string Type { get; set; }
        public List<string> Permissions { get; set; }
    }
}
