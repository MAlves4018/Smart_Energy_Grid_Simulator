using Energy_Meter_Simulation.Domain.Meters.Producers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared.Messages;
using Shared.Time;
using Shared;
using SimulatorHost;

public sealed class MeterSimulatorService : BackgroundService
{
    private readonly ILogger<MeterSimulatorService> _log;
    private readonly IRabbitMqService _mq;
    private readonly IEnergyMeter _meter;
    private readonly ITimeSyncedMeter _adapter;
    private readonly string _meterId;

    public MeterSimulatorService(
        ILogger<MeterSimulatorService> log,
        IRabbitMqService mq,
        IServiceProvider sp,
        IOptionsMonitor<MeterRuntimeOptions> opts)
    {
        _log = log; _mq = mq;

        // Para o exemplo, criamos um HydroPlant pela tua fábrica/DI
        _meter = sp.GetRequiredService<HydroPlantMeter>(); // ou via IMeterFactory se preferires
        _adapter = new TimeSyncedMeterAdapter(_meter, mq, _log);
        _meterId = opts.CurrentValue.Id ?? "hydro-001";
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await _mq.DeclareTopologyAsync(stoppingToken);

        // Queue específica do simulador para receber tick (bind ao fanout fora; aqui só consumimos)
        var q = $"energy.simulator.{_meterId}.time";
        // Garante a queue e o binding
        // (num serviço mais completo faríamos declare/bind; para mínimo, assume-se criada externamente
        // ou acrescenta aqui Basic methods)

        await _mq.SubscribeAsync<TimeTickMessage>(q, tick => _adapter.OnTimeTickAsync(tick, stoppingToken), stoppingToken);

        _log.LogInformation("Simulator for {Name} awaiting ticks on {Queue}", _meter.Name, q);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}

public sealed class MeterRuntimeOptions { public string? Id { get; set; } public string? Name { get; set; } }