using System;
using System.Collections.Generic;
using System.Linq;
using Energy_Meter_Simulation.Domain.Meters;
using Energy_Meter_Simulation.Domain.Meters.Producers;
using Energy_Meter_Simulation.Domain.Time;
using Energy_Meter_Simulation.Engine.Weathering;
using Energy_Meter_Simulation.Domain.Weather;
using Energy_Meter_Simulation.Presentation.Charts;
using Shared;

namespace Energy_Meter_Simulation.Tests.Engine.Weathering
{
    public static class TestWeatherAdjustedMeter
    {
        public static async Task Run()
        {
            Console.WriteLine("=== TestWeatherAdjustedMeter ===");

            var day = new DateTime(2025, 7, 15);
            var ts = SimulationClock.GenerateDayStamps(day);

            // Base solar (sem meteorologia aplicada explicitamente)
            IEnergyMeter baseSolar = new SolarFarm("Solar Base", "PV Field",
                weather: SolarFarm.WeatherKind.Clear, seed: 7);

            // Provider + Decorator (aplica nuvens “reais” ao output do baseSolar)
            IWeatherProvider provider = new StaticWeatherProvider(seed: 99);
            IEnergyMeter adjusted = new WeatherAdjustedMeter(
                inner: baseSolar,
                weather: provider,
                mode: WeatherAdjustedMeter.Mode.SolarLike
            );

            // Amostrar o dia (usar GetEnergyReading para ambas as séries)
            var baseRead = new List<double>(96);
            var adjRead  = new List<double>(96);

            foreach (var t in ts)
            {
                var b = await baseSolar.GetEnergyReadingAsync(t);
                var a = await adjusted.GetEnergyReadingAsync(t);
                baseRead.Add(b);
                adjRead.Add(a);
            }

            // Mostrar gráfico (versão antiga do AsciiChart)
            var series = new List<(string Name, IReadOnlyList<double> Values)>
            {
                ("Base Solar", baseRead.ToArray()),
                ("Adjusted Solar", adjRead.ToArray())
            };

            AsciiChart.RenderSeries(
                "Solar: base vs adjusted (cloud cover applied)",
                ts,
                series,
                height: 12
            );

            Console.WriteLine($"Daily base total    : {baseRead.Sum():N0} kWh");
            Console.WriteLine($"Daily adjusted total: {adjRead.Sum():N0} kWh");
            Console.WriteLine();
        }
    }
}
