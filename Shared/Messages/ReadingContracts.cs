using System.Collections.Generic;

namespace Shared.Messages;

public sealed class EnergyReadingMessage
{
    public string MeterId { get; set; } = "";
    public string MeterName { get; set; } = "";
    public MeterType Type { get; set; }
    public DateTime Timestamp { get; set; }
    public double EnergyKwh { get; set; }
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