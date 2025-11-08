using Microsoft.Extensions.Logging;
using Shared;
using Shared.Messages;
using Shared.Time;

namespace SimulatorHost;

public sealed class TimeSyncedMeterAdapter(IEnergyMeter inner, IRabbitMqService mq, ILogger log) : ITimeSyncedMeter
{
    public async Task OnTimeTickAsync(TimeTickMessage tick, CancellationToken ct)
    {
        var value = await inner.GetEnergyReadingAsync(tick.SimulatedTime);
        var routingKey = inner.Type == MeterType.Producer
            ? $"energy.readings.production.{inner.Id}"
            : $"energy.readings.consumption.{inner.Id}";

        var msg = new EnergyReadingMessage
        {
            MeterId = inner.Id,
            MeterName = inner.Name,
            Type = inner.Type,
            Timestamp = tick.SimulatedTime,
            EnergyKwh = value
        };

        await mq.PublishAsync("energy.readings", routingKey, msg, ct);
        log.LogDebug("Published reading {Val} kWh for {Name} at {Ts}", value, inner.Name, tick.SimulatedTime);
    }
}