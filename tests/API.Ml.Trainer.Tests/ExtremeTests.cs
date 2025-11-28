using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using API.Ml.Trainer.Services;
using Microsoft.ML.Data;
using Moq;
using Xunit;

namespace API.Ml.Trainer.Tests
{
    public class ExtremeTests : IDisposable
    {
        private readonly Mock<IMinioService> _minioServiceMock;
        private readonly Mock<IMlflowService> _mlflowServiceMock;
        private readonly TrainingService _trainingService;
        private readonly string _modelFileName;

        public ExtremeTests()
        {
            _minioServiceMock = new Mock<IMinioService>();
            _mlflowServiceMock = new Mock<IMlflowService>();
            _trainingService = new TrainingService(_minioServiceMock.Object, _mlflowServiceMock.Object);
            _modelFileName = $"{Guid.NewGuid()}.zip";
        }

        public void Dispose()
        {
            if (File.Exists(_modelFileName))
            {
                File.Delete(_modelFileName);
            }
        }

        [Fact]
        public async Task TrainModelAsync_Should_ThrowException_When_MinioIsUnreachable()
        {
            // Arrange
            _minioServiceMock.Setup(x => x.DownloadTrainingDataAsync()).ThrowsAsync(new HttpRequestException("MinIO is unreachable"));

            // Act & Assert
            await Assert.ThrowsAsync<HttpRequestException>(() => _trainingService.TrainModelAsync(_modelFileName));
        }

        [Fact]
        public async Task TrainModelAsync_Should_ThrowException_When_MlflowIsUnreachable()
        {
            // Arrange
            var tempFilePath = Path.GetTempFileName();
            File.WriteAllText(tempFilePath, "OrderAmount,IsFraud\n100,0\n1500,1");
            _minioServiceMock.Setup(x => x.DownloadTrainingDataAsync()).ReturnsAsync(tempFilePath);
            _mlflowServiceMock.Setup(x => x.LogToMlflowAsync(It.IsAny<CalibratedBinaryClassificationMetrics>())).ThrowsAsync(new HttpRequestException("MLflow is unreachable"));

            // Act & Assert
            await Assert.ThrowsAsync<HttpRequestException>(() => _trainingService.TrainModelAsync(_modelFileName));
        }

        [Fact]
        public async Task TrainModelAsync_Should_ThrowException_When_TrainingDataIsEmpty()
        {
            // Arrange
            var tempFilePath = Path.GetTempFileName();
            File.WriteAllText(tempFilePath, "OrderAmount,IsFraud\n");
            _minioServiceMock.Setup(x => x.DownloadTrainingDataAsync()).ReturnsAsync(tempFilePath);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _trainingService.TrainModelAsync(_modelFileName));
        }

        [Fact]
        public async Task TrainModelAsync_Should_ThrowException_When_TrainingDataIsMalformed()
        {
            // Arrange
            var tempFilePath = Path.GetTempFileName();
            File.WriteAllText(tempFilePath, "Invalid,Column\n1,2,3");
            _minioServiceMock.Setup(x => x.DownloadTrainingDataAsync()).ReturnsAsync(tempFilePath);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _trainingService.TrainModelAsync(_modelFileName));
        }

        [Fact]
        public async Task TrainModelAsync_Should_ThrowException_When_MlflowLoggingFails()
        {
            // Arrange
            var tempFilePath = Path.GetTempFileName();
            File.WriteAllText(tempFilePath, "OrderAmount,IsFraud\n100,0\n1500,1");
            _minioServiceMock.Setup(x => x.DownloadTrainingDataAsync()).ReturnsAsync(tempFilePath);

            // This is a bit tricky to test, so we'll simulate it by throwing an exception
            // after the model is trained but before it's saved.
            _mlflowServiceMock.Setup(x => x.LogToMlflowAsync(It.IsAny<CalibratedBinaryClassificationMetrics>()))
                .Callback(() => throw new IOException("Cannot save model"))
                .Returns(Task.CompletedTask);


            // Act & Assert
            await Assert.ThrowsAsync<IOException>(() => _trainingService.TrainModelAsync(_modelFileName));
        }
    }
}
