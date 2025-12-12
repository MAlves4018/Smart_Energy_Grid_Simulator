using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.Messages;

namespace ClockService;

/*
 * Summary:
 *     Concrete implementation of IRabbitMqService for the energy simulation.
 *
 * Responsibilities:
 *     - Manage the underlying RabbitMQ connection and channel.
 *     - Provide an async factory (CreateAsync) that reads RabbitConfig from
 *       options and opens the connection/channel.
 *     - Declare the common AMQP topology (exchanges and queues) used by the
 *       clock, simulators and aggregator in an idempotent way.
 *     - Provide generic JSON-based PublishAsync<T> and SubscribeAsync<T>
 *       methods for message publishing and consumption.
 *     - Provide DeclareSimulatorTimeQueueAsync to create and bind the
 *       per-simulator time queue to the "energy.time.tick" exchange.
 *     - Dispose all RabbitMQ resources asynchronously on shutdown.
 *
 * Why this exists:
 *     Instead of having each service (ClockService, simulator host, etc.)
 *     re-implement RabbitMQ wiring, this shared service encapsulates all
 *     connection management and messaging patterns in one place, improving
 *     reuse, consistency and testability.
 */

public sealed class RabbitMqService : IRabbitMqService
{
    private readonly ILogger<RabbitMqService> _log;
    private readonly RabbitConfig _config;
    private readonly IConnection _connection;
    private readonly IChannel _channel;
    private readonly ClockService.IChannelAdapter _channelAdapter;

    private RabbitMqService(ILogger<RabbitMqService> log, RabbitConfig config, IConnection connection, IChannel channel, IChannelAdapter channelAdapter)
    {
        _log = log;
        _config = config;
        _connection = connection;
        _channel = channel;
        _channelAdapter = channelAdapter;

        // Log shutdown events to help diagnosing broker/connection issues.
        _connection.ConnectionShutdownAsync += (_, ea) =>
        {
            _log.LogWarning("RabbitMQ connection shutdown: {ReplyText} (Code={ReplyCode})",
                ea.ReplyText, ea.ReplyCode);
            return Task.CompletedTask;
        };

        _channel.CallbackExceptionAsync += (_, ea) =>
        {
            _log.LogError(ea.Exception, "RabbitMQ channel callback exception");
            return Task.CompletedTask;
        };
    }

    public async Task<string> DeclareSimulatorTimeQueueAsync(string meterId, CancellationToken ct = default)
    {
        var queueName = $"energy.simulator.{meterId}.time";

        try
        {
            var q = await _channel.QueueDeclareAsync(
                queue: queueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                cancellationToken: ct);

            await _channel.QueueBindAsync(
                queue: q.QueueName,
                exchange: "energy.time.tick",
                routingKey: "",
                cancellationToken: ct);

            _log.LogInformation(
                "Declared and bound simulator time queue {Queue} to exchange {Exchange}",
                q.QueueName, "energy.time.tick");

            return q.QueueName;
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Failed to declare/bind simulator time queue for meter {MeterId}", meterId);
            throw;
        }
    }

    // Async factory with basic resilience settings.
    public static async Task<RabbitMqService> CreateAsync(
        ILogger<RabbitMqService> log,
        IOptionsMonitor<RabbitConfig> cfg)
    {
        var config = cfg.CurrentValue;
        var factory = new ConnectionFactory
        {
            HostName = config.Host,
            Port = config.Port,
            UserName = config.Username,
            Password = config.Password,

            // Error-handling / resilience flags:
            AutomaticRecoveryEnabled = true,      // reconnect on network failure
            TopologyRecoveryEnabled = true,       // try to restore queues/bindings
            NetworkRecoveryInterval = TimeSpan.FromSeconds(10),
        };

        try
        {
            var connection = await factory.CreateConnectionAsync();
            var channel = await connection.CreateChannelAsync();
            var channelAdapter = new ChannelAdapter(channel);
            log.LogInformation("RabbitMQ async connection established to {Host}:{Port}", config.Host, config.Port);
            return new RabbitMqService(log, config, connection, channel, channelAdapter);
        }
        catch (Exception ex)
        {
            log.LogError(ex,
                "Failed to establish RabbitMQ connection to {Host}:{Port} with user {User}",
                config.Host, config.Port, config.Username);
            throw;
        }
    }

    // Exchanges and Queues
    public async Task DeclareTopologyAsync(CancellationToken ct = default)
    {
        try
        {
            await _channel.ExchangeDeclareAsync("energy.time.tick", ExchangeType.Fanout, durable: true, cancellationToken: ct);
            await _channel.ExchangeDeclareAsync("energy.readings", ExchangeType.Topic, durable: true, cancellationToken: ct);
            await _channel.ExchangeDeclareAsync("energy.registry", ExchangeType.Fanout, durable: true, cancellationToken: ct);
            await _channel.ExchangeDeclareAsync("energy.balance", ExchangeType.Fanout, durable: true, cancellationToken: ct);

            await _channel.QueueDeclareAsync(
                queue: "energy.time.control",
                durable: true,
                exclusive: false,
                autoDelete: false,
                cancellationToken: ct);

            // ===== Aggregator: readings queue =====
            var readingsQueue = await _channel.QueueDeclareAsync(
                queue: "energy.aggregator.readings",
                durable: true,
                exclusive: false,
                autoDelete: false,
                cancellationToken: ct);

            await _channel.QueueBindAsync(
                queue: readingsQueue.QueueName,
                exchange: "energy.readings",
                routingKey: "energy.readings.#",
                cancellationToken: ct);

            // ===== Aggregator: registry queue =====
            var registryQueue = await _channel.QueueDeclareAsync(
                queue: "energy.aggregator.registry",
                durable: true,
                exclusive: false,
                autoDelete: false,
                cancellationToken: ct);

            await _channel.QueueBindAsync(
                queue: registryQueue.QueueName,
                exchange: "energy.registry",
                routingKey: "",
                cancellationToken: ct);

            _log.LogInformation("RabbitMQ topology declared successfully");
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Failed to declare RabbitMQ topology");
            throw;
        }
    }

    // Publishes messages in JSON with basic error handling + logging.
    public async Task PublishAsync<T>(string exchange, string routingKey, T message, CancellationToken ct = default)
    {
        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);
        var props = new BasicProperties { ContentType = "application/json" };

        try
        {
            await _channelAdapter.BasicPublishAsync(
                exchange: exchange,
                routingKey: routingKey,
                mandatory: false,
                properties: props,
                body: body,
                cancellationToken: ct
            );

            _log.LogDebug("Published message to {Exchange} with routing key {Key}: {Json}",
                exchange, routingKey, json);
        }
        catch (Exception ex)
        {
            _log.LogError(ex,
                "Failed to publish message to {Exchange} with routing key {Key}: {Json}",
                exchange, routingKey, json);
            throw;
        }
    }

    // Asynchronous subscription with per-message error handling.
    public async Task<IDisposable> SubscribeAsync<T>(
        string queueName,
        Func<T, Task> handler,
        CancellationToken ct = default)
    {
        var consumer = new AsyncEventingBasicConsumer(_channel);

        consumer.ReceivedAsync += async (_, ea) =>
        {
            // If the host is shutting down, avoid processing new messages.
            if (ct.IsCancellationRequested)
            {
                return;
            }

            try
            {
                var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                var obj = JsonSerializer.Deserialize<T>(json);

                if (obj is null)
                {
                    _log.LogWarning("Failed to deserialize message from queue {Queue} as {Type}. JSON: {Json}",
                        queueName, typeof(T).Name, json);

                    await _channelAdapter.BasicNackAsync(
                        ea.DeliveryTag,
                        multiple: false,
                        requeue: false,
                        cancellationToken: ct);
                    return;
                }

                await handler(obj);

                await _channelAdapter.BasicAckAsync(
                    ea.DeliveryTag,
                    multiple: false,
                    cancellationToken: ct);
            }
            catch (Exception ex)
            {
                _log.LogError(ex,
                    "Error handling message from queue {Queue}. DeliveryTag={Tag}",
                    queueName, ea.DeliveryTag);

                try
                {
                    // Do not requeue by default to avoid poison-message loops.
                    await _channelAdapter.BasicNackAsync(
                        ea.DeliveryTag,
                        multiple: false,
                        requeue: false,
                        cancellationToken: ct);
                }
                catch (Exception nackEx)
                {
                    _log.LogWarning(nackEx,
                        "Failed to Nack message from queue {Queue}. DeliveryTag={Tag}",
                        queueName, ea.DeliveryTag);
                }
            }
        };

        var consumerTag = await _channelAdapter.BasicConsumeAsync(
            queue: queueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: ct);

        _log.LogInformation("Subscribed async consumer to queue: {Queue} (Tag={Tag})", queueName, consumerTag);

        // Tie subscription lifetime to IDisposable, and also to the cancellation token.
        var subscription = new Subscription(_channelAdapter, consumerTag);
        ct.Register(() =>
        {
            try
            {
                subscription.Dispose();
            }
            catch (Exception ex)
            {
                _log.LogWarning(ex, "Error cancelling consumer for queue {Queue}", queueName);
            }
        });

        return subscription;
    }

    // Asynchronous closing 
    public async ValueTask DisposeAsync()
    {
        try
        {
            if (_channel.IsOpen)
            {
                await _channel.CloseAsync();
            }

            await _channel.DisposeAsync();

            if (_connection.IsOpen)
            {
                await _connection.CloseAsync();
            }

            await _connection.DisposeAsync();
        }
        catch (Exception ex)
        {
            _log.LogWarning(ex, "Error disposing RabbitMQ resources");
        }
    }

    private sealed class Subscription(IChannelAdapter  ch, string tag) : IDisposable
    {
        private bool _disposed;

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            try
            {
                _ = ch.BasicCancelAsync(tag, CancellationToken.None);
            }
            catch
            {
            }
        }
    }
}

public sealed class RabbitConfig
{
    public string Host { get; init; } = "localhost";
    public int Port { get; init; } = 5672;
    public string Username { get; init; } = "guest";
    public string Password { get; init; } = "guest";
}
