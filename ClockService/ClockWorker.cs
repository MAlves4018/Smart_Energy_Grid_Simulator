using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Shared.Messages;
using Shared.Time;

namespace ClockService;

/*
 * Summary:
 *     Simple demo background service that publishes basic "ClockTick"
 *     messages to RabbitMQ at a fixed real-time interval.
 *
 * Responsibilities:
 *     - Declare the RabbitMQ topology on startup via IRabbitMqService.
 *     - Periodically (e.g. every 1 second) publish a ClockTick message
 *       with the current UTC timestamp and a monotonically increasing
 *       sequence number to the "energy.time.tick" exchange.
 *
 * Why this exists:
 *     This worker is mainly a smoke test to validate that the hosting,
 *     dependency injection and RabbitMQ infrastructure are wired correctly
 *     before introducing the more realistic TimeTickMessage-based clock.
 */

public sealed class ClockWorker(ILogger<ClockWorker> log, IRabbitMqService bus) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        log.LogInformation("ClockWorker starting...");

        // Ensure exchanges/queues exist
        await bus.DeclareTopologyAsync(stoppingToken);

        var seq = 0;

        while (!stoppingToken.IsCancellationRequested)
        {
            var msg = new TimeTickMessage
            {
                SimulatedTime = DateTime.UtcNow,
                TickNumber  = seq++
            };

            await bus.PublishAsync(
                exchange: "energy.time.tick",
                routingKey: "",
                message: msg,
                ct: stoppingToken);

            log.LogInformation("Published tick {Seq} at {Time:o}", msg.TickNumber, msg.SimulatedTime);
        }

        log.LogInformation("ClockWorker stopping.");
    }
}