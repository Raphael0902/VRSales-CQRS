
using System;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Moq;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Application.Interfaces;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore;
using Xunit;

namespace StorIA.API.IntegrationTests
{
    public class UsersControllerIntegrationTests : BaseIntegrationTests
    {
        public UsersControllerIntegrationTests(IntegrationTestWebAppFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task RegisterUser_WithValidRequest_ReturnsCreated()
        {
            // Arrange
            var userServiceMock = new Mock<IUserService>();
            var userDto = new UserDto { Id = Guid.NewGuid(), Email = "test@test.com" };
            userServiceMock.Setup(s => s.RegisterUserAsync(It.IsAny<RegisterUserRequestDto>()))
                           .ReturnsAsync(userDto);

            var dbContextOptions = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(databaseName: "TestDb").Options;
            var dbContext = new AppDbContext(dbContextOptions, null);

            var authServiceMock = new Mock<IAuthorizationService>();
            authServiceMock.Setup(x => x.AuthorizeAsync(It.IsAny<System.Security.Claims.ClaimsPrincipal>(), It.IsAny<object>(), It.IsAny<string>()))
                .ReturnsAsync(AuthorizationResult.Success());


            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => {
                    services.AddSingleton(userServiceMock.Object);
                    services.AddSingleton(dbContext);
                    services.AddSingleton(authServiceMock.Object);
                });
            }).CreateClient();

            var request = new RegisterUserRequestDto { Email = "test@test.com", Password = "password" };

            // Act
            var response = await PostAsync("/api/v1/Users", request);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task UpdateCurrentUserProfile_WithValidRequest_ReturnsOk()
        {
            // Arrange
            var userServiceMock = new Mock<IUserService>();
            var userDto = new UserDto { Id = Guid.NewGuid(), Email = "updated@test.com" };
            userServiceMock.Setup(s => s.UpdateProfileAsync(It.IsAny<Guid>(), It.IsAny<UpdateProfileRequestDto>()))
                           .ReturnsAsync(userDto);

            using var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services => { services.AddSingleton(userServiceMock.Object); });
            }).CreateClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Test");

            var request = new UpdateProfileRequestDto { Email = "updated@test.com" };

            // Act
            var response = await PutAsync("/api/v1/Users/me", request);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}

namespace StorIA.Core.Application.Interfaces
{
    public interface IUserService {
        Task<UserDto> RegisterUserAsync(RegisterUserRequestDto request);
        Task<UserDto> UpdateProfileAsync(Guid userId, UpdateProfileRequestDto request);
        Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordRequestDto request);
        Task<PagedResult<UserDto>> GetAllUsersAsync(QueryParameters queryParams);
        Task<UserDto> GetUserByIdAsync(Guid id);
        Task<UserDto> UpdateUserAsync(Guid id, UpdateUserRequestDto request);
        Task<bool> DeleteUserAsync(Guid id);
    }
}

namespace StorIA.Core.Application.DTOs
{
    public class RegisterUserRequestDto { public string Email { get; set; } public string Password { get; set; } }
    public class UpdateProfileRequestDto { public string Email { get; set; } }
    public class ChangePasswordRequestDto {}
    public class UpdateUserRequestDto {}
    public class UserDto { public Guid Id { get; set; } public string Email { get; set; } }
}
