namespace Shared;

/*
 * Summary:
 *     Strongly-typed configuration model for the simulation timing.
 *
 * Responsibilities:
 *     - Define ISimulationConfiguration as the abstraction for components
 *       that need to know the tick interval, simulation start time and
 *       speed factor.
 *     - Provide SimulationConfiguration as the default concrete implementation
 *       that can be bound from appsettings.json.
 *
 * Why this exists:
 *     Centralizing simulation timing settings in a single configuration
 *     object keeps the ClockService, simulators and tests consistent and
 *     avoids magic numbers for tick intervals and start times spread across
 *     the codebase.
 */

public interface ISimulationConfiguration
{
    TimeSpan TickInterval { get; set; }
    DateTime StartTime { get; set; }
    double SpeedFactor { get; set; }
}

public class SimulationConfiguration : ISimulationConfiguration
{
    public TimeSpan TickInterval { get; set; } = TimeSpan.FromSeconds(1);
    public DateTime StartTime { get; set; } = DateTime.Parse("2025-07-15T00:00:00");
    public double SpeedFactor { get; set; } = 1.0;
}