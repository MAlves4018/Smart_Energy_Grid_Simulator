using System;
using System.Collections.Generic;
using System.Linq;
using Energy_Meter_Simulation.Domain.Meters;
using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Energy_Meter_Simulation.Domain.Time;
using Energy_Meter_Simulation.Engine.Optimization;
using Energy_Meter_Simulation.Presentation.Charts;
using Shared;

namespace Energy_Meter_Simulation.Tests.Engine.Optimization
{
    public static class TestSmartGridOptimizer
    {
        public static async Task Run()
        {
            Console.WriteLine("=== TestSmartGridOptimizer ===");

            var day = new DateTime(2025, 7, 15);
            var ts = SimulationClock.GenerateDayStamps(day);

            // Conjunto simples de produtores e consumidores
            var meters = new IEnergyMeter[]
            {
                new SolarFarm("Solar","PV", SolarFarm.WeatherKind.PartlyCloudy, seed: 1),
                new WindTurbines("Wind","Hills", initialWindMs: 6.0, seed: 2),
                new HydroPlant("Hydro","River", seed: 3),
                new IndustrialFurnace("Furnace","Factory"),
                new ProductionLine("Line","Factory"),
                new OfficeBuilding("Office","HQ"),
            };

            // Calcular totais por tick
            var prod = new double[96];
            var cons = new double[96];

            foreach (var t in ts)
            {
                int i = SimulationClock.TimestampToIndex(day, t);
                foreach (var m in meters)
                {
                    var v = await m.GetEnergyReadingAsync(t);
                    if (m.Type == MeterType.Producer) prod[i] += v; else cons[i] += v;
                }
            }

            var surplus = prod.Zip(cons, (p, c) => p - c).ToArray();

            // Otimizador — procurar janelas de 2h (8 ticks), top-3
            var suggestions = SmartGridOptimizer.BestWindows(
                surplus: surplus,
                windowSize: 8,
                windowsToPick: 3
            );

            Console.WriteLine("Top scheduling windows (startTick, score):");
            foreach (var s in suggestions)
            {
                var tick = s.StartIndex;
                var time = ts[tick].ToString("HH:mm");
                Console.WriteLine($"- start={tick:00}  {time}  len={s.Length}  score={s.Score:N0}");
            }

            // Visualização rápida
            var series = new List<(string Name, IReadOnlyList<double> Values)>
            {
                ("Production", prod),
                ("Consumption", cons),
                ("Surplus", surplus)
            };
            AsciiChart.RenderSeries("Prod/Cons/Surplus (for optimizer)", ts, series, 12);

            Console.WriteLine();
        }
    }
}
