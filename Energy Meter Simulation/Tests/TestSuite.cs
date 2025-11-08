using System.Text;
using Energy_Meter_Simulation.Tests.Engine.Optimization;
using Energy_Meter_Simulation.Tests.Engine.Weathering;
using Energy_Meter_Simulation.Tests.Scenarios;
using Energy_Meter_Simulation.Tests.Weather;
using Tests.Engine;

namespace Energy_Meter_Simulation.Tests;

public static class TestSuite
{
    public static void RunAll()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // ===== Enable the tests you want to run =====
        // Time:
        Time.TestTimeInterval.Run();
        Time.TestSimulationClock.Run();
        
        // Meters:
        Meters.TestIndustrialFurnace.Run();
         Meters.TestProductionLine.Run();
         Meters.TestOfficeBuilding.Run();
         Meters.TestSolarFarm.Run();
         Meters.TestWindTurbines.Run();
         Meters.TestHydroPlant.Run();
        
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
        TestWeatherAdjustedMeter.Run();
        TestSmartGridOptimizer.Run();
        TestTelemetryStream.Run();
    }
}