using Energy_Meter_Simulation.Domain.Time;

namespace Energy_Meter_Simulation.Tests.Time;

public static class TestSimulationClock
{
    public static void Run()
    {
        var start = new DateTime(2025, 7, 15);
        var stamps = SimulationClock.GenerateDayStamps(start);
        Console.WriteLine("=== Test_SimulationClock ===");
        Console.WriteLine($"Count: {stamps.Count} (expected 96)");
        Console.WriteLine(
            $"First: {stamps[0]:HH:mm}  12th: {stamps[11]:HH:mm}  48th: {stamps[47]:HH:mm}  Last: {stamps[^1]:HH:mm}");

        var ts = new DateTime(2025, 7, 15, 14, 30, 0);
        var idx = SimulationClock.TimestampToIndex(start, ts);
        Console.WriteLine($"TimestampToIndex({ts:HH:mm}) = {idx}");
        Console.WriteLine();
    }
}