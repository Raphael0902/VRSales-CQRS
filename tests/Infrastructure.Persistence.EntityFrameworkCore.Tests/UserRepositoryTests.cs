using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using StorIA.Core.Application.DTOs;
using StorIA.Core.Domain.Entities;
using StorIA.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Xunit;

namespace StorIA.Infrastructure.Persistence.EntityFrameworkCore.Tests
{
    public class UserRepositoryTests : IClassFixture<DatabaseFixture>
    {
        private readonly DatabaseFixture _fixture;

        public UserRepositoryTests(DatabaseFixture fixture)
        {
            _fixture = fixture;
            // Clean the database before each test
            using var context = _fixture.CreateContext();
            context.Users.RemoveRange(context.Users);
            context.SaveChanges();
        }

        private async Task SeedUsersAsync(params User[] users)
        {
            await using var context = _fixture.CreateContext();
            context.Users.AddRange(users);
            await context.SaveChangesAsync();
        }

        [Fact]
        public async Task GetByEmailAsync_WhenUserExists_ShouldReturnUser()
        {
            // Arrange
            await using var context = _fixture.CreateContext();
            var repository = new UserRepository(context);
            var user = new User("Test User", "test@example.com", _fixture.TenantId);
            await SeedUsersAsync(user);

            // Act
            var result = await repository.GetByEmailAsync("TEST@example.com");

            // Assert
            result.Should().NotBeNull();
            result?.Email.Should().Be("test@example.com");
        }

        [Fact]
        public async Task GetByEmailAsync_WhenUserDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            await using var context = _fixture.CreateContext();
            var repository = new UserRepository(context);

            // Act
            var result = await repository.GetByEmailAsync("notfound@example.com");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetPagedAsync_ShouldPaginateResultsCorrectly()
        {
            // Arrange
            await using var context = _fixture.CreateContext();
            var repository = new UserRepository(context);
            var users = new List<User>();
            for (int i = 1; i <= 15; i++)
            {
                users.Add(new User($"User {i:D2}", $"user{i:D2}@example.com", _fixture.TenantId));
            }
            await SeedUsersAsync(users.OrderBy(u => u.FullName).ToArray());

            var queryParams = new QueryParameters { PageNumber = 2, PageSize = 5 };

            // Act
            var result = await repository.GetPagedAsync(queryParams);

            // Assert
            result.TotalCount.Should().Be(15);
            result.PageSize.Should().Be(5);
            result.PageNumber.Should().Be(2);
            result.TotalPages.Should().Be(3);
            result.Items.Should().HaveCount(5);
            result.Items.First().FullName.Should().Be("User 06");
            result.Items.Last().FullName.Should().Be("User 10");
        }

        [Fact]
        public async Task GetPagedAsync_ShouldSearchByNameAndEmail()
        {
            // Arrange
            await using var context = _fixture.CreateContext();
            var repository = new UserRepository(context);
            var user1 = new User("Alice Smith", "alice@example.com", _fixture.TenantId);
            var user2 = new User("Bob Johnson", "bob.smith@example.com", _fixture.TenantId);
            var user3 = new User("Charlie Brown", "charlie@example.com", _fixture.TenantId);
            await SeedUsersAsync(user1, user2, user3);

            var queryParams = new QueryParameters { SearchTerm = "smith" };

            // Act
            var result = await repository.GetPagedAsync(queryParams);

            // Assert
            result.TotalCount.Should().Be(2);
            result.Items.Should().Contain(u => u.FullName == "Alice Smith");
            result.Items.Should().Contain(u => u.Email == "bob.smith@example.com");
        }

        [Fact]
        public async Task GetPagedAsync_ShouldSortByFullNameDescending()
        {
            // Arrange
            await using var context = _fixture.CreateContext();
            var repository = new UserRepository(context);
            var user1 = new User("C", "c@a.com", _fixture.TenantId);
            var user2 = new User("A", "a@a.com", _fixture.TenantId);
            var user3 = new User("B", "b@a.com", _fixture.TenantId);
            await SeedUsersAsync(user1, user2, user3);

            var queryParams = new QueryParameters { SortBy = "fullname", SortOrder = "desc" };

            // Act
            var result = await repository.GetPagedAsync(queryParams);

            // Assert
            result.Items.Should().HaveCount(3);
            result.Items.Select(u => u.FullName).Should().ContainInOrder("C", "B", "A");
        }
    }
}
