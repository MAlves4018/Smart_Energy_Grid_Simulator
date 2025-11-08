using Energy_Meter_Simulation.Domain.Meters;
using Energy_Meter_Simulation.Domain.Time;
using Shared;

namespace Energy_Meter_Simulation.Engine;

/**
 * DataRecorder
 * ------------
 * Acts as an aggregator/reader on top of EnergyMeters.
 * Does not duplicate storage: meters themselves store their own TimeIntervals.
 * 
 * Responsibilities:
 * - Provide summaries (totals, averages) for each meter.
 * - Provide combined stats (production vs. consumption).
 * - Extract daily peaks and min loads.
 * - Export data snapshots for Presentation layer.
 */
public sealed class DataRecorder(List<IEnergyMeter> meters)
{
    private readonly IReadOnlyList<IEnergyMeter> _meters = meters.ToList();

    /**
     * Returns the total daily kWh for a single meter.
     * Reads directly from the EnergyMeter's daily total.
     */
    private static double GetDailyTotal(IEnergyMeter meter)
    {
        if (meter is EnergyMeter em) return em.CurrentDayTotal;
        return 0.0;
    }

    /**
     * Returns all per-tick readings for a given meter as a sequence of TimeIntervals.
     * This comes from the meter's internal buffer of 96 slots.
     */
    private static List<TimeInterval> GetDayProfile(IEnergyMeter meter)
    {
        if (meter is EnergyMeter em) return em.CurrentDay;
        return [];
    }

    /**
     * Returns combined totals for all meters separated by type.
     */
    public (double Production, double Consumption) GetCombinedTotals()
    {
        double prod = 0.0, cons = 0.0;
        foreach (var m in _meters)
        {
            var total = GetDailyTotal(m);
            switch (m.Type)
            {
                case MeterType.Producer:
                    prod += total;
                    break;
                case MeterType.Consumer:
                    cons += total;
                    break;
                case MeterType.Grid:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        return (prod, cons);
    }

    /**
     * Finds the peak load (max consumption in a single tick).
     */
    public (DateTime Time, double Value) GetPeakLoad()
    {
        DateTime bestTime = default;
        var bestVal = double.MinValue;

        foreach (var m in _meters.Where(m => m.Type == MeterType.Consumer))
        foreach (var ti in GetDayProfile(m).Where(ti => ti.EnergyKwh != 0.0 && ti.EnergyKwh > bestVal))
        {
            bestVal = ti.EnergyKwh;
            bestTime = ti.Start;
        }

        return (bestTime, bestVal);
    }

    /**
     * Finds the minimum load (min consumption in a single tick).
     */
    public (DateTime Time, double Value) GetMinLoad()
    {
        DateTime bestTime = default;
        var bestVal = double.MaxValue;

        foreach (var m in _meters.Where(m => m.Type == MeterType.Consumer))
        foreach (var ti in GetDayProfile(m).Where(ti => ti.EnergyKwh != 0.0 && ti.EnergyKwh < bestVal))
        {
            bestVal = ti.EnergyKwh;
            bestTime = ti.Start;
        }

        return (bestTime, bestVal);
    }

    /**
     * Returns a flat list of all readings in the form:
     * (timestamp, meterName, meterType, kWh)
     * Useful for CSV export or tabular printing.
     */
    public IEnumerable<(DateTime Timestamp, string Name, MeterType Type, double Value)> ExportFlat()
    {
        return from m in _meters from ti in GetDayProfile(m) select (
            ti.Start,
            m.Name,
            m.Type,
            ti.EnergyKwh
        );
    }

    /**
     * Returns all rows (one per meter) for a given timestamp.
     * Shape: (Timestamp, MeterName, MeterType, Kwh)
     * Assumes all meters share the same day (same 96 timestamps).
     */
    public List<(DateTime Timestamp, string Meter, MeterType Type, double Kwh)> RowsForTick(DateTime ts)
    {
        var rows = new List<(DateTime, string, MeterType, double)>(_meters.Count);
        
        foreach (var m in _meters)
        {
            if (m is not EnergyMeter em) continue;
            if (em.CurrentDay.Count != SimulationClock.MaxTicks) continue;
            var dayStart = em.CurrentDay[0].Start.Date;
            if (!SimulationClock.IsAlignedToDay(dayStart, ts)) continue;

            var idx = SimulationClock.TimestampToIndex(dayStart, ts);
            var ti = em.CurrentDay[idx];
            rows.Add((ts, m.Name, m.Type, ti.EnergyKwh));
        }

        return rows;
    }

}