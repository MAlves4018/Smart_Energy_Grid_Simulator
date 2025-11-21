using System;
using System.Collections.Generic;
using System.Linq;
using Energy_Meter_Simulation.Presentation.Charts;
using Energy_Meter_Simulation.Domain.Time;

namespace Energy_Meter_Simulation.Tests.Presentation.Charts
{
    public static class TestAsciiChart
    {
        public static void Run()
        {
            Console.WriteLine("=== TestAsciiChart ===");

            // 96 timestamps
            var start = new DateTime(2025, 7, 15);
            var ts = SimulationClock.GenerateDayStamps(start);

            // 3 séries sintéticas só para visual (sine, shifted sine, ramp)
            var s1 = Enumerable.Range(0, 96).Select(i => 1000 * Math.Max(0, Math.Sin(i / 96.0 * Math.PI * 2))).ToArray();
            var s2 = Enumerable.Range(0, 96).Select(i => 800 * Math.Max(0, Math.Sin((i / 96.0 * Math.PI * 2) + 0.7))).ToArray();
            var s3 = Enumerable.Range(0, 96).Select(i => i * 25.0).ToArray();

            var series = new List<(string Name, IReadOnlyList<double> Values)>
            {
                ("Prod (synthetic)", s1),
                ("Cons (synthetic)", s2),
                ("Balance (synthetic)", s1.Zip(s2, (a,b)=>a-b).ToArray())
            };

            AsciiChart.RenderSeries(
                title: "ASCII Chart Demo (synthetic series)",
                timestamps: ts,
                series: series,
                height: 12
            );

            Console.WriteLine();
        }
    }
}