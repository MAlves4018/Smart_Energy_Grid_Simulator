using System.Text;
using Energy_Meter_Simulation.Tests.Engine.Optimization;
using Energy_Meter_Simulation.Tests.Engine.Realtime;
using Energy_Meter_Simulation.Tests.Engine.Weathering;
using Energy_Meter_Simulation.Tests.Scenarios;
using Energy_Meter_Simulation.Tests.Weather;

namespace Energy_Meter_Simulation.Tests;

public static class TestSuite
{
    public static async Task RunAll()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // ===== Enable the tests you want to run =====
        //Time:
        Time.TestTimeInterval.Run();
        Time.TestSimulationClock.Run();
        
        // Meters:
        await Meters.TestProductionLine.Run();
        await Meters.TestOfficeBuilding.Run();
        await Meters.TestSolarFarm.Run();
        await Meters.TestWindTurbines.Run();
        await Meters.TestHydroPlant.Run();
        await Meters.TestIndustrialFurnace.Run();

        // Engine:
        Engine.TestSimulationEngine.Run();
        Engine.TestDataRecorder.Run();

        // Scenarios:
        TestSummerDayScenario.Run();
        TestWinterNightScenario.Run();
        TestEmergencyScenario.Run();
        
        // Presentation:
        Presentation.TestBarGauge.Run();
        Presentation.TestConsoleRenderer.Run();
        Presentation.TestCsvExporter.Run();
        
        //Optionals
        Presentation.Charts.TestAsciiChart.Run();
        TestStaticWeatherProvider.Run();
        await TestWeatherAdjustedMeter.Run();
        await TestSmartGridOptimizer.Run();
        await TestTelemetryStream.Run();
        //return Task.CompletedTask;
    }
}