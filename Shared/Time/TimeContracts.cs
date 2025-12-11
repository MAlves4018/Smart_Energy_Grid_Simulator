namespace Shared.Time;

/*
 * Summary:
 *     Message contracts for the centralized simulation clock.
 *
 * Responsibilities:
 *     - Define TimeTickMessage as the payload broadcast by the ClockService
 *       on each simulated time step (simulated time, tick number, interval).
 *     - Define ClockCommand and ClockControlMessage for external control of
 *       the clock (start, pause, resume, reset, stop, and optional speed
 *       factor changes).
 *
 * Why this exists:
 *     These DTOs are the shared, serializable representation of time-related
 *     messages exchanged over RabbitMQ. They decouple the ClockService
 *     implementation from simulator hosts and follow the structures required
 *     by Assignment 02 for external time coordination.
 */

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