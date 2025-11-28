using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;

using OpenTelemetry;
using OpenTelemetry.Context.Propagation;

using RabbitMQ.Client;
using RabbitMQ.Client.Events;

using StorIA.Core.Application.Interfaces;

namespace StorIA.Infrastructure.MessageBrokers
{
    /// <summary>
    /// Provides a production-ready implementation of <see cref="IMessageBroker"/> using RabbitMQ.
    /// Supports resilient publishing with publisher confirms, distributed tracing via OpenTelemetry,
    /// and topic-based routing.
    /// </summary>
    public class RabbitMqBroker : IMessageBroker, IDisposable, IAsyncDisposable
    {
        private const string ExchangeName = "storia.events";
        private IConnection? _connection;
        private IChannel? _publishChannel;
        private readonly ILogger<RabbitMqBroker> _logger;
        private readonly ConnectionFactory _factory;
        private readonly SemaphoreSlim _initializationLock = new(1, 1);
        private bool _isInitialized = false;

        // OpenTelemetry ActivitySource for tracing messaging operations.
        private static readonly ActivitySource ActivitySource = new ActivitySource("StorIA.RabbitMq");
        private static readonly TextMapPropagator Propagator = Propagators.DefaultTextMapPropagator;

        /// <summary>
        /// Initializes a new instance of the <see cref="RabbitMqBroker"/>.
        /// </summary>
        /// <param name="logger">Logger for diagnostic output.</param>
        public RabbitMqBroker(ILogger<RabbitMqBroker> logger)
        {
            _logger = logger;
            // TODO: Extract hostname to configuration.
            _factory = new ConnectionFactory() { HostName = "rabbitmq" };
        }

        private async Task EnsureInitializedAsync()
        {
            if (_isInitialized) return;

            await _initializationLock.WaitAsync();
            try
            {
                if (_isInitialized) return;

                _connection = await _factory.CreateConnectionAsync();

                // Enable publisher confirms by setting PublisherConfirmationsEnabled to true
                var channelOptions = new CreateChannelOptions(
                    publisherConfirmationsEnabled: true,
                    publisherConfirmationTrackingEnabled: true
                );

                _publishChannel = await _connection.CreateChannelAsync(channelOptions);

                _isInitialized = true;
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Failed to connect to RabbitMQ");
                throw;
            }
            finally
            {
                _initializationLock.Release();
            }
        }

        /// <summary>
        /// Publishes a message to the specified exchange using the given routing key.
        /// </summary>
        public async Task PublishAsync<T>(T message, string exchange, string routingKey) where T : class
        {
            await EnsureInitializedAsync();

            if (_publishChannel == null) throw new InvalidOperationException("RabbitMQ channel is not initialized.");

            // Start a new OTel activity for the publish operation
            using var activity = ActivitySource.StartActivity($"RabbitMQ.Publish:{exchange}", ActivityKind.Producer);

            var messageBody = JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(messageBody);

            await _publishChannel.ExchangeDeclareAsync(exchange, ExchangeType.Topic, durable: true);

            var properties = new BasicProperties
            {
                Persistent = true,
                Headers = new Dictionary<string, object?>()
            };

            // Inject trace context into message headers for distributed tracing
            var propagationContext = new PropagationContext(activity?.Context ?? Activity.Current?.Context ?? default, Baggage.Current);
            Propagator.Inject(propagationContext, properties.Headers, (headers, key, value) =>
            {
                if (headers != null) headers[key] = value;
            });

            activity?.SetTag("messaging.system", "rabbitmq");
            activity?.SetTag("messaging.destination", exchange);
            activity?.SetTag("messaging.destination_kind", "topic");
            activity?.SetTag("messaging.rabbitmq.routing_key", routingKey);

            // BasicPublishAsync with publisher confirms implicitly awaited if enabled on channel creation
            await _publishChannel.BasicPublishAsync(exchange: exchange, routingKey: routingKey, mandatory: false, basicProperties: properties, body: body);
        }

        /// <summary>
        /// Subscribes to a queue and binds it to the default exchange with the specified routing key.
        /// </summary>
        public void Subscribe<T>(string queue, Func<T, Task> handle) where T : class
        {
            // Since Subscribe is synchronous in the interface but initialization is async,
            // we fire-and-forget the subscription setup. Ideally, the interface should return Task.
            _ = SubscribeAsync(queue, handle);
        }

        private async Task SubscribeAsync<T>(string queue, Func<T, Task> handle) where T : class
        {
            try
            {
                await EnsureInitializedAsync();
                if (_connection == null) throw new InvalidOperationException("Connection not initialized");

                // Create a dedicated channel for this subscription
                var consumerChannel = await _connection.CreateChannelAsync();
                var eventType = typeof(T).Name;

                await consumerChannel.ExchangeDeclareAsync(ExchangeName, ExchangeType.Topic, durable: true);
                await consumerChannel.QueueDeclareAsync(queue, durable: true, exclusive: false, autoDelete: false, arguments: null);
                await consumerChannel.QueueBindAsync(queue, ExchangeName, routingKey: eventType);

                var consumer = new AsyncEventingBasicConsumer(consumerChannel);
                consumer.ReceivedAsync += async (sender, ea) =>
                {
                    // Extract trace context from headers
                    var parentContext = Propagator.Extract(default, ea.BasicProperties.Headers, (headers, key) =>
                    {
                        if (headers != null && headers.TryGetValue(key, out var value) && value != null)
                        {
                            if (value is byte[] bytes) return new[] { Encoding.UTF8.GetString(bytes) };
                            return new[] { value.ToString() ?? string.Empty };
                        }
                        return Array.Empty<string>();
                    });

                    Baggage.Current = parentContext.Baggage;

                    using var activity = ActivitySource.StartActivity($"RabbitMQ.Process:{queue}", ActivityKind.Consumer, parentContext.ActivityContext);

                    var body = ea.Body.ToArray();
                    var messageJson = Encoding.UTF8.GetString(body);

                    // Safe deserialization
                    T? message = null;
                    try
                    {
                        message = JsonSerializer.Deserialize<T>(messageJson);
                    }
                    catch (JsonException ex)
                    {
                        _logger.LogError(ex, "Failed to deserialize message from queue '{Queue}'", queue);
                        // Dead letter or simply ack to remove poison message?
                        // For now, we NACK without requeue to drop it (or send to DLX if configured)
                         await consumerChannel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false);
                         return;
                    }

                    try
                    {
                        if (message != null)
                        {
                            await handle(message);
                        }
                        else
                        {
                            _logger.LogWarning("Deserialized message from queue '{Queue}' was null. Skipping.", queue);
                        }
                        // ACK: Message processed successfully
                        await consumerChannel.BasicAckAsync(ea.DeliveryTag, multiple: false);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing message from queue '{Queue}'", queue);
                        activity?.SetStatus(ActivityStatusCode.Error, ex.ToString());
                        // NACK: Processing failed, requeue the message
                        await consumerChannel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: true);
                    }
                };

                await consumerChannel.BasicConsumeAsync(queue: queue, autoAck: false, consumer: consumer);
                _logger.LogInformation("Subscribed to queue '{Queue}' and bound to exchange '{Exchange}' with routing key '{RoutingKey}'", queue, ExchangeName, eventType);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Failed to set up subscription for queue '{Queue}'", queue);
            }
        }

        public void Dispose()
        {
            DisposeAsync().AsTask().Wait();
        }

        public async ValueTask DisposeAsync()
        {
            if (_publishChannel != null)
            {
                await _publishChannel.CloseAsync();
                _publishChannel.Dispose();
            }

            if (_connection != null)
            {
                await _connection.CloseAsync();
                await _connection.DisposeAsync();
            }

            _initializationLock.Dispose();
        }
    }
}
