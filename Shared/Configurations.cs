namespace Shared;

public class SimulationConfiguration : ISimulationConfiguration
{
    public TimeSpan TickInterval { get; set; } = TimeSpan.FromSeconds(1);
    public DateTime StartTime { get; set; } = DateTime.Parse("2025-07-15T00:00:00");
    public double SpeedFactor { get; set; } = 1.0;
}

public class RabbitMqConfig
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string Username { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string VirtualHost { get; set; } = "/";
}