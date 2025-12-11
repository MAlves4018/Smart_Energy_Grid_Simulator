using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared;
using Shared.Messages;
using Shared.Time;

namespace SimulatorHost;
/*
 * Summary:
 *     Background service that hosts a single energy meter simulator and
 *     wires it to the centralized clock via RabbitMQ.
 *
 * Responsibilities:
 *     - Read MeterRuntimeOptions (id, type, name) from configuration.
 *     - Construct the appropriate IEnergyMeter implementation (hydro, solar,
 *       wind, office, production line, furnace) using dependency injection.
 *     - Create a TimeSyncedMeterAdapter that will translate time ticks into
 *       energy readings and publish them.
 *     - Declare the RabbitMQ topology and publish a MeterRegistrationMessage
 *       to the "energy.registry" exchange on startup.
 *     - Declare the per-simulator time queue, subscribe to TimeTickMessage
 *       events, and delegate each tick to the adapter.
 *
 * Why this exists:
 *     This class implements the simulator "process" required by Assignment 02:
 *     a separate host that exposes a single meter, registers it, listens for
 *     time signals from the ClockService, and produces readings back into the
 *     messaging infrastructure.
 */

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
        _log = log;
        _mq = mq;

        var cfg = opts.CurrentValue;

        // Meter ID
        _meterId = cfg.Id ?? "meter-001";

        // Meter Type
        var meterType = (cfg.Type ?? "hydro").ToLowerInvariant();

        // Nome
        var friendlyName = cfg.Name ?? _meterId;

        // ILogger<>, IOptions<MeterConfiguration>, etc.
        IEnergyMeter selected = meterType switch
        {
            "hydro" or "hydroplant" => new HydroPlantMeter(
                sp.GetRequiredService<ILogger<HydroPlantMeter>>(),
                sp.GetRequiredService<IOptions<MeterConfiguration>>(),
                name: friendlyName,
                location: null,
                seed: null
            ),

            "solar" or "solarfarm" => new SolarFarmMeter(
                sp.GetRequiredService<ILogger<SolarFarmMeter>>(),
                sp.GetRequiredService<IOptions<MeterConfiguration>>(),
                name: friendlyName,
                location: null,
                weather: SolarFarm.WeatherKind.Clear,
                seed: null
            ),

            "wind" or "windturbines" => new WindTurbinesMeter(
                sp.GetRequiredService<ILogger<WindTurbinesMeter>>(),
                sp.GetRequiredService<IOptions<MeterConfiguration>>(),
                name: friendlyName,
                location: null,
                initialWindMs: 5.0,
                seed: null
            ),

            "office" or "officebuilding" => new OfficeBuildingMeter(
                sp.GetRequiredService<ILogger<OfficeBuildingMeter>>(),
                sp.GetRequiredService<IOptions<MeterConfiguration>>(),
                name: friendlyName,
                location: null
            ),

            "line" or "productionline" => new ProductionLineMeter(
                sp.GetRequiredService<ILogger<ProductionLineMeter>>(),
                sp.GetRequiredService<IOptions<MeterConfiguration>>(),
                name: friendlyName,
                location: null
            ),

            "furnace" or "industrialfurnace" => new IndustrialFurnaceMeter(
                sp.GetRequiredService<ILogger<IndustrialFurnaceMeter>>(),
                sp.GetRequiredService<IOptions<MeterConfiguration>>(),
                name: friendlyName,
                location: null
            ),

            _ => throw new InvalidOperationException(
                $"Unknown meter type '{meterType}'. " +
                "Valid: hydro, solar, wind, office, line, furnace.")
        };

        _meter = selected;

        _adapter = new TimeSyncedMeterAdapter(
            _meter,
            _mq,
            sp.GetRequiredService<ILogger<TimeSyncedMeterAdapter>>()
        );

        _log.LogInformation(
            "Simulator configured: Type={MeterType}, Id={Id}, Name={Name}",
            meterType, _meterId, _meter.Name);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await _mq.DeclareTopologyAsync(stoppingToken);

        var registration = new MeterRegistrationMessage
        {
            MeterId      = _meterId,
            MeterName    = _meter.Name,
            Type         = _meter.Type,
            RegisteredAt = DateTime.UtcNow
        };

        await _mq.PublishAsync(
            exchange: "energy.registry",
            routingKey: "",
            registration,
            stoppingToken);

        _log.LogInformation(
            "Meter registered: {Name} ({Id}) Type={Type}",
            _meter.Name, _meterId, _meter.Type);

        var tickQueue = await _mq.DeclareSimulatorTimeQueueAsync(_meterId, stoppingToken);

        await _mq.SubscribeAsync<TimeTickMessage>(
            queueName: tickQueue,
            handler: tick => _adapter.OnTimeTickAsync(tick, stoppingToken),
            stoppingToken);

        _log.LogInformation(
            "Simulator for {Name} awaiting ticks on {Queue}",
            _meter.Name, tickQueue);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}

public sealed class MeterRuntimeOptions
{
    // --id pv-001
    public string? Id { get; set; }

    // --meter hydro/solar/wind/office/line/furnace
    public string? Type { get; set; }

    // Name
    public string? Name { get; set; }
}