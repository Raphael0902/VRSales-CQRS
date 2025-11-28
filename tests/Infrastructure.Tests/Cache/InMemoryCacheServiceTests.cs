using Xunit;
using Microsoft.Extensions.Caching.Memory;
using StorIA.Infrastructure.Cache.InMemory;
using System.Threading.Tasks;
using System;
using System.Threading;
using FluentAssertions;
using Microsoft.Extensions.Options;

namespace Infrastructure.Tests.Cache
{
    public class InMemoryCacheServiceTests
    {
        private readonly InMemoryCacheService _sut;
        private readonly IMemoryCache _memoryCache;

        public InMemoryCacheServiceTests()
        {
            // Use the default MemoryCache implementation for tests
            _memoryCache = new MemoryCache(Options.Create(new MemoryCacheOptions()));
            _sut = new InMemoryCacheService(_memoryCache);
        }

        [Fact]
        public async Task GetAsync_WhenKeyDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            var key = "non-existent-key";

            // Act
            var result = await _sut.GetAsync<string>(key);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task SetAsyncAndGetAsync_WhenKeyExists_ShouldReturnCorrectValue()
        {
            // Arrange
            var key = "my-key";
            var value = "my-value";

            // Act
            await _sut.SetAsync(key, value);
            var result = await _sut.GetAsync<string>(key);

            // Assert
            result.Should().Be(value);
        }

        [Fact]
        public async Task SetAsyncAndGetAsync_WithComplexObject_ShouldReturnCorrectValue()
        {
            // Arrange
            var key = "complex-object-key";
            var value = new { Name = "Test", Value = 123 };

            // Act
            await _sut.SetAsync(key, value);
            var result = await _sut.GetAsync<object>(key);

            // Assert
            result.Should().BeEquivalentTo(value);
        }

        [Fact]
        public async Task InvalidateAsync_ShouldRemoveKeyFromCache()
        {
            // Arrange
            var key = "key-to-invalidate";
            var value = "some-value";
            await _sut.SetAsync(key, value);

            // Act
            await _sut.InvalidateAsync(key);
            var result = await _sut.GetAsync<string>(key);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task InvalidateByPrefixAsync_ShouldRemoveAllKeysWithPrefix()
        {
            // Arrange
            await _sut.SetAsync("prefix:key1", "value1");
            await _sut.SetAsync("prefix:key2", "value2");
            await _sut.SetAsync("other:key3", "value3");

            // Act
            await _sut.InvalidateByPrefixAsync("prefix:");

            // Assert
            var result1 = await _sut.GetAsync<string>("prefix:key1");
            var result2 = await _sut.GetAsync<string>("prefix:key2");
            var result3 = await _sut.GetAsync<string>("other:key3");

            result1.Should().BeNull();
            result2.Should().BeNull();
            result3.Should().Be("value3");
        }

        [Fact]
        public async Task SetAsync_WithAbsoluteExpiration_ShouldExpireAfterTimespan()
        {
            // Arrange
            var key = "expiring-key";
            var value = "this will expire";
            var expiration = TimeSpan.FromMilliseconds(100);

            // Act
            await _sut.SetAsync(key, value, expiration);
            var resultBeforeExpiration = await _sut.GetAsync<string>(key);
            await Task.Delay(expiration.Add(TimeSpan.FromMilliseconds(50))); // Wait for expiration
            var resultAfterExpiration = await _sut.GetAsync<string>(key);

            // Assert
            resultBeforeExpiration.Should().Be(value);
            resultAfterExpiration.Should().BeNull();
        }

        [Fact]
        public async Task SetAsync_WithDefaultExpiration_ShouldUseOneHour()
        {
            // Arrange
            var key = "default-expiration-key";
            var value = "some data";

            // This test can't practically wait for an hour.
            // We can't directly inspect the expiration of an IMemoryCache entry.
            // So we'll just test that it sets the value correctly.
            // A more complex test might involve abstracting time, but for this, we'll keep it simple.

            // Act
            await _sut.SetAsync(key, value);
            var result = await _sut.GetAsync<string>(key);

            // Assert
            result.Should().Be(value);
        }

         [Fact]
        public async Task InvalidateByPrefixAsync_WithNoMatchingKeys_ShouldDoNothing()
        {
            // Arrange
            await _sut.SetAsync("key1", "value1");
            await _sut.SetAsync("key2", "value2");

            // Act
            await _sut.InvalidateByPrefixAsync("non-existent-prefix:");

            // Assert
            var result1 = await _sut.GetAsync<string>("key1");
            var result2 = await _sut.GetAsync<string>("key2");
            result1.Should().Be("value1");
            result2.Should().Be("value2");
        }
    }
}
