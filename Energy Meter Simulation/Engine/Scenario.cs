using Energy_Meter_Simulation.Domain.Meters;
using Shared;

namespace Energy_Meter_Simulation.Engine;

/**
 * Scenario (base)
 * ---------------
 * Encapsulates a fully configured simulation day:
 * - Start date/time (the day to simulate; all 96 x 15-min ticks belong to this day).
 * - The set of meters (producers/consumers) to include.
 * - Optional per-tick logic (events) via OnTick(...).
 * 
 * How it connects:
 * - BuildMeters(): scenario defines which meters exist and with what parameters.
 * - Run(): instantiates SimulationEngine with those meters and Start date,
 * runs the 24h timeline, and builds a DataRecorder to read results.
 * - Presentation layer can use the returned ScenarioResult (engine stats + recorder views)
 * to render console tables/bars or export CSV.
 * 
 * Extend this class for concrete scenarios:
 * - SummerDayScenario : set Start = 2025-07-15, solar partly cloudy, wind light/moderate.
 * - WinterNightScenario: Start = 2025-01-20, solar overcast, wind strong.
 * - EmergencyScenario: force storm shutdown on wind turbines at a given tick/hour.
 */
public abstract class Scenario(string name, DateTime start)
{
    /**
     * Human-readable name of the scenario (e.g., "Summer Day").
     */
    private string Name { get; } = name;

    /**
     * Start date for the 24h simulation (time part is ignored; day boundary is midnight).
     */
    private DateTime Start { get; } = start.Date;

    /**
     * Must return the set of meters that participate in this scenario.
     * Typically: one or more consumers (IndustrialFurnace, ProductionLine, OfficeBuilding)
     * and one or more producers (SolarFarm, WindTurbines, HydroPlant).
     */
    protected abstract IEnumerable<IEnergyMeter> BuildMeters();

    /**
     * Optional per-tick hook.
     * Override to inject events (e.g., force wind storm, maintenance windows, UI refresh).
     * - timestamp: current tick timestamp
     * - tickIndex: 0..95
     * - meters   : same list as passed to the engine (use 'as' casts to reach specific types)
     */
    protected virtual void OnTick(DateTime timestamp, int tickIndex, IReadOnlyList<IEnergyMeter> meters)
    {
        /* default: no-op */
    }

    /**
     * Executes the 24-hour simulation for this scenario and returns a ScenarioResult.
     * The result includes:
     * - The SimulationEngine (with day-level stats: totals, import/export, peak/min load)
     * - A DataRecorder bound to the same meters (for per-meter profiles and combined totals)
     * - The meters list itself (useful for Presentation labels and per-meter maxima)
     */
    public ScenarioResult Run()
    {
        // Build the set of meters only once
        var meters = BuildMeters().ToList();

        // Create engine and run the full day with this scenario's per-tick hook
        var engine = new SimulationEngine(meters, Start);
        engine.RunFullDay(OnTick);

        // Build a recorder bound to the same meters (reads their CurrentDay / totals)
        var recorder = new DataRecorder(meters);

        return new ScenarioResult(Name, Start, meters, engine, recorder);
    }
}

/**
 * Simple DTO carrying all relevant outputs of a scenario run.
 * - Name/Start: metadata for headers.
 * - Meters: the exact list used (Presentation can read labels and types).
 * - Engine: for day-level stats (production/consumption totals, import/export, peak/min load).
 * - Recorder: for per-meter day profiles and combined totals/exports.
 */
public sealed record ScenarioResult(
    string Name,
    DateTime Start,
    IReadOnlyList<IEnergyMeter> Meters,
    SimulationEngine Engine,
    DataRecorder Recorder
);