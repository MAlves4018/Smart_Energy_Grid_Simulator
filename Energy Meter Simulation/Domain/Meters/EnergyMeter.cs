using Energy_Meter_Simulation.Domain.Time;
using Shared;

namespace Energy_Meter_Simulation.Domain.Meters;

/**
 * <summary>
 *     EnergyMeter (base class)
 *     ------------------------
 *     Responsibilities:
 *     - Holds identity (ID/Name/Location/Type) shared by all meters.
 *     - Maintains two day-buffers of TimeInterval (current & previous), 96 slots of 15 minutes.
 *     - Performs day rollover when timestamp's Date changes.
 *     - Records per-tick kWh into the correct slot and keeps running daily totals.
 *     - Exposes a single entry point: GetEnergyReading(timestamp) → computes via ComputeKwh and records.
 *     Design notes:
 *     - There is ONE timeline driven by the SimulationEngine; meters DO NOT own a clock.
 *     - Index calculation is O(1) using dayStart + minutes/15; no exceptions for control flow.
 *     - Subclasses must implement ComputeKwh(DateTime) with their own model (load/production).
 * </summary>
 */
public abstract class EnergyMeter : IEnergyMeter
{
    // --- Time discretization (keep in sync with SimulationEngine) ---
    private const int TickMinutes = 15;
    private const int DayCapacity = 96;
    
    private static int _idCounter;
    private DateTime _dayStart;

    protected EnergyMeter(string name, string? location = null)
    {
        Name = name;
        Location = location;
        Id = $"{Interlocked.Increment(ref _idCounter):0000}";
    }

    public string? Location { get; init; }

    // Running totals (avoid re-iteration later)
    public double CurrentDayTotal { get; set; }
    public double PreviousDayTotal { get; private set; }

    // Read-only views if needed elsewhere
    public List<TimeInterval> CurrentDay { get; set; } = new(DayCapacity);

    public List<TimeInterval> PreviousDay { get; private set; } = new(DayCapacity);

    public string Id { get; }
    public string Name { get; init; }
    public abstract MeterType Type { get; }
    
    /// <summary>
    ///     Public entry point used by the engine: computes kWh for 'timestamp' and records it.
    ///     Subclasses implement ComputeKwh(timestamp) with their specific model.
    /// </summary>
    public Task<double> GetEnergyReadingAsync(DateTime timestamp)
    {
        EnsureDayFor(timestamp);

        var kwh = ComputeKwh(timestamp);
        if (double.IsNaN(kwh) || double.IsInfinity(kwh) || kwh < 0) kwh = 0.0;

        RecordReading(timestamp, kwh);
        return Task.FromResult(kwh);
    }

    /// <summary>
    ///     Subclasses must implement how to compute the energy (kWh) for a 15-min interval at 'timestamp'.
    /// </summary>
    protected abstract double ComputeKwh(DateTime timestamp);


    /// <summary>
    ///     Ensures that the internal buffers correspond to the day of 'timestamp'.
    ///     If day changed, rolls current -> previous and seeds a new current day.
    /// </summary>
    private void EnsureDayFor(DateTime timestamp)
    {
        var tsDay = timestamp.Date;

        if (CurrentDay.Count == 0)
        {
            // first use: seed day
            _dayStart = tsDay;
            SeedEmptyDay(_dayStart);
            CurrentDayTotal = 0.0;
            return;
        }

        if (tsDay == _dayStart) return;
        // rollover
        PreviousDay = new List<TimeInterval>(CurrentDay);
        PreviousDayTotal = CurrentDayTotal;

        _dayStart = tsDay;
        SeedEmptyDay(_dayStart);
        CurrentDayTotal = 0.0;
    }

    /// <summary>
    ///     Creates the 96 empty slots for the given day (EnergyKwh = 0.0).
    /// </summary>
    private void SeedEmptyDay(DateTime dayStart)
    {
        CurrentDay.Clear();
        CurrentDay = SimulationClock.GenerateEmptyDay(dayStart);
    }

    /// <summary>
    ///     Writes the computed kWh into the proper 15-min slot and updates CurrentDayTotal.
    /// </summary>
    private void RecordReading(DateTime timestamp, double kwh)
    {
        var idx = SimulationClock.TimestampToIndex(_dayStart, timestamp);
        
        // Replace slot with new value
        CurrentDay[idx] = new TimeInterval(timestamp, kwh);

        // Update running total
        CurrentDayTotal += kwh;
    }
}