using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared.Messages; // onde tens TimeTickMessage/ClockCommand/ClockControlMessage

namespace ClockService;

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

        _ = RunAsync(_cts.Token); // fire-and-forget (host controla o ciclo de vida)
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

        // intervalo real = 1s / SpeedFactor (ex.: SpeedFactor=1 → 1s por tick)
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

            // avança o tempo simulado 15 minutos e espera no relógio real
            tickNumber++;
            simTime = simTime.Add(simInterval);
            try { await Task.Delay(realDelay, ct); }
            catch (TaskCanceledException) { /* ignore */ }
        }
    }
}

public sealed class SimulationConfiguration
{
    public TimeSpan TickInterval { get; set; } = TimeSpan.FromSeconds(1); // não usado acima, mas mantém
    public DateTime StartTime { get; set; } = DateTime.UtcNow;
    public double SpeedFactor { get; set; } = 1.0;
}
