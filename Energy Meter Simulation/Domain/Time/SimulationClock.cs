namespace Energy_Meter_Simulation.Domain.Time;

/**
 * <summary>
 *     SimulationClock (static utility)
 *     --------------------------------
 *     Single source of truth for the simulated timeline.
 *     - No instance/state: everything is a pure function.
 *     - 15-minute ticks, 96 per day.
 *     Main APIs:
 *     - AlignToDayStart(dt): midnight of the day for a given DateTime.
 *     - GenerateDayStamps(dayStart): 96 DateTimes from 00:00 to 23:45.
 *     - GenerateEmptyDay(dayStart): 96 TimeInterval slots with EnergyKwh = 0.
 *     - IterateDay(dayStart): iterator over the 96 timestamps (yield-based).
 *     - TimestampToIndex(dayStart, ts): maps aligned ts to 0..95.
 *     - IsAlignedToDay(dayStart, ts): checks 15-min alignment and range.
 *     Design note:
 *     The engine should share ONE timeline for all meters.
 *     Pass the same 'dayStart' to all calls for a given simulated day.
 * </summary>
 */
public static class SimulationClock
{
    private const int TickMinutes = 15;
    public const int MaxTicks = 96;

    /**
     * <summary>
     *     Returns midnight (00:00) of the given DateTime's day.
     * </summary>
     */
    private static DateTime AlignToDayStart(DateTime dt)
    {
        return dt.Date;
    }

    /**
     * <summary>
     *     Generates the 96 timestamps (15-min apart) for the given day start.
     *     Example: 00:00, 00:15, ..., 23:45.
     * </summary>
     */
    public static List<DateTime> GenerateDayStamps(DateTime dayStart)
    {
        dayStart = AlignToDayStart(dayStart);
        var list = new List<DateTime>(MaxTicks);
        var t = dayStart;
        for (var i = 0; i < MaxTicks; i++)
        {
            list.Add(t);
            t = t.AddMinutes(TickMinutes);
        }

        return list;
    }

    /**
     * <summary>
     *     Generates 96 empty TimeInterval slots (EnergyKwh = 0.0) for the given day.
     *     Useful if you want a ready-made list to populate in a meter.
     * </summary>
     */
    public static List<TimeInterval> GenerateEmptyDay(DateTime dayStart)
    {
        dayStart = dayStart.Date;
        var list = new List<TimeInterval>(MaxTicks);
        var t = dayStart;
        for (var i = 0; i < MaxTicks; i++)
        {
            list.Add(new TimeInterval(t));
            t = t.AddMinutes(TickMinutes);
        }

        return list;
    }

    /**
     * <summary>
     *     Maps a timestamp to its 0..95 index relative to 'dayStart'.
     *     Throws if ts is not aligned to 15-minute boundaries or outside the day.
     * </summary>
     */
    public static int TimestampToIndex(DateTime dayStart, DateTime timestamp)
    {
        dayStart = dayStart.Date;

        var minutes = (int)(timestamp - dayStart).TotalMinutes;

        if (minutes is < 0 or >= MaxTicks * TickMinutes)
            throw new ArgumentOutOfRangeException(nameof(timestamp), "Timestamp outside the simulated day.");

        if (minutes % TickMinutes != 0)
            throw new ArgumentException("Timestamp is not aligned to 15-minute boundaries.", nameof(timestamp));

        return minutes / TickMinutes; // 0..95
    }

    /**
     * <summary>
     *     Returns true if the timestamp belongs to the given day and is aligned to 15 minutes.
     * </summary>
     */
    public static bool IsAlignedToDay(DateTime dayStart, DateTime timestamp)
    {
        dayStart = dayStart.Date;
        var minutes = (int)(timestamp - dayStart).TotalMinutes;
        return minutes >= 0
               && minutes < MaxTicks * TickMinutes
               && minutes % TickMinutes == 0;
    }
}