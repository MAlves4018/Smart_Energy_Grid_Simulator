namespace Shared.Messages;

public sealed class TimeTickMessage
{
    public DateTime SimulatedTime { get; set; }
    public long TickNumber { get; set; }
    public TimeSpan Interval { get; set; } = TimeSpan.FromMinutes(15);
}

public enum ClockCommand { Start, Pause, Resume, Reset, Stop }

public sealed class ClockControlMessage
{
    public ClockCommand Command { get; set; }
    public double? SpeedFactor { get; set; }
}