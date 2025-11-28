using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Amazon.S3;
using Amazon.S3.Model;
using API.Ml.Trainer.Services;
using Moq;
using Xunit;
using System;
using System.Net;

namespace API.Ml.Trainer.Tests.Services
{
    public class MinioServiceTests
    {
        private readonly Mock<IAmazonS3> _s3ClientMock;
        private readonly MinioService _minioService;

        public MinioServiceTests()
        {
            _s3ClientMock = new Mock<IAmazonS3>();
            _minioService = new MinioService(_s3ClientMock.Object);
        }

        [Fact]
        public async Task GenerateAndUploadDataAsync_ShouldUploadDataToS3_Successfully()
        {
            // Arrange
            _s3ClientMock.Setup(x => x.PutObjectAsync(It.IsAny<PutObjectRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PutObjectResponse());

            // Act
            await _minioService.GenerateAndUploadDataAsync();

            // Assert
            _s3ClientMock.Verify(x => x.PutObjectAsync(It.Is<PutObjectRequest>(p =>
                p.BucketName == "analytics-events" &&
                p.Key == "training_data.csv" &&
                !string.IsNullOrEmpty(p.ContentBody)), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task DownloadTrainingDataAsync_ShouldDownloadDataFromS3_Successfully()
        {
            // Arrange
            var getObjectResponse = new GetObjectResponse
            {
                ResponseStream = new MemoryStream() // Empty stream is fine for this test
            };
            _s3ClientMock.Setup(x => x.GetObjectAsync(It.IsAny<GetObjectRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(getObjectResponse);

            // Act
            var filePath = await _minioService.DownloadTrainingDataAsync();

            // Assert
            Assert.True(File.Exists(filePath));
            _s3ClientMock.Verify(x => x.GetObjectAsync(It.Is<GetObjectRequest>(g =>
                g.BucketName == "analytics-events" &&
                g.Key == "training_data.csv"), It.IsAny<CancellationToken>()), Times.Once);

            // Cleanup
            File.Delete(filePath);
        }

        [Fact]
        public async Task GenerateAndUploadDataAsync_ShouldThrowAmazonS3Exception_WhenUploadFails()
        {
            // Arrange
            _s3ClientMock.Setup(x => x.PutObjectAsync(It.IsAny<PutObjectRequest>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new AmazonS3Exception("Access Denied"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<AmazonS3Exception>(() => _minioService.GenerateAndUploadDataAsync());
            Assert.Equal("Access Denied", exception.Message);
        }

        [Fact]
        public async Task DownloadTrainingDataAsync_ShouldThrowAmazonS3Exception_WhenDownloadFails()
        {
            // Arrange
            _s3ClientMock.Setup(x => x.GetObjectAsync(It.IsAny<GetObjectRequest>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new AmazonS3Exception("Bucket Not Found"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<AmazonS3Exception>(() => _minioService.DownloadTrainingDataAsync());
            Assert.Equal("Bucket Not Found", exception.Message);
        }
    }
}
