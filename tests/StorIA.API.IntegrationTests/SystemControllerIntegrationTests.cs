
using System.Net;
using System.Threading.Tasks;
using Moq;
using StorIA.Infrastructure.Services;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class SystemControllerIntegrationTests : BaseIntegrationTests
    {
        public SystemControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task GetVersion_ReturnsOk()
        {
            // Act
            var response = await GetAsync("/api/v1/System/version");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var version = await DeserializeResponse<dynamic>(response);
            Assert.NotNull(version.GetProperty("version").GetString());
        }

        [Fact]
        public async Task GetUpdateStatus_ReturnsOk()
        {
            // Arrange
            var updateCheckServiceMock = new Mock<UpdateCheckService>();
            var updateStatus = new { Status = "Up to date" };
            updateCheckServiceMock.Setup(s => s.GetUpdateStatusAsync()).ReturnsAsync(updateStatus);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(updateCheckServiceMock.Object); });
            }).CreateClient();

            // Act
            var response = await client.GetAsync("/api/v1/System/update-status");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}

namespace StorIA.Infrastructure.Services
{
    public class UpdateCheckService
    {
        public virtual Task<object> GetUpdateStatusAsync()
        {
            return Task.FromResult<object>(new { Status = "Up to date" });
        }
    }
}
