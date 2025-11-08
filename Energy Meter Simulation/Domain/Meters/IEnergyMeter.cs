namespace Energy_Meter_Simulation.Domain.Meters;

// public interface IEnergyMeter
// {
//     string Id { get; }
//     string Name { get; }
//     MeterType Type { get; }
//     Task<double> GetEnergyReadingAsync(DateTime timestamp); // Returns kWh for 15-min interval
// }
//
// public interface IMeterFactory
// {
//     IEnergyMeter CreateMeter(string meterType, string meterId, MeterConfiguration config);
// }

// public abstract class MeterConfiguration
// {
//     public int Capacity { get; set; }
//     public double Efficiency { get; set; }
//     public int Count { get; set; }
// }
//
// public interface ISimulationConfiguration
// {
//     TimeSpan TickInterval { get; }
//     DateTime StartTime { get; }
//     double SpeedFactor { get; }
// }