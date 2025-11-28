using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Util;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

using StorIA.DataLake.Sink.Services;

using Xunit;

namespace StorIA.DataLake.Sink.Tests;

public class S3Fixture : IAsyncLifetime
{
    public IConfiguration Configuration { get; }
    public IAmazonS3 S3Client { get; private set; }
    public string BucketName => Configuration["DataLake:S3:BucketName"];

    public S3Fixture()
    {
        var configBuilder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.Testing.json", optional: false);

        Configuration = configBuilder.Build();
    }

    public async Task InitializeAsync()
    {
        var s3Config = new AmazonS3Config
        {
            ServiceURL = Configuration["DataLake:S3:ServiceUrl"],
            ForcePathStyle = true
        };
        S3Client = new AmazonS3Client(Configuration["DataLake:S3:AccessKey"], Configuration["DataLake:S3:SecretKey"], s3Config);
        await CreateTestBucket();
    }

    private async Task CreateTestBucket()
    {
        var bucketExists = await AmazonS3Util.DoesS3BucketExistV2Async(S3Client, BucketName);
        if (!bucketExists)
        {
            var putBucketRequest = new PutBucketRequest
            {
                BucketName = BucketName,
                UseClientRegion = false
            };
            await S3Client.PutBucketAsync(putBucketRequest);
        }
    }

    public async Task CleanupBucketAsync()
    {
        var listResponse = await S3Client.ListObjectsV2Async(new ListObjectsV2Request { BucketName = BucketName });
        if (listResponse.S3Objects != null && listResponse.S3Objects.Any())
        {
            var deleteRequest = new DeleteObjectsRequest
            {
                BucketName = BucketName,
                Objects = listResponse.S3Objects.Select(o => new KeyVersion { Key = o.Key }).ToList()
            };
            await S3Client.DeleteObjectsAsync(deleteRequest);
        }
    }

    public Task DisposeAsync()
    {
        S3Client?.Dispose();
        return Task.CompletedTask;
    }
}

[CollectionDefinition("S3 Collection")]
public class S3Collection : ICollectionFixture<S3Fixture> { }

[Collection("S3 Collection")]
public class S3DataLakeStorageServiceTests
{
    private readonly S3Fixture _fixture;

    public S3DataLakeStorageServiceTests(S3Fixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task StoreBatchAsync_Should_WriteFileToS3_When_BatchIsValid()
    {
        // Arrange
        await _fixture.CleanupBucketAsync();
        var sut = new S3DataLakeStorageService(new NullLogger<S3DataLakeStorageService>(), _fixture.Configuration);
        var events = new List<string>
        {
            "{\"eventId\":\"1\", \"data\":\"event 1 data\"}",
            "{\"eventId\":\"2\", \"data\":\"event 2 data\"}"
        };

        // Act
        await sut.StoreBatchAsync(events, CancellationToken.None);

        // Assert
        var listResponse = await _fixture.S3Client.ListObjectsV2Async(new ListObjectsV2Request { BucketName = _fixture.BucketName });
        Assert.Single(listResponse.S3Objects);

        var fileKey = listResponse.S3Objects.First().Key;
        var getObjectRequest = new GetObjectRequest
        {
            BucketName = _fixture.BucketName,
            Key = fileKey
        };
        var getResponse = await _fixture.S3Client.GetObjectAsync(getObjectRequest);

        using var reader = new StreamReader(getResponse.ResponseStream);
        var content = await reader.ReadToEndAsync();
        var expectedContent = string.Join(Environment.NewLine, events);

        Assert.Equal(expectedContent, content);
        Assert.EndsWith(".jsonl", fileKey);
    }

    [Fact]
    public void Constructor_Should_ThrowInvalidOperationException_When_ConfigurationIsMissing()
    {
        // Arrange
        var invalidConfiguration = new ConfigurationBuilder().Build();

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => new S3DataLakeStorageService(new NullLogger<S3DataLakeStorageService>(), invalidConfiguration));
        Assert.Equal("S3 Data Lake storage is not fully configured. Please check the DataLake:S3 section in your settings for ServiceUrl, AccessKey, SecretKey, and BucketName.", ex.Message);
    }

    [Fact]
    public async Task StoreBatchAsync_Should_NotWriteFile_When_BatchIsEmpty()
    {
        // Arrange
        await _fixture.CleanupBucketAsync();
        var sut = new S3DataLakeStorageService(new NullLogger<S3DataLakeStorageService>(), _fixture.Configuration);
        var emptyEvents = new List<string>();

        // Act
        await sut.StoreBatchAsync(emptyEvents, CancellationToken.None);

        // Assert
        var listResponse = await _fixture.S3Client.ListObjectsV2Async(new ListObjectsV2Request { BucketName = _fixture.BucketName });
        Assert.Equal(0, listResponse.KeyCount);
    }

    [Fact]
    public async Task StoreBatchAsync_Should_ThrowException_When_S3ClientFails()
    {
        // Arrange
        var invalidConfig = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                {"DataLake:S3:ServiceUrl", _fixture.Configuration["DataLake:S3:ServiceUrl"]},
                {"DataLake:S3:AccessKey", "invalid"},
                {"DataLake:S3:SecretKey", "invalid"},
                {"DataLake:S3:BucketName", _fixture.BucketName}
            })
            .Build();

        var sut = new S3DataLakeStorageService(new NullLogger<S3DataLakeStorageService>(), invalidConfig);
        var events = new List<string> { "{\"key\":\"value\"}" };

        // Act & Assert
        await Assert.ThrowsAsync<AmazonS3Exception>(() => sut.StoreBatchAsync(events, CancellationToken.None));
    }
}
