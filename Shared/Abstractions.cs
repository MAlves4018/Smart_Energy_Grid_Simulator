namespace Shared;

public enum MeterType { Producer, Consumer, Grid }

public interface IEnergyMeter
{
    string Id { get; }
    string Name { get; }
    MeterType Type { get; }
    Task<double> GetEnergyReadingAsync(DateTime timestamp);
}

public interface IMeterFactory
{
    IEnergyMeter CreateMeter(string meterType, string meterId, MeterConfiguration config, string name);
}

public interface ISimulationConfiguration
{
    TimeSpan TickInterval { get; }
    DateTime StartTime { get; }
    double SpeedFactor { get; }
}

public abstract class MeterConfiguration
{
    public int Capacity { get; set; }
    public double Efficiency { get; set; }
    public int Count { get; set; }
}