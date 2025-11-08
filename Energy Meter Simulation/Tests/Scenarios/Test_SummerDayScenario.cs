using Energy_Meter_Simulation.Domain.Meters;
using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Energy_Meter_Simulation.Engine.Scenarios;
using Energy_Meter_Simulation.Presentation;
using Shared;

namespace Energy_Meter_Simulation.Tests.Scenarios;

public static class TestSummerDayScenario
{
    public static void Run()
    {
        var result = new SummerDayScenario().Run();
        var ts = new DateTime(2025, 7, 15, 14, 30, 0);

        double prod = 0, cons = 0;
        Console.WriteLine("=== Summer Day Scenario (frame 14:30) ===");
        Console.WriteLine($"Date: {result.Start:yyyy-MM-dd}  Time: {ts:HH:mm}");

        foreach (var m in result.Meters)
            if (m is EnergyMeter em)
            {
                var idx = (int)(ts - ts.Date).TotalMinutes / 15;
                var kwh = em.CurrentDay[idx].EnergyKwh;
                var max = m switch
                {
                    SolarFarm => SolarFarm.TheoreticalMaxPerInterval,
                    WindTurbines => WindTurbines.TheoreticalMaxPerInterval,
                    HydroPlant => HydroPlant.TheoreticalMaxPerInterval,
                    IndustrialFurnace => IndustrialFurnace.TheoreticalMaxPerInterval,
                    ProductionLine => ProductionLine.TheoreticalMaxPerInterval,
                    OfficeBuilding => OfficeBuilding.TheoreticalMaxPerInterval,
                    _ => 0.0
                };

                var bar = BarGauge.Build(kwh, max);
                var pct = BarGauge.Percent(kwh, max);


                if (m.Type == MeterType.Producer) prod += kwh;
                else cons += kwh;

                Console.WriteLine($"{m.Type,-10} | {m.Name,-18} {kwh,8:N0} kWh [{bar}] {pct,3}%");
            }

        Console.WriteLine($"Total Production: {prod:N0} kWh");
        Console.WriteLine($"Total Consumption: {cons:N0} kWh");
        var bal = prod - cons;
        Console.WriteLine(
            $"GRID BALANCE: {bal:N0} kWh {(bal < 0 ? "(IMPORTING)" : bal > 0 ? "(EXPORTING)" : "(BALANCED)")}");

        var eng = result.Engine;
        Console.WriteLine("Daily Statistics:");
        Console.WriteLine($"Peak Load Time: {eng.PeakLoad.Time:HH:mm}  Value: {eng.PeakLoad.Value:N0} kWh");
        Console.WriteLine($"Min  Load Time: {eng.MinLoad.Time:HH:mm}  Value: {eng.MinLoad.Value:N0} kWh");
        Console.WriteLine($"Imported: {eng.EnergyImportedDay:N0} kWh   Exported: {eng.EnergyExportedDay:N0} kWh");
        Console.WriteLine();
    }
}