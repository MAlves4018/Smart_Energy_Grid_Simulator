namespace Shared;

/*
 * Summary:
 *     Core domain abstractions for energy meters and their configuration.
 *
 * Responsibilities:
 *     - Define the MeterType enum (Producer, Consumer, Grid) used across
 *       contracts and services.
 *     - Provide the IEnergyMeter interface as the common contract for all
 *       meter implementations (id, name, type, async energy reading).
 *     - Provide the IMeterFactory interface to create meters at runtime
 *       based on type, id and configuration.
 *     - Define MeterConfiguration as the strongly-typed configuration model
 *       bound from appsettings.json.
 *
 * Why this exists:
 *     These abstractions decouple the simulation domain from concrete meter
 *     implementations and from the hosting processes. They enable proper
 *     dependency injection, testability, and dynamic meter selection in the
 *     distributed simulator host.
 */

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

public class MeterConfiguration
{
    public int Capacity { get; set; }
    public double Efficiency { get; set; }
    public int Count { get; set; }
}