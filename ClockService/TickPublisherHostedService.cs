using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared;
using Shared.Messages;
using Shared.Time;

namespace ClockService;

/*
 * Summary:
 *     Hosted service that publishes TimeTickMessage events to RabbitMQ based
 *     on the configured simulation clock.
 *
 * Responsibilities:
 *     - On startup, declare the common RabbitMQ topology via IRabbitMqService.
 *     - Read SimulationConfiguration (start time and speed factor) from
 *       IOptionsMonitor.
 *     - Run a background loop that, on each iteration:
 *         * Builds a TimeTickMessage with the current simulated time,
 *           tick number and a fixed 15-minute interval.
 *         * Publishes the tick to the "energy.time.tick" exchange.
 *         * Advances the simulated time and waits in real time according to
 *           the speed factor (e.g. 1s real = 15min simulated).
 *
 * Why this exists:
 *     Assignment 02 requires a centralized ClockService that broadcasts
 *     simulation time ticks to all simulators. This hosted service is a
 *     straightforward implementation of that behavior using the shared
 *     IRabbitMqService abstraction.
 */

public sealed class TickPublisherHostedService(
    ILogger<TickPublisherHostedService> log,
    IRabbitMqService bus,
    IOptionsMonitor<SimulationConfiguration> simOptions
) : IHostedService
{
    private CancellationTokenSource? _cts;

    public async Task StartAsync(CancellationToken ct)
    {
        _cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        await bus.DeclareTopologyAsync(ct);

        _ = RunAsync(_cts.Token);
    }

    public Task StopAsync(CancellationToken ct)
    {
        _cts?.Cancel();
        return Task.CompletedTask;
    }

    private async Task RunAsync(CancellationToken ct)
    {
        var cfg = simOptions.CurrentValue;
        var simTime = cfg.StartTime;
        var tickNumber = 0L;
        var simInterval = TimeSpan.FromMinutes(15);

        var realDelay = TimeSpan.FromSeconds(1.0 / Math.Max(0.1, cfg.SpeedFactor));

        while (!ct.IsCancellationRequested)
        {
            var msg = new TimeTickMessage
            {
                SimulatedTime = simTime,
                TickNumber = tickNumber,
                Interval = simInterval
            };

            await bus.PublishAsync("energy.time.tick", routingKey: "", message: msg, ct);

            log.LogInformation("Tick #{Tick} @ {Time}", tickNumber, simTime);

            tickNumber++;
            simTime = simTime.Add(simInterval);
            try { await Task.Delay(realDelay, ct); }
            catch (TaskCanceledException) { /* ignore */ }
        }
    }
}
