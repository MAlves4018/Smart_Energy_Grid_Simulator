using System.Collections.Generic;

namespace Shared.Messages;

/*
 * Summary:
 *     Message contracts for meter readings, meter registration and grid balance.
 *
 * Responsibilities:
 *     - Define EnergyReadingMessage as the payload produced by simulators
 *       on each time tick (who produced/consumed how much energy and when).
 *     - Define MeterRegistrationMessage for announcing the presence and
 *       type of each meter to the Aggregator and other consumers.
 *     - Define GridBalanceMessage as the aggregated view of the grid at a
 *       given time (totals, balance, active meter ids).
 *
 * Why this exists:
 *     These DTOs are the shared, serializable schema for all energy-related
 *     messages flowing through RabbitMQ. They allow the Aggregator and
 *     potential monitoring tools to remain decoupled from the internals of
 *     each simulator while still having all the information needed to
 *     compute and publish the current grid state.
 */

public sealed class EnergyReadingMessage
{
    public string MeterId { get; set; } = "";
    public string MeterName { get; set; } = "";
    public MeterType Type { get; set; }
    public DateTime Timestamp { get; set; }
    public double EnergyKwh { get; set; }
    public long TickNumber { get; set; }
    public Dictionary<string, object>? Metadata { get; set; }
}

public sealed class MeterRegistrationMessage
{
    public string MeterId { get; set; } = "";
    public string MeterName { get; set; } = "";
    public MeterType Type { get; set; }
    public DateTime RegisteredAt { get; set; }
}

public class GridBalanceMessage(List<string> activeMeterIds)
{
    public DateTime Timestamp { get; set; }
    public double TotalProduction { get; set; }
    public double TotalConsumption { get; set; }
    public double GridBalance { get; set; }
    public List<string> ActiveMeterIds { get; set; } = activeMeterIds;
}