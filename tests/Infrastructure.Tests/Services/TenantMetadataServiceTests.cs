using Xunit;
using Moq;
using StorIA.Infrastructure.Services;
using StorIA.Core.Application.Interfaces;
using StorIA.Core.Domain.Entities.Aggregates;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using System;
using Microsoft.Extensions.Options;
using StorIA.Core.Domain.Entities;

namespace Infrastructure.Tests.Services
{
    public class TenantMetadataServiceTests
    {
        private readonly Mock<IAggregateRepository<Tenant>> _mockTenantRepo;
        private readonly IMemoryCache _memoryCache;
        private readonly TenantMetadataService _sut;

        public TenantMetadataServiceTests()
        {
            _mockTenantRepo = new Mock<IAggregateRepository<Tenant>>();
            _memoryCache = new MemoryCache(new OptionsWrapper<MemoryCacheOptions>(new MemoryCacheOptions()));
            _sut = new TenantMetadataService(_memoryCache, _mockTenantRepo.Object);
        }

        [Fact]
        public async Task GetTenantHomeRegionAsync_WhenCacheIsEmpty_ShouldFetchFromRepositoryAndCacheResult()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var homeRegion = "us-west-2";
            var tenant = Tenant.Create("Test Tenant", homeRegion);

            // Manually set the Id for the test since Create() generates a new Guid
            typeof(AggregateRoot).GetProperty("Id")?.SetValue(tenant, tenantId);

            _mockTenantRepo.Setup(r => r.GetByIdAsync(tenantId)).ReturnsAsync(tenant);

            // Act
            var result = await _sut.GetTenantHomeRegionAsync(tenantId);

            // Assert
            result.Should().Be(homeRegion);
            _mockTenantRepo.Verify(r => r.GetByIdAsync(tenantId), Times.Once);

            // Verify it's in the cache
            var cachedResult = _memoryCache.Get<string>($"tenant:{tenantId}:homeregion");
            cachedResult.Should().Be(homeRegion);
        }

        [Fact]
        public async Task GetTenantHomeRegionAsync_WhenCacheIsPopulated_ShouldReturnFromCacheWithoutCallingRepository()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            var homeRegion = "eu-central-1";
            var cacheKey = $"tenant:{tenantId}:homeregion";
            _memoryCache.Set(cacheKey, homeRegion);

            // Act
            var result = await _sut.GetTenantHomeRegionAsync(tenantId);

            // Assert
            result.Should().Be(homeRegion);
            _mockTenantRepo.Verify(r => r.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
        }

        [Fact]
        public async Task GetTenantHomeRegionAsync_WhenTenantNotFound_ShouldCacheNullAndReturnNull()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            _mockTenantRepo.Setup(r => r.GetByIdAsync(tenantId)).ReturnsAsync((Tenant?)null);

            // Act
            var result = await _sut.GetTenantHomeRegionAsync(tenantId);

            // Assert
            result.Should().BeNull();
            _mockTenantRepo.Verify(r => r.GetByIdAsync(tenantId), Times.Once);

            // Verify that "null" is cached
            var cacheEntryExists = _memoryCache.TryGetValue($"tenant:{tenantId}:homeregion", out string? cachedResult);
            cacheEntryExists.Should().BeTrue();
            cachedResult.Should().BeNull();
        }

        [Fact]
        public async Task GetTenantHomeRegionAsync_WhenNotFoundIsCached_ShouldNotCallRepositoryOnSecondAttempt()
        {
            // Arrange
            var tenantId = Guid.NewGuid();
            _mockTenantRepo.Setup(r => r.GetByIdAsync(tenantId)).ReturnsAsync((Tenant?)null);

            // First call to populate the "not found" cache
            await _sut.GetTenantHomeRegionAsync(tenantId);

            // Act
            var result = await _sut.GetTenantHomeRegionAsync(tenantId);

            // Assert
            result.Should().BeNull();
            // Should have only been called once from the first attempt
            _mockTenantRepo.Verify(r => r.GetByIdAsync(tenantId), Times.Once);
        }
    }
}
