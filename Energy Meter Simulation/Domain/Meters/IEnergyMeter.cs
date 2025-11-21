namespace Energy_Meter_Simulation.Domain.Meters;

public interface IEnergyMeter
{
    string Id { get; }
    string Name { get; }
    MeterType Type { get; }
    double GetEnergyReading(DateTime timestamp); // Returns kWh for 15-min interval
}