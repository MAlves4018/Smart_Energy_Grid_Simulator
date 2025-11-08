using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared;
using Shared.Messages;

namespace ClockService;

public sealed class ClockHostedService : BackgroundService
{
    private readonly ILogger<ClockHostedService> _log;
    private readonly IRabbitMqService _mq;
    private readonly SimulationConfiguration _sim;
    private DateTime _current;
    private long _tick;

    public ClockHostedService(ILogger<ClockHostedService> log, IRabbitMqService mq, IOptions<SimulationConfiguration> sim)
    {
        _log = log; _mq = mq; _sim = sim.Value;
        _current = _sim.StartTime;
        _tick = 0;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await _mq.DeclareTopologyAsync(stoppingToken);

        var realDelayMs = (int)Math.Max(1, 1000.0 / Math.Max(0.1, _sim.SpeedFactor)); // 1s/SF
        _log.LogInformation("Clock started at {Start} (SF={SF})", _current, _sim.SpeedFactor);

        while (!stoppingToken.IsCancellationRequested)
        {
            var msg = new TimeTickMessage { SimulatedTime = _current, TickNumber = _tick++ };
            await _mq.PublishAsync("energy.time.tick", "", msg, stoppingToken);
            _current = _current.AddMinutes(15);
            await Task.Delay(realDelayMs, stoppingToken);
        }
    }
}