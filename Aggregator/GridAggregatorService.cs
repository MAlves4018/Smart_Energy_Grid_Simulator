using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared;
using Shared.Messages;

/*
 * Summary:
 *     Background service that aggregates energy readings from all simulators
 *     and publishes a per-tick grid balance.
 *
 * Responsibilities:
 *     - Connect to RabbitMQ and declare the required exchanges and queues
 *       for readings, meter registry and grid balance.
 *     - Consume MeterRegistrationMessage events to maintain a map of meter
 *       ids to MeterType (producer vs. consumer).
 *     - Consume EnergyReadingMessage events and, for each simulated
 *       timestamp, accumulate total production, total consumption and the
 *       set of active meters.
 *     - Detect when the timestamp changes, publish a GridBalanceMessage to
 *       the "energy.balance" exchange, and reset accumulators for the next
 *       tick.
 *
 * Why this exists:
 *     This service implements the "Grid Aggregator" required by Assignment 02:
 *     a process that listens to all meter readings, keeps per-tick statistics
 *     of the distributed energy grid, and exposes the current balance as a
 *     stream of messages for monitoring or further processing.
 */

namespace Aggregator;

public sealed class GridAggregatorService(ILogger<GridAggregatorService> log) : BackgroundService
{
    private double _totalProduction;
    private double _totalConsumption;
    private DateTime _currentTimestamp;
    private readonly HashSet<string> _activeMeters = new();

    private readonly Dictionary<string, MeterType> _meterTypes = new();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory { HostName = "localhost" };
        await using var conn = await factory.CreateConnectionAsync(stoppingToken);
        await using var ch = await conn.CreateChannelAsync(cancellationToken: stoppingToken);
        
        await ch.ExchangeDeclareAsync("energy.readings", ExchangeType.Topic, durable: true, cancellationToken: stoppingToken);
        await ch.ExchangeDeclareAsync("energy.registry", ExchangeType.Fanout, durable: true, cancellationToken: stoppingToken);
        await ch.ExchangeDeclareAsync("energy.balance", ExchangeType.Fanout, durable: true, cancellationToken: stoppingToken);

        var readingsQ = await ch.QueueDeclareAsync(
            queue: "energy.aggregator.readings",
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: stoppingToken);

        await ch.QueueBindAsync(
            queue: readingsQ.QueueName,
            exchange: "energy.readings",
            routingKey: "energy.readings.#",
            cancellationToken: stoppingToken);

        var registryQ = await ch.QueueDeclareAsync(
            queue: "energy.aggregator.registry",
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: stoppingToken);

        await ch.QueueBindAsync(
            queue: registryQ.QueueName,
            exchange: "energy.registry",
            routingKey: "",
            cancellationToken: stoppingToken);

        var registryConsumer = new AsyncEventingBasicConsumer(ch);
        registryConsumer.ReceivedAsync += async (_, ea) =>
        {
            var json = Encoding.UTF8.GetString(ea.Body.ToArray());
            var msg = JsonSerializer.Deserialize<MeterRegistrationMessage>(json)!;

            _meterTypes[msg.MeterId] = msg.Type;
            log.LogInformation("Registered meter {Id} ({Name}) of type {Type}",
                msg.MeterId, msg.MeterName, msg.Type);

            await ch.BasicAckAsync(ea.DeliveryTag, false, stoppingToken);
        };

        await ch.BasicConsumeAsync(
            queue: registryQ.QueueName,
            autoAck: false,
            consumer: registryConsumer,
            cancellationToken: stoppingToken);

        var readingsConsumer = new AsyncEventingBasicConsumer(ch);
        readingsConsumer.ReceivedAsync += async (_, ea) =>
        {
            var json = Encoding.UTF8.GetString(ea.Body.ToArray());
            var msg = JsonSerializer.Deserialize<EnergyReadingMessage>(json)!;

            await HandleReadingAsync(ch, msg, ea.DeliveryTag, stoppingToken);
        };

        await ch.BasicConsumeAsync(
            queue: readingsQ.QueueName,
            autoAck: false,
            consumer: readingsConsumer,
            cancellationToken: stoppingToken);

        log.LogInformation("Grid Aggregator is running. Waiting for readings and registry events...");

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (TaskCanceledException)
        {
            if (_currentTimestamp != default)
                await PublishBalanceAsync(ch, _currentTimestamp, stoppingToken);
        }
    }

    private async Task HandleReadingAsync(IChannel ch, EnergyReadingMessage msg, ulong deliveryTag, CancellationToken ct)
    {
        log.LogInformation(
            "Reading received: Meter={MeterId}, Type={Type}, Time={Ts:O}, Energy={Energy:F2} kWh",
            msg.MeterId, msg.Type, msg.Timestamp, msg.EnergyKwh);
        if (_currentTimestamp == default)
            _currentTimestamp = msg.Timestamp;

        // Novo tick? Fecha o anterior e começa outro
        if (msg.Timestamp != _currentTimestamp)
        {
            await PublishBalanceAsync(ch, _currentTimestamp, ct);

            _currentTimestamp = msg.Timestamp;
            _totalProduction = 0;
            _totalConsumption = 0;
            _activeMeters.Clear();
        }

        if (!_meterTypes.TryGetValue(msg.MeterId, out var type))
        {
            type = msg.Type;
            _meterTypes[msg.MeterId] = type;
        }

        if (type == MeterType.Producer)
            _totalProduction += msg.EnergyKwh;
        else
            _totalConsumption += msg.EnergyKwh;

        _activeMeters.Add(msg.MeterId);

        await ch.BasicAckAsync(deliveryTag, false, ct);
    }

    private async Task PublishBalanceAsync(IChannel ch, DateTime ts, CancellationToken ct)
    {
        var balance = new GridBalanceMessage(_activeMeters.ToList())
        {
            Timestamp        = ts,
            TotalProduction  = _totalProduction,
            TotalConsumption = _totalConsumption,
            GridBalance      = _totalProduction - _totalConsumption
        };

        var json = JsonSerializer.Serialize(balance);
        var body = Encoding.UTF8.GetBytes(json);

        var props = new BasicProperties
        {
            ContentType = "application/json"
        };

        await ch.BasicPublishAsync(
            exchange: "energy.balance",
            routingKey: "",
            mandatory: false,
            basicProperties: props,
            body: body,
            cancellationToken: ct);

        var nowUtc = DateTime.UtcNow;
        
        log.LogInformation(
            "Grid balance at {Time}: Prod={Prod:F2} (published at {PublishedUtc}), Cons={Cons:F2}, Bal={Bal:F2}, Active={Count}",
            ts, nowUtc.ToString("O"),balance.TotalProduction, balance.TotalConsumption,
            balance.GridBalance, balance.ActiveMeterIds.Count);
    }

}