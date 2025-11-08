using Energy_Meter_Simulation.Domain.Meters;
using Energy_Meter_Simulation.Engine;
using Energy_Meter_Simulation.Engine.Scenarios;
using Shared;

namespace Energy_Meter_Simulation.Tests.Scenarios;

public static class TestEmergencyScenario
{
    public static void Run()
    {
        var scenario = new EmergencyScenario(triggerTick: 56, durationTicks: 8);
        var result = scenario.Run();

        Console.WriteLine("=== Emergency Scenario ===");
        Console.WriteLine($"Date: {result.Start:yyyy-MM-dd}");
        Console.WriteLine(
            $"Totals: Prod={result.Engine.TotalProductionDay:N0}  Cons={result.Engine.TotalConsumptionDay:N0}");
        Console.WriteLine(
            $"Imported={result.Engine.EnergyImportedDay:N0}  Exported={result.Engine.EnergyExportedDay:N0}");
        Console.WriteLine($"Peak {result.Engine.PeakLoad.Time:HH:mm} = {result.Engine.PeakLoad.Value:N0} kWh");
        Console.WriteLine($"Min  {result.Engine.MinLoad.Time:HH:mm} = {result.Engine.MinLoad.Value:N0} kWh");
        Console.WriteLine();

        PrintFrame(result, new DateTime(2025, 7, 15, 13, 45, 0));
        PrintFrame(result, new DateTime(2025, 7, 15, 14, 00, 0));
        PrintFrame(result, new DateTime(2025, 7, 15, 14, 30, 0));
        PrintFrame(result, new DateTime(2025, 7, 15, 16, 00, 0));
        Console.WriteLine();
    }

    private static void PrintFrame(ScenarioResult result, DateTime ts)
    {
        Console.WriteLine($"-- Frame {ts:HH:mm} --");
        double prod = 0, cons = 0;

        foreach (var m in result.Meters)
            if (m is EnergyMeter em)
            {
                var idx = (int)(ts - ts.Date).TotalMinutes / 15;
                var kwh = em.CurrentDay[idx].EnergyKwh;
                if (m.Type == MeterType.Producer) prod += kwh;
                else cons += kwh;

                Console.WriteLine($"{m.Type,-10} | {m.Name,-18} {kwh,9:F2} kWh");
            }

        var balance = prod - cons;
        Console.WriteLine($"Total Production : {prod:N0} kWh");
        Console.WriteLine($"Total Consumption: {cons:N0} kWh");
        Console.WriteLine(
            $"Grid Balance     : {balance:N0} kWh {(balance < 0 ? "(IMPORTING)" : balance > 0 ? "(EXPORTING)" : "(BALANCED)")}");
    }
}