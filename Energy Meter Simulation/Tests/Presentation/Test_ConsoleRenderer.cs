using Energy_Meter_Simulation.Engine.Scenarios;
using Energy_Meter_Simulation.Presentation;

namespace Energy_Meter_Simulation.Tests.Presentation;

public static class TestConsoleRenderer
{
    public static void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Test_ConsoleRenderer ===\n");
        
        var scenario = new SummerDayScenario();
        var frame = new DateTime(2025, 7, 15, 14, 30, 0);
        ConsoleRenderer.ConsoleOutput(scenario, frame);
        Console.WriteLine("\n=== End of Test_ConsoleRenderer ===\n");
    }
}