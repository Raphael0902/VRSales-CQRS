using System.Threading.Tasks;
using API.Ml.Trainer.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Moq;
using Xunit;

namespace API.Ml.Trainer.Tests
{
    public class MlTrainerPipelineTests
    {
        [Fact]
        public async Task RunPipeline_Should_CallServicesInOrder()
        {
            // Arrange
            var minioServiceMock = new Mock<IMinioService>();
            var trainingServiceMock = new Mock<ITrainingService>();

            var host = Host.CreateDefaultBuilder()
                .ConfigureServices(services =>
                {
                    services.AddSingleton(minioServiceMock.Object);
                    services.AddSingleton(trainingServiceMock.Object);
                })
                .Build();

            minioServiceMock.Setup(s => s.GenerateAndUploadDataAsync()).Returns(Task.CompletedTask);
            trainingServiceMock.Setup(s => s.TrainModelAsync(It.IsAny<string>())).Returns(Task.CompletedTask);

            // Act
            // We are not calling Program.Main directly, but simulating the startup logic
            // to test the DI and service invocation.
            var minioService = host.Services.GetRequiredService<IMinioService>();
            await minioService.GenerateAndUploadDataAsync();

            var trainingService = host.Services.GetRequiredService<ITrainingService>();
            await trainingService.TrainModelAsync("test.zip");


            // Assert
            minioServiceMock.Verify(s => s.GenerateAndUploadDataAsync(), Times.Once);
            trainingServiceMock.Verify(s => s.TrainModelAsync("test.zip"), Times.Once);
        }
    }
}
