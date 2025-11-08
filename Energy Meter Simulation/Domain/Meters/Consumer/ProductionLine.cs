using Shared;

namespace Energy_Meter_Simulation.Domain.Meters.Consumer;

public class ProductionLine(string name, string? location = null) : EnergyMeter(name, location)
{
    private const double BaseLoadKwh = 3_000;

    // Spikes 
    private const double SpikeMaxMultiplier = 1.30; // até 130%
    private const double SpikeChancePerTick = 0.06; // ~6%/tick
    private const double StopChancePerTick = 0.04; // ~4%/tick

    // Noise (±3%)
    private const double Noise = 0.03;
    private static readonly (int min, int max) SpikeDur = (1, 3); // 1–3 ticks

    // Micro-Stops
    private static readonly (int min, int max) StopDur = (1, 2); // 1–2 ticks
    private static readonly (double min, double max) StopMult = (0.0, 0.2); // 0–20%

    private readonly Random _random = new();
    private double _currentStopMultiplier; // 0..0.2
    private int _spikeTicksLeft;
    private int _stopTicksLeft;

    public override MeterType Type => MeterType.Consumer;

    public static double TheoreticalMaxPerInterval => BaseLoadKwh * SpikeMaxMultiplier; // 3000 * 1.3

    private static double ShiftMultiplier(DateTime ts)
    {
        var h = ts.Hour;
        if (h is >= 6 and < 14) return 1.00; // Day
        if (h is >= 14 and < 22) return 0.80; // Evening
        return 0.60; // Night (22–06)
    }

    private int NextTicks((int min, int max) range)
    {
        return _random.Next(range.min, range.max + 1);
    }

    private double NextDouble((double min, double max) range)
    {
        return range.min + _random.NextDouble() * (range.max - range.min);
    }

    protected override double ComputeKwh(DateTime timestamp)
    {
        // Turns
        var mult = ShiftMultiplier(timestamp);
        var target = BaseLoadKwh * mult;

        // Stop/Spike windows
        if (_stopTicksLeft > 0) _stopTicksLeft--;
        if (_spikeTicksLeft > 0) _spikeTicksLeft--;

        // New Windows
        if (_stopTicksLeft == 0 && _spikeTicksLeft == 0)
        {
            // Stop Chance
            if (_random.NextDouble() < StopChancePerTick)
            {
                _stopTicksLeft = NextTicks(StopDur);
                _currentStopMultiplier = NextDouble(StopMult); // 0..0.2
            }
            // Possible spike
            else if (_random.NextDouble() < SpikeChancePerTick)
            {
                _spikeTicksLeft = NextTicks(SpikeDur);
            }
        }

        // Apply effect 
        if (_stopTicksLeft > 0)
            // micro-stop: 0..20%
            target = BaseLoadKwh * mult * _currentStopMultiplier;
        else if (_spikeTicksLeft > 0)
            // spike:  0..30%
            target = Math.Min(BaseLoadKwh * SpikeMaxMultiplier, BaseLoadKwh * mult * SpikeMaxMultiplier);

        // 5) Noise ±3%
        var noise = (2 * _random.NextDouble() - 1) * Noise;
        var varied = target * (1.0 + noise);

        if (varied < 0) varied = 0;
        return varied;
    }
}