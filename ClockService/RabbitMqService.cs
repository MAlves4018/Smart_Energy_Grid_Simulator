using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ClockService;

public interface IRabbitMqService : IAsyncDisposable
{
    Task DeclareTopologyAsync(CancellationToken ct = default);
    Task PublishAsync<T>(string exchange, string routingKey, T message, CancellationToken ct = default);
    Task<IDisposable> SubscribeAsync<T>(string queueName, Func<T, Task> handler, CancellationToken ct = default);
}

public sealed class RabbitMqService : IRabbitMqService
{
    private readonly ILogger<RabbitMqService> _log;
    private readonly RabbitConfig _config;
    private readonly IConnection _connection;
    private readonly IChannel _channel;

    private RabbitMqService(ILogger<RabbitMqService> log, RabbitConfig config, IConnection connection, IChannel channel)
    {
        _log = log;
        _config = config;
        _connection = connection;
        _channel = channel;
    }

    // Factory async (construção assíncrona)
    public static async Task<RabbitMqService> CreateAsync(ILogger<RabbitMqService> log, IOptionsMonitor<RabbitConfig> cfg)
    {
        var config = cfg.Value;
        var factory = new ConnectionFactory
        {
            HostName = config.Host,
            Port = config.Port,
            UserName = config.Username,
            Password = config.Password
        };

        var connection = await factory.CreateConnectionAsync();
        var channel = await connection.CreateChannelAsync();

        log.LogInformation("RabbitMQ async connection established to {Host}:{Port}", config.Host, config.Port);
        return new RabbitMqService(log, config, connection, channel);
    }

    //  Criação de Exchanges e Queues
    public async Task DeclareTopologyAsync(CancellationToken ct = default)
    {
        await _channel.ExchangeDeclareAsync("energy.time.tick", ExchangeType.Fanout, durable: true, cancellationToken: ct);
        await _channel.ExchangeDeclareAsync("energy.readings", ExchangeType.Topic, durable: true, cancellationToken: ct);
        await _channel.ExchangeDeclareAsync("energy.registry", ExchangeType.Fanout, durable: true, cancellationToken: ct);
        await _channel.ExchangeDeclareAsync("energy.balance", ExchangeType.Fanout, durable: true, cancellationToken: ct);
        await _channel.QueueDeclareAsync("energy.time.control", durable: true, exclusive: false, autoDelete: false, cancellationToken: ct);

        _log.LogInformation("RabbitMQ topology declared successfully");
    }

    //  Publicar mensagens em JSON
    public async Task PublishAsync<T>(string exchange, string routingKey, T message, CancellationToken ct = default)
    {
        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);
        var props = new BasicProperties { ContentType = "application/json" };
        await _channel.BasicPublishAsync<BasicProperties>(
            exchange: exchange,
            routingKey: routingKey,
            mandatory: false,
            basicProperties: props,
            body: body,
            cancellationToken: ct
        );

        _log.LogDebug("Published message to {Exchange}: {Json}", exchange, json);
    }

    //  Subscrição assíncrona
    public async Task<IDisposable> SubscribeAsync<T>(string queueName, Func<T, Task> handler, CancellationToken ct = default)
    {
        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += async (_, ea) =>
        {
            var json = Encoding.UTF8.GetString(ea.Body.ToArray());
            var obj = JsonSerializer.Deserialize<T>(json)!;
            await handler(obj);
            await _channel.BasicAckAsync(ea.DeliveryTag, multiple: false, cancellationToken: ct);
        };

        var consumerTag = await _channel.BasicConsumeAsync(queue: queueName, autoAck: false, consumer: consumer, cancellationToken: ct);
        _log.LogInformation("Subscribed async consumer to queue: {Queue}", queueName);

        return new Subscription(_channel, consumerTag);
    }

    //  Encerramento assíncrono
    public async ValueTask DisposeAsync()
    {
        try
        {
            await _channel.CloseAsync();
            await _channel.DisposeAsync();
            await _connection.CloseAsync();
            await _connection.DisposeAsync();
        }
        catch (Exception ex)
        {
            _log.LogWarning(ex, "Error disposing RabbitMQ resources");
        }
    }

    private sealed class Subscription(IChannel ch, string tag) : IDisposable
    {
        private bool _disposed;

        public void Dispose()
        {
            if (_disposed) return;
            try { ch.BasicCancelAsync(tag); } catch { /* ignore */ }
            _disposed = true;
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
