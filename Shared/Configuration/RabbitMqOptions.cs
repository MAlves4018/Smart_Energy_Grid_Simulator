namespace Shared.Configuration;

public sealed class RabbitMqOptions
{
    public string Host { get; init; } = "rabbitmq";
    public int Port { get; init; } = 5672;
    public string Username { get; init; } = "admin";
    public string Password { get; init; } = "admin123";
}