using Shared;

namespace Energy_Meter_Simulation.Domain.Meters.Consumer;

public class OfficeBuilding(string name, string? location = null) : EnergyMeter(name, location)
{
    private const double PeakKwh = 150.0; // 08:00–17:00
    private const double EveningKwh = 50.0; // 17:00–22:00
    private const double NightKwh = 20.0; // 22:00–08:00

    private const double VariationPct = 0.05;

    private readonly Random _random = new();

    public override MeterType Type => MeterType.Consumer;

    public static double TheoreticalMaxPerInterval => PeakKwh * 1.20 * (1.0 + VariationPct);

    private static double BaseLoadByHour(DateTime ts)
    {
        var h = ts.Hour;
        if (h is >= 8 and < 17) return PeakKwh;
        if (h is >= 17 and < 22) return EveningKwh;
        return NightKwh;
    }

    private static double WeekendMultiplier(DateTime ts)
    {
        return ts.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ? 0.30 : 1.0;
    }

    private static double SeasonalMultiplier(DateTime ts)
    {
        return ts.Month switch
        {
            12 or 1 or 2 => 1.20, // Winter: heating
            6 or 7 or 8 => 1.15, // Summer: cooling
            _ => 1.0
        };
    }

    protected override double ComputeKwh(DateTime timestamp)
    {
        var baseLoad = BaseLoadByHour(timestamp);
        var weekend = WeekendMultiplier(timestamp);
        var seasonal = SeasonalMultiplier(timestamp);

        var target = baseLoad * weekend * seasonal;

        var delta = (2 * _random.NextDouble() - 1) * VariationPct;
        var varied = target * (1.0 + delta);

        return varied < 0 ? 0 : varied;
    }
}