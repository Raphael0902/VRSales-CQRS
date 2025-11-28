
using System;
using System.Net;
using System.Threading.Tasks;
using Moq;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class RolesControllerIntegrationTests : BaseIntegrationTests
    {
        public RolesControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task CreateRole_WithValidRequest_ReturnsCreated()
        {
            // Arrange
            var roleServiceMock = new Mock<IRoleService>();
            var roleDto = new RoleDto { Id = Guid.NewGuid(), Name = "Test Role" };
            roleServiceMock.Setup(s => s.CreateRoleAsync(It.IsAny<CreateRoleRequestDto>()))
                           .ReturnsAsync(roleDto);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(roleServiceMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var request = new CreateRoleRequestDto { Name = "Test Role" };

            // Act
            var response = await PostAsync("/api/v1/Roles", request);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task AssignPermissionsToRole_WithValidRequest_ReturnsNoContent()
        {
            // Arrange
            var roleServiceMock = new Mock<IRoleService>();
            roleServiceMock.Setup(s => s.AssignPermissionsToRoleAsync(It.IsAny<AssignPermissionsToRoleRequestDto>()))
                           .Returns(Task.CompletedTask);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(roleServiceMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var request = new AssignPermissionsToRoleRequestDto { RoleId = Guid.NewGuid(), PermissionIds = new System.Collections.Generic.List<Guid>() };

            // Act
            var response = await PostAsync("/api/v1/Roles/assign-permissions", request);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }
    }
}

namespace StorIA.Core.Application.Interfaces
{
    public interface IRoleService
    {
        Task<RoleDto> CreateRoleAsync(CreateRoleRequestDto request);
        Task<System.Collections.Generic.IEnumerable<RoleDto>> GetAllRolesAsync();
        Task<RoleDto> GetRoleByIdAsync(Guid id);
        Task AssignPermissionsToRoleAsync(AssignPermissionsToRoleRequestDto request);
        Task<System.Collections.Generic.IEnumerable<PermissionDto>> GetAllPermissionsAsync();
    }
}

namespace StorIA.Core.Application.DTOs
{
    public class CreateRoleRequestDto { public string Name { get; set; } }
    public class AssignPermissionsToRoleRequestDto { public Guid RoleId { get; set; } public System.Collections.Generic.List<Guid> PermissionIds { get; set; } }
    public class RoleDto { public Guid Id { get; set; } public string Name { get; set; } }
    public class PermissionDto { }
}
