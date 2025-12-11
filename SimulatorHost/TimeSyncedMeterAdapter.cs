using Microsoft.Extensions.Logging;
using Shared;
using Shared.Messages;
using Shared.Time;

namespace SimulatorHost;

/*
 * Summary:
 *     Adapter that connects an IEnergyMeter implementation to the
 *     time-synchronized simulation model and RabbitMQ messaging.
 *
 * Responsibilities:
 *     - Implement ITimeSyncedMeter by reacting to TimeTickMessage events.
 *     - For each tick, ask the inner IEnergyMeter for an energy reading
 *       at the given simulated time.
 *     - Build an EnergyReadingMessage with the meter identity, type,
 *       timestamp, kWh value and tick metadata.
 *     - Publish the reading to the "energy.readings" exchange using a
 *       routing key that encodes production vs. consumption.
 *
 * Why this exists:
 *     This adapter decouples the meter domain logic from the messaging and
 *     clock infrastructure. Meters only need to implement IEnergyMeter,
 *     while the adapter takes care of subscribing to time ticks and
 *     publishing readings in the format expected by the Aggregator and
 *     other consumers.
 */

public sealed class TimeSyncedMeterAdapter(
    IEnergyMeter inner,
    IRabbitMqService bus,
    ILogger<TimeSyncedMeterAdapter> logger)
    : ITimeSyncedMeter
{
    private const string ReadingsExchange = "energy.readings";

    public async Task OnTimeTickAsync(TimeTickMessage tick, CancellationToken ct)
    {
        var kwh = await inner.GetEnergyReadingAsync(tick.SimulatedTime);

        var reading = new EnergyReadingMessage
        {
            MeterId   = inner.Id,
            MeterName = inner.Name,
            Type      = inner.Type,
            Timestamp = tick.SimulatedTime,
            EnergyKwh = kwh,
            Metadata  = new()
            {
                ["tick"] = tick.TickNumber
            }
        };

        var routingKey = inner.Type == MeterType.Producer
            ? $"energy.readings.production.{inner.Id}"
            : $"energy.readings.consumption.{inner.Id}";

        logger.LogDebug(
            "Meter {MeterName} produced/consumed {Kwh:F2} kWh at tick {Tick} ({Time}) -> rk={RoutingKey}",
            inner.Name, kwh, tick.TickNumber, tick.SimulatedTime, routingKey);

        await bus.PublishAsync(ReadingsExchange, routingKey, reading, ct);
    }
}
