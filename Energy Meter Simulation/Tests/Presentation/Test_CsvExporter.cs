using Energy_Meter_Simulation.Engine.Scenarios;
using Energy_Meter_Simulation.Presentation;

namespace Energy_Meter_Simulation.Tests.Presentation;

public static class TestCsvExporter
{
    public static void Run()
    {
        Console.WriteLine("=== Test_CsvExporter ===\n");
        var scenario = new SummerDayScenario();
        var result = scenario.Run();
        
        var frame = result.Start.AddHours(14).AddMinutes(30);
        ConsoleRenderer.PrintHeader("=== Energy Grid Simulation ===", result.Start, frame);
        ConsoleRenderer.PrintFrame(result, frame);
        ConsoleRenderer.PrintDailySummary(result);

        var csvPath = CsvExporter.ExportScenarioDay(result, includeBarColumn: true, barWidth: 10);
        Console.WriteLine($"\nCSV exported to: {csvPath}");
        Console.WriteLine("\n=== End of Test_CsvExporter ===\n");
    }
}