using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Confluent.Kafka;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

using Moq;

using StorIA.DataLake.Sink.Abstractions;

using Xunit;

namespace StorIA.DataLake.Sink.Tests;

// Test Harness to expose the protected ExecuteAsync method for direct testing
public class TestableDataLakeSinkWorker : DataLakeSinkWorker
{
    public TestableDataLakeSinkWorker(ILogger<DataLakeSinkWorker> logger, IServiceProvider serviceProvider, IKafkaConsumerFactory kafkaConsumerFactory, IConfiguration configuration)
        : base(logger, serviceProvider, kafkaConsumerFactory, configuration) { }

    public Task ExecuteForTestingAsync(CancellationToken stoppingToken)
    {
        return base.ExecuteAsync(stoppingToken);
    }
}


public class DataLakeSinkWorkerTests
{
    private readonly Mock<IDataLakeStorageService> _mockStorageService;
    private readonly Mock<IKafkaConsumerFactory> _mockKafkaFactory;
    private readonly Mock<IConsumer<Ignore, string>> _mockKafkaConsumer;
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;

    public DataLakeSinkWorkerTests()
    {
        _mockStorageService = new Mock<IDataLakeStorageService>();
        _mockKafkaFactory = new Mock<IKafkaConsumerFactory>();
        _mockKafkaConsumer = new Mock<IConsumer<Ignore, string>>();

        _mockKafkaFactory.Setup(f => f.CreateConsumer()).Returns(_mockKafkaConsumer.Object);

        var services = new ServiceCollection();
        services.AddSingleton(_mockStorageService.Object);
        _serviceProvider = services.BuildServiceProvider();

        _configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.Testing.json", optional: false)
            .Build();
    }

    [Fact]
    public async Task ExecuteAsync_Should_ProcessBatch_When_MaxSizeIsReached()
    {
        // Arrange
        var worker = new TestableDataLakeSinkWorker(new NullLogger<DataLakeSinkWorker>(), _serviceProvider, _mockKafkaFactory.Object, _configuration);
        var cts = new CancellationTokenSource();

        var messages = new List<ConsumeResult<Ignore, string>>();
        for (var i = 0; i < 1000; i++) // MaxBatchSize is 1000
        {
            messages.Add(new ConsumeResult<Ignore, string> { Message = new Message<Ignore, string> { Value = $"Event {i}" }, TopicPartitionOffset = new TopicPartitionOffset("t", 0, i) });
        }
        var messageQueue = new Queue<ConsumeResult<Ignore, string>>(messages);

        // Setup consumer to feed all messages
        _mockKafkaConsumer.Setup(c => c.Consume(It.IsAny<CancellationToken>()))
            .Returns(() =>
            {
                if (messageQueue.TryDequeue(out var msg))
                {
                    return msg;
                }
                // After messages are done, block until cancelled
                cts.Token.WaitHandle.WaitOne();
                throw new OperationCanceledException();
            });

        // Setup storage service to cancel the token when the correct batch is processed
        _mockStorageService.Setup(s => s.StoreBatchAsync(It.Is<IEnumerable<string>>(b => b.Count() == 1000), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask)
            .Callback(() => cts.Cancel());

        // Act
        try
        {
            // The worker will run until the storage service callback cancels it
            await worker.ExecuteForTestingAsync(cts.Token);
        }
        catch (OperationCanceledException)
        {
            // This is expected as the test signals completion via cancellation
        }

        // Assert
        _mockStorageService.Verify(s => s.StoreBatchAsync(It.Is<IEnumerable<string>>(b => b.Count() == 1000), It.IsAny<CancellationToken>()), Times.Once);
        // We cannot easily verify the Commit call as it's on a temporary consumer.
        // The fact that the test completes and the storage was called is a good indicator.
    }

    [Fact]
    public async Task ExecuteAsync_Should_ProcessBatch_When_TimeoutIsReached()
    {
        // Arrange
        var worker = new TestableDataLakeSinkWorker(new NullLogger<DataLakeSinkWorker>(), _serviceProvider, _mockKafkaFactory.Object, _configuration);
        var cts = new CancellationTokenSource(TimeSpan.FromSeconds(7));
        var batchProcessed = new TaskCompletionSource<IEnumerable<string>>();

        var message = new ConsumeResult<Ignore, string> { Message = new Message<Ignore, string> { Value = "Event 1" }, TopicPartitionOffset = new TopicPartitionOffset("t", 0, 0) };
        var messageSent = false;

        _mockKafkaConsumer.Setup(c => c.Consume(It.IsAny<CancellationToken>()))
            .Returns(() =>
            {
                if (!messageSent)
                {
                    messageSent = true;
                    return message;
                }
                // Simulate no more messages arriving by blocking until cancelled
                cts.Token.WaitHandle.WaitOne();
                throw new OperationCanceledException();
            });

        _mockStorageService.Setup(s => s.StoreBatchAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask)
            .Callback<IEnumerable<string>, CancellationToken>((batch, _) => batchProcessed.SetResult(batch));

        // Act
        var workerTask = worker.ExecuteForTestingAsync(cts.Token);
        var completedTask = await Task.WhenAny(workerTask, batchProcessed.Task);

        // Assert
        Assert.True(batchProcessed.Task.IsCompletedSuccessfully, "The batch was not processed on timeout.");
        Assert.Single(await batchProcessed.Task);

        // Cleanup
        if (!cts.IsCancellationRequested) cts.Cancel();
        try { await workerTask; } catch (OperationCanceledException) { }
    }

    [Fact]
    public async Task ExecuteAsync_Should_NotCommit_When_StorageFails()
    {
        // Arrange
        var worker = new TestableDataLakeSinkWorker(new NullLogger<DataLakeSinkWorker>(), _serviceProvider, _mockKafkaFactory.Object, _configuration);
        var cts = new CancellationTokenSource();
        var storageCall = new TaskCompletionSource<bool>();

        var message = new ConsumeResult<Ignore, string> { Message = new Message<Ignore, string> { Value = "Event 1" }, TopicPartitionOffset = new TopicPartitionOffset("t",0,0) };

        _mockKafkaConsumer.Setup(c => c.Consume(It.IsAny<CancellationToken>()))
            .Returns(message)
            .Callback(() => cts.CancelAfter(500)); // Stop after a few messages

        _mockStorageService.Setup(s => s.StoreBatchAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .Returns(() =>
            {
                storageCall.SetResult(true);
                throw new InvalidOperationException("Storage Failed!");
            });

        // Act
        try { await worker.ExecuteForTestingAsync(cts.Token); } catch (OperationCanceledException) { }

        await Task.WhenAny(storageCall.Task, Task.Delay(1000));

        // Assert
        Assert.True(storageCall.Task.IsCompletedSuccessfully, "Storage service was never called.");
        _mockKafkaConsumer.Verify(c => c.Commit(It.IsAny<ConsumeResult<Ignore, string>>()), Times.Never);
        _mockKafkaConsumer.Verify(c => c.Commit(It.IsAny<IEnumerable<TopicPartitionOffset>>()), Times.Never);
    }
}
