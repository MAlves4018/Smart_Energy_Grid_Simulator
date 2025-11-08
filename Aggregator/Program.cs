using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.Messages;

await Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((ctx, cfg) =>
    {
        cfg.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
    })
    .ConfigureServices((ctx, services) =>
    {
        services.AddHostedService<TickConsumer>();
    })
    .RunConsoleAsync();

public sealed class TickConsumer : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory { HostName = "localhost" };
        await using var conn = await factory.CreateConnectionAsync(stoppingToken);
        await using var ch = await conn.CreateChannelAsync(cancellationToken: stoppingToken);

        await ch.ExchangeDeclareAsync("energy.time.tick", ExchangeType.Fanout, durable: true, cancellationToken: stoppingToken);
        var q = await ch.QueueDeclareAsync(queue: "", durable: false, exclusive: true, autoDelete: true, cancellationToken: stoppingToken);
        await ch.QueueBindAsync(q.QueueName, "energy.time.tick", "", cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(ch);
        consumer.ReceivedAsync += async (_, ea) =>
        {
            var json = System.Text.Encoding.UTF8.GetString(ea.Body.ToArray());
            var msg = JsonSerializer.Deserialize<TimeTickMessage>(json)!;
            Console.WriteLine($"[TICK] #{msg.TickNumber} @ {msg.SimulatedTime:yyyy-MM-dd HH:mm}");
            await ch.BasicAckAsync(ea.DeliveryTag, multiple: false, cancellationToken: stoppingToken);
        };

        await ch.BasicConsumeAsync(q.QueueName, autoAck: false, consumer: consumer, cancellationToken: stoppingToken);

        // manter vivo até cancelamento
        try { await Task.Delay(Timeout.Infinite, stoppingToken); }
        catch (TaskCanceledException) { /* noop */ }
    }
}