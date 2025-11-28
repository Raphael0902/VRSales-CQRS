
using System;
using System.Net;
using System.Threading.Tasks;
using Moq;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class MovementsControllerIntegrationTests : BaseIntegrationTests
    {
        public MovementsControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task RegisterCheckout_WithValidRequest_ReturnsAccepted()
        {
            // Arrange
            var movementServiceMock = new Mock<IMovementService>();
            movementServiceMock.Setup(s => s.RegisterCheckoutAsync(It.IsAny<RegisterMovementRequestDto>()))
                               .Returns(Task.CompletedTask);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(movementServiceMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var request = new RegisterMovementRequestDto { ItemId = Guid.NewGuid(), UserId = Guid.NewGuid() };

            // Act
            var response = await PostAsync("/api/v1/Movements/checkout", request);

            // Assert
            Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        }

        [Fact]
        public async Task RegisterCheckIn_WithValidRequest_ReturnsAccepted()
        {
            // Arrange
            var movementServiceMock = new Mock<IMovementService>();
            movementServiceMock.Setup(s => s.RegisterCheckInAsync(It.IsAny<RegisterMovementRequestDto>()))
                               .Returns(Task.CompletedTask);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(movementServiceMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var request = new RegisterMovementRequestDto { ItemId = Guid.NewGuid(), UserId = Guid.NewGuid() };

            // Act
            var response = await PostAsync("/api/v1/Movements/checkin", request);

            // Assert
            Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        }

        [Fact]
        public async Task GetMovementsByItem_ReturnsOk()
        {
            // Arrange
            var movementServiceMock = new Mock<IMovementService>();
             movementServiceMock.Setup(s => s.GetMovementsByItemIdAsync(It.IsAny<Guid>()))
                               .ReturnsAsync(new System.Collections.Generic.List<MovementDto>());

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(movementServiceMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            // Act
            var response = await GetAsync($"/api/v1/Movements/by-item/{Guid.NewGuid()}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}

namespace StorIA.Core.Application.Interfaces
{
    public interface IMovementService
    {
        Task RegisterCheckoutAsync(RegisterMovementRequestDto request);
        Task RegisterCheckInAsync(RegisterMovementRequestDto request);
        Task<System.Collections.Generic.IEnumerable<MovementDto>> GetMovementsByItemIdAsync(Guid itemId);
        Task<System.Collections.Generic.IEnumerable<MovementDto>> GetMovementsByUserIdAsync(Guid userId);
        Task<MovementDto> GetMovementByIdAsync(Guid id);
        Task<PagedResult<MovementDto>> GetAllMovementsAsync(QueryParameters queryParams);
    }
}

namespace StorIA.Core.Application.DTOs
{
    public class RegisterMovementRequestDto { public Guid ItemId { get; set; } public Guid UserId { get; set; } }
    public class MovementDto { }
    public class QueryParameters{}
}
