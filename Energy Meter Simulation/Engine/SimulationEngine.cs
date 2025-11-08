using Energy_Meter_Simulation.Domain.Time;
using Shared;
// using MeterType = Energy_Meter_Simulation.Domain.Meters.MeterType;

namespace Energy_Meter_Simulation.Engine;

/**
 * <summary>
 *     SimulationEngine
 *     ----------------
 *     Drives a single, shared timeline for all meters:
 *     - Generates the 96 timestamps (15-minute steps) for a given date.
 *     - For each tick, asks every meter for its kWh (GetEnergyReading(ts)).
 *     - Sums production/consumption, computes balance, and tracks daily stats.
 *     Why a single timeline?
 *     - Guarantees all meters are aligned on the same timestamps.
 *     - Avoids drift or mismatched rollovers between meters.
 *     Stats kept on-the-fly (no re-iteration needed):
 *     - TotalProductionDay, TotalConsumptionDay
 *     - EnergyImportedDay (sum of -balance when balance
 *     < 0)
 *         - EnergyExportedDay ( sum of balance when balance>
 *         0)
 *         - PeakLoad (timestamp and value of max consumption per tick)
 *         - MinLoad  (timestamp and value of min consumption per tick)
 *         Optional hook:
 *         - onTick(ts, tickIndex, meters): allows scenarios to inject events or update UI per tick.
 * </summary>
 */
public sealed class SimulationEngine(List<IEnergyMeter> meters, DateTime start)
{
    private List<IEnergyMeter> Meters { get; } = meters.ToList();
    private DateTime Start { get; } = start.Date; // align to midnight

    // Day-level stats (filled by RunFullDay)
    public double TotalProductionDay { get; private set; }
    public double TotalConsumptionDay { get; private set; }
    public double EnergyImportedDay { get; private set; }
    public double EnergyExportedDay { get; private set; }
    public (DateTime Time, double Value) PeakLoad { get; private set; } = (default, double.MinValue);
    public (DateTime Time, double Value) MinLoad { get; private set; } = (default, double.MaxValue);

    /// <summary>
    ///     Runs a full-day simulation (96 ticks of 15 minutes).
    ///     Optionally accepts a per-tick callback for scenarios or UI updates.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public void RunFullDay(Action<DateTime, int, List<IEnergyMeter>>? onTick = null)
    {
        // Generate the shared timeline once
        var stamps = SimulationClock.GenerateDayStamps(Start);

        // Iterate ticks
        for (var i = 0; i < stamps.Count; i++)
        {
            var ts = stamps[i];
            double prod = 0.0, cons = 0.0;

            // Collect readings from all meters at this timestamp
            foreach (var m in Meters)
            {
                var kwh = m.GetEnergyReadingAsync(ts).Result;
                switch (m.Type)
                {
                    case MeterType.Producer:
                        prod += kwh;
                        break;
                    case MeterType.Consumer:
                        cons += kwh;
                        break;
                    case MeterType.Grid:
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            // Update daily totals
            TotalProductionDay += prod;
            TotalConsumptionDay += cons;

            // Balance and import/export accumulation
            var balance = prod - cons;
            if (balance < 0) EnergyImportedDay += -balance;
            else EnergyExportedDay += balance;

            // Track peak/min consumption per tick
            if (cons > PeakLoad.Value) PeakLoad = (ts, cons);
            if (cons < MinLoad.Value) MinLoad = (ts, cons);

            // Optional hook (e.g., to force a storm, maintenance, or to render a UI frame)
            onTick?.Invoke(ts, i, Meters);
        }
    }
}