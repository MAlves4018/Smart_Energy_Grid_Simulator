using Energy_Meter_Simulation.Domain.Time;

namespace Energy_Meter_Simulation.Tests.Time;

public static class TestTimeInterval
{
    public static void Run()
    {
        Console.WriteLine("=== Test_TimeInterval ===");

        var t0 = new DateTime(2025, 7, 15, 10, 30, 0);
        var interval = new TimeInterval(t0, 12.34);
        Console.WriteLine($"Start: {interval.Start:dd/MM HH:mm}");
        Console.WriteLine($"End  : {interval.End:dd/MM HH:mm}   (should be +15 min)");
        Console.WriteLine($"kWh  : {interval.EnergyKwh:F2}");

        var dayStart = new DateTime(2025, 7, 15);
        var emptyDay = SimulationClock.GenerateEmptyDay(dayStart); // 96 slots (0 kWh)
        Console.WriteLine($"\nGenerated {emptyDay.Count} slots (expected 96).");

        var first = emptyDay.First();
        var mid = emptyDay[48];
        var last = emptyDay.Last();

        Console.WriteLine($"First slot : {first.Start:HH:mm} → {first.End:HH:mm} | {first.EnergyKwh:F2} kWh");
        Console.WriteLine($"Mid slot   : {mid.Start:HH:mm} → {mid.End:HH:mm} | {mid.EnergyKwh:F2} kWh");
        Console.WriteLine($"Last slot  : {last.Start:HH:mm} → {last.End:HH:mm} | {last.EnergyKwh:F2} kWh");

        Console.WriteLine();
    }
}