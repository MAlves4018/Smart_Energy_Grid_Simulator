using Energy_Meter_Simulation.Domain.Time;
using Energy_Meter_Simulation.Domain.Weather;

namespace Energy_Meter_Simulation.Tests.Weather
{
    public static class TestStaticWeatherProvider
    {
        public static void Run()
        {
            Console.WriteLine("=== TestStaticWeatherProvider ===");

            var day = new DateTime(2025, 7, 15);
            IWeatherProvider provider = new StaticWeatherProvider(seed: 42);

            var stamps = SimulationClock.GenerateDayStamps(day);
            var clouds = stamps.Select(t => provider.GetCloudCover(t)).ToArray(); // 0..1
            var wind   = stamps.Select(t => provider.GetWindSpeed(t)).ToArray();  // m/s

            Console.WriteLine("Samples every ~6h:");
            Console.WriteLine($"00:00  clouds={clouds[0]:0.00}  wind={wind[0]:0.0} m/s");
            Console.WriteLine($"06:00  clouds={clouds[24]:0.00} wind={wind[24]:0.0} m/s");
            Console.WriteLine($"12:00  clouds={clouds[48]:0.00} wind={wind[48]:0.0} m/s");
            Console.WriteLine($"18:00  clouds={clouds[72]:0.00} wind={wind[72]:0.0} m/s");

            Console.WriteLine();
        }
    }
}