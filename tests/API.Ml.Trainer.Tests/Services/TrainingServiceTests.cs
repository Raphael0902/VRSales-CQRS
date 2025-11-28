using System;
using System.IO;
using System.Threading.Tasks;
using API.Ml.Trainer.Services;
using Microsoft.ML.Data;
using Moq;
using Xunit;
using Microsoft.ML;

namespace API.Ml.Trainer.Tests.Services
{
    public class TrainingServiceTests : IDisposable
    {
        private readonly Mock<IMinioService> _minioServiceMock;
        private readonly Mock<IMlflowService> _mlflowServiceMock;
        private readonly TrainingService _trainingService;
        private readonly string _modelFileName;
        private string _tempFilePath;

        public TrainingServiceTests()
        {
            _minioServiceMock = new Mock<IMinioService>();
            _mlflowServiceMock = new Mock<IMlflowService>();
            _trainingService = new TrainingService(_minioServiceMock.Object, _mlflowServiceMock.Object);
            _modelFileName = $"{Guid.NewGuid()}.zip";
            _tempFilePath = Path.GetTempFileName();
        }

        public void Dispose()
        {
            if (File.Exists(_modelFileName))
            {
                File.Delete(_modelFileName);
            }
            if (File.Exists(_tempFilePath))
            {
                File.Delete(_tempFilePath);
            }
        }

        private void CreateTempTrainingFile(string content)
        {
            File.WriteAllText(_tempFilePath, content);
            _minioServiceMock.Setup(x => x.DownloadTrainingDataAsync()).ReturnsAsync(_tempFilePath);
        }

        [Fact]
        public async Task TrainModelAsync_ShouldTrainAndLogSuccessfully()
        {
            // Arrange
            CreateTempTrainingFile("OrderAmount,IsFraud\n100,0\n1500,1");
            _mlflowServiceMock.Setup(x => x.LogToMlflowAsync(It.IsAny<CalibratedBinaryClassificationMetrics>()))
                .Returns(Task.CompletedTask);

            // Act
            await _trainingService.TrainModelAsync(_modelFileName);

            // Assert
            Assert.True(File.Exists(_modelFileName));
            _minioServiceMock.Verify(x => x.DownloadTrainingDataAsync(), Times.Once);
            _mlflowServiceMock.Verify(x => x.LogToMlflowAsync(It.IsAny<CalibratedBinaryClassificationMetrics>()), Times.Once);
            Assert.False(File.Exists(_tempFilePath));
        }

        [Fact]
        public async Task TrainModelAsync_ShouldDeleteTempFile_EvenWhenTrainingFails()
        {
            // Arrange
            CreateTempTrainingFile("OrderAmount,IsFraud\n100,0\n1500,1");
            _mlflowServiceMock.Setup(x => x.LogToMlflowAsync(It.IsAny<CalibratedBinaryClassificationMetrics>()))
                .ThrowsAsync(new Exception("MLflow is down"));

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _trainingService.TrainModelAsync(_modelFileName));
            Assert.False(File.Exists(_tempFilePath));
        }

        [Fact]
        public async Task TrainModelAsync_ShouldThrowException_WhenDataHasNoHeader()
        {
            // Arrange
            CreateTempTrainingFile("100,0\n1500,1");

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _trainingService.TrainModelAsync(_modelFileName));
        }

        [Fact]
        public async Task TrainModelAsync_ShouldCompleteSuccessfully_WhenDataHasWrongColumnCount()
        {
            // Arrange
            CreateTempTrainingFile("OrderAmount,IsFraud,ExtraColumn\n100,0,extra\n1500,1,extra");

            // Act
            await _trainingService.TrainModelAsync(_modelFileName);

            // Assert
            Assert.True(File.Exists(_modelFileName));
        }

        [Fact]
        public async Task TrainModelAsync_ShouldThrowException_WhenLabelColumnIsMissing()
        {
            // Arrange
            CreateTempTrainingFile("OrderAmount\n100\n1500"); // 'IsFraud' (Label) column is missing

            // Act & Assert
            // The pipeline will fail during Fit because the 'Label' column is missing.
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _trainingService.TrainModelAsync(_modelFileName));
        }
    }
}
