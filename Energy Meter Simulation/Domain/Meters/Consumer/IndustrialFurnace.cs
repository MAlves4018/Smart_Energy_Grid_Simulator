using Shared;

namespace Energy_Meter_Simulation.Domain.Meters.Consumer;

public class IndustrialFurnace(string name, string? location = null) : EnergyMeter(name, location)
{
    private const double BaseLoadKwh = 15_000; // per 15 min
    private const double VariationPct = 0.05; // ±5%
    private const double MaintenanceChance = 0.10; // 10% after Cooling
    private static readonly (int minTicks, int maxTicks) PhaseDur = (8, 12); // 2–3h => 8–12 ticks
    private static readonly (int minTicks, int maxTicks) MaintDur = (4, 8); // 1–2h => 4–8 ticks
    private readonly Random _random = new();
    private bool _forcedProcessing;
    private Phase _phase = Phase.Loading;
    private DateTime _phaseEnd;

    public override MeterType Type => MeterType.Consumer;

    public static double TheoreticalMaxPerInterval => BaseLoadKwh * (1.0 + VariationPct); // 15 000 * 1.05

    //Multipliers 
    private static double Multiplier(Phase p)
    {
        return p switch
        {
            Phase.Loading => 0.70,
            Phase.Processing => 1.00,
            Phase.Cooling => 0.85,
            Phase.Maintenance => 0.00,
            _ => 1.0
        };
    }

    //Random duration in ticks
    private int NextTicks((int min, int max) range)
    {
        return _random.Next(range.min, range.max + 1);
    }

    // Schedules next phase
    private void AdvancePhase(DateTime ts)
    {
        if (_forcedProcessing)
            _phase = Phase.Processing;
        else
            switch (_phase)
            {
                //After maintenance restarts with normal load.
                case Phase.Maintenance:
                    _phase = Phase.Loading;
                    _phaseEnd = ts.AddMinutes(15 * NextTicks(PhaseDur));
                    return;

                // If the cooling ended it can enter maintenance
                case Phase.Cooling when _random.NextDouble() < MaintenanceChance:
                    _phase = Phase.Maintenance;
                    _phaseEnd = ts.AddMinutes(15 * NextTicks(MaintDur));
                    return;

                // Normal circle: Loading -> Processing -> Cooling -> Loading -> ...
                default:
                    _phase = _phase switch
                    {
                        Phase.Loading => Phase.Processing,
                        Phase.Processing => Phase.Cooling,
                        Phase.Cooling => Phase.Loading,
                        _ => Phase.Loading
                    };
                    _phaseEnd = ts.AddMinutes(15 * NextTicks(PhaseDur));
                    break;
            }
    }

    // Initializes activity
    private void EnsurePhaseInitialized(DateTime ts)
    {
        if (_phaseEnd == default)
            AdvancePhase(ts); //_phaseEnd = ts.AddMinutes(15 * NextTicks(PhaseDur));

        while (ts >= _phaseEnd)
            AdvancePhase(_phaseEnd);
    }

    protected override double ComputeKwh(DateTime timestamp)
    {
        // --- Force peak (Processing) window ---
        if (_forcedProcessing)
        {
            _phase = Phase.Processing;

            //No Loop to EnsurePhaseInitialized
            if (_phaseEnd <= timestamp)
                _phaseEnd = timestamp.AddMinutes(15);

            var targetForce = BaseLoadKwh;
            var deltaForce = (2 * _random.NextDouble() - 1) * VariationPct;
            var variedForce = targetForce * (1.0 + deltaForce);
            return variedForce < 0 ? 0.0 : variedForce;
        }

        EnsurePhaseInitialized(timestamp);

        var target = BaseLoadKwh * Multiplier(_phase);

        var delta = (2 * _random.NextDouble() - 1) * VariationPct; // [-0.05, +0.05]
        var varied = target * (1.0 + delta);

        // [0, varied] 
        if (varied < 0) varied = 0;

        return varied;
    }

    public void ForceProcessingOn()
    {
        _forcedProcessing = true;
    }

    public void ForceProcessingOff()
    {
        _forcedProcessing = false;
    }

    private enum Phase
    {
        Loading,
        Processing,
        Cooling,
        Maintenance
    }
}