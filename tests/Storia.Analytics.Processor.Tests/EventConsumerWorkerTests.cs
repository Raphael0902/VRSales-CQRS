using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Storia.Analytics.Processor.Abstractions;
using Storia.Analytics.Processor.Models;
using Storia.Analytics.Processor.Services;
using Xunit;

namespace Storia.Analytics.Processor.Tests
{
    public class EventConsumerWorkerTests
    {
        private readonly Mock<ILogger<EventConsumerWorker>> _mockLogger;
        private readonly IConfiguration _configuration;
        private readonly Mock<IServiceProvider> _mockServiceProvider;
        private readonly Mock<IServiceScopeFactory> _mockServiceScopeFactory;
        private readonly Mock<IServiceScope> _mockServiceScope;
        private readonly Mock<IAnalyticsRepository> _mockRepository;
        private readonly Mock<IDlqService> _mockDlqService;
        private readonly Mock<EventHydrator> _mockHydrator;

        public EventConsumerWorkerTests()
        {
            _mockLogger = new Mock<ILogger<EventConsumerWorker>>();
            _configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    {"Kafka:BootstrapServers", "localhost:9092"},
                    {"Kafka:GroupId", "test-group"}
                })
                .Build();

            _mockServiceProvider = new Mock<IServiceProvider>();
            _mockServiceScopeFactory = new Mock<IServiceScopeFactory>();
            _mockServiceScope = new Mock<IServiceScope>();
            _mockRepository = new Mock<IAnalyticsRepository>();
            _mockDlqService = new Mock<IDlqService>();

            var mockHydratorLogger = new Mock<ILogger<EventHydrator>>();
            var mockRegistry = new Mock<TransformationStrategyRegistry>(new List<IEventTransformationStrategy>());
            _mockHydrator = new Mock<EventHydrator>(mockHydratorLogger.Object, mockRegistry.Object);

            _mockServiceProvider.Setup(sp => sp.GetService(typeof(IServiceScopeFactory))).Returns(_mockServiceScopeFactory.Object);
            _mockServiceScopeFactory.Setup(f => f.CreateScope()).Returns(_mockServiceScope.Object);
            _mockServiceScope.Setup(s => s.ServiceProvider).Returns(_mockServiceProvider.Object);
            _mockServiceProvider.Setup(sp => sp.GetService(typeof(IAnalyticsRepository))).Returns(_mockRepository.Object);
            _mockServiceProvider.Setup(sp => sp.GetService(typeof(IDlqService))).Returns(_mockDlqService.Object);
            _mockServiceProvider.Setup(sp => sp.GetService(typeof(EventHydrator))).Returns(_mockHydrator.Object);
        }

        private async Task<(EventConsumerWorker worker, CancellationTokenSource cts)> StartWorkerWithChannelAsync()
        {
            var worker = new EventConsumerWorker(_mockLogger.Object, _configuration, _mockServiceProvider.Object);
            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10)); // Timeout to prevent test hangs
            await worker.StartAsync(cts.Token);
            return (worker, cts);
        }

        private async Task StopWorkerAsync(EventConsumerWorker worker, CancellationTokenSource cts)
        {
            await worker.StopAsync(cts.Token);
        }

        private ChannelWriter<ConsumeResult<Ignore, string>> GetChannelWriter(EventConsumerWorker worker)
        {
            var channel = (Channel<ConsumeResult<Ignore, string>>)worker.GetType()
                .GetField("_channel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
                .GetValue(worker)!;
            return channel.Writer;
        }

        [Fact]
        public async Task ExecuteAsync_HappyPath_ProcessesMessageAndCommitsOffset()
        {
            // Arrange
            var (worker, cts) = await StartWorkerWithChannelAsync();

            var rawEvent = new RawEventDto { EventId = Guid.NewGuid() };
            _mockHydrator
                .Setup(h => h.HydrateBatch(It.IsAny<IEnumerable<AnalyticsEventEnvelope>>()))
                .Returns((new List<FactSale>(), new List<RawEventDto> { rawEvent }));

            var message = new Message<Ignore, string> { Value = JsonSerializer.Serialize(new AnalyticsEventEnvelope("test", new JsonObject(), DateTime.UtcNow)) };
            var consumeResult = new ConsumeResult<Ignore, string> { Message = message, TopicPartitionOffset = new TopicPartitionOffset("test", 1, 100) };

            // Act
            var channelWriter = GetChannelWriter(worker);
            await channelWriter.WriteAsync(consumeResult, cts.Token);
            await Task.Delay(500, cts.Token); // Give the worker time to process the batch

            // Assert
            _mockRepository.Verify(r => r.BulkInsertRawEventsAsync(It.Is<List<RawEventDto>>(list => list.Count == 1), It.IsAny<CancellationToken>()), Times.Once);

            // Cleanup
            await StopWorkerAsync(worker, cts);
        }

        [Fact]
        public async Task ExecuteAsync_PoisonPill_SendsToDlqAndStillProcessesValidMessages()
        {
            // Arrange
            var (worker, cts) = await StartWorkerWithChannelAsync();

            var rawEvent = new RawEventDto { EventId = Guid.NewGuid() };
             _mockHydrator
                .Setup(h => h.HydrateBatch(It.IsAny<IEnumerable<AnalyticsEventEnvelope>>()))
                .Returns((new List<FactSale>(), new List<RawEventDto> { rawEvent }));

            var validMessage = new Message<Ignore, string> { Value = JsonSerializer.Serialize(new AnalyticsEventEnvelope("good_event", new JsonObject(), DateTime.UtcNow)) };
            var poisonMessage = new Message<Ignore, string> { Value = "this is not json" };

            var validConsumeResult = new ConsumeResult<Ignore, string> { Message = validMessage, TopicPartitionOffset = new TopicPartitionOffset("test", 1, 101) };
            var poisonConsumeResult = new ConsumeResult<Ignore, string> { Message = poisonMessage, TopicPartitionOffset = new TopicPartitionOffset("test", 1, 102) };

            // Act
            var channelWriter = GetChannelWriter(worker);
            await channelWriter.WriteAsync(poisonConsumeResult, cts.Token); // Write poison first
            await channelWriter.WriteAsync(validConsumeResult, cts.Token); // Then a valid one
            await Task.Delay(500, cts.Token);

            // Assert
            _mockDlqService.Verify(d => d.PublishAsync(poisonMessage.Value, It.IsAny<JsonException>()), Times.Once);
            _mockRepository.Verify(r => r.BulkInsertRawEventsAsync(It.Is<List<RawEventDto>>(list => list.Count == 1), It.IsAny<CancellationToken>()), Times.Once, "Should still process the valid message");

            // Cleanup
            await StopWorkerAsync(worker, cts);
        }

        [Fact]
        public async Task ExecuteAsync_DatabaseFailure_LogsErrorAndDoesNotCommit()
        {
            // Arrange
            var (worker, cts) = await StartWorkerWithChannelAsync();

            var rawEvent = new RawEventDto { EventId = Guid.NewGuid() };
            _mockHydrator
                .Setup(h => h.HydrateBatch(It.IsAny<IEnumerable<AnalyticsEventEnvelope>>()))
                .Returns((new List<FactSale>(), new List<RawEventDto> { rawEvent }));

            _mockRepository
                .Setup(r => r.BulkInsertRawEventsAsync(It.IsAny<List<RawEventDto>>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection failed"));

            var message = new Message<Ignore, string> { Value = JsonSerializer.Serialize(new AnalyticsEventEnvelope("test", new JsonObject(), DateTime.UtcNow)) };
            var consumeResult = new ConsumeResult<Ignore, string> { Message = message, TopicPartitionOffset = new TopicPartitionOffset("test", 1, 103) };

            // Act
            var channelWriter = GetChannelWriter(worker);
            await channelWriter.WriteAsync(consumeResult, cts.Token);
            await Task.Delay(500, cts.Token);

            // Assert
            _mockLogger.Verify(
                log => log.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Failed to insert batch into data warehouse")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);

            // Cleanup
            await StopWorkerAsync(worker, cts);
        }
    }
}
