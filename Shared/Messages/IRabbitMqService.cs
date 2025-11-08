namespace Shared.Messages;

public interface IRabbitMqService : IAsyncDisposable
{
    Task PublishAsync<T>(string exchange, string routingKey, T message, CancellationToken ct = default);
    Task<IDisposable> SubscribeAsync<T>(string queueName, Func<T, Task> handler, CancellationToken ct = default);
    Task DeclareTopologyAsync(CancellationToken ct = default);
}