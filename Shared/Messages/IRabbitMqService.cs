namespace Shared.Messages;

/*
 * Summary:
 *     High-level abstraction over the RabbitMQ client used by all services.
 *
 * Responsibilities:
 *     - Provide an async API to declare the common AMQP topology
 *       (exchanges and queues) in an idempotent way.
 *     - Provide a generic PublishAsync<T> method for JSON-serialized
 *       message publishing to a given exchange and routing key.
 *     - Provide a generic SubscribeAsync<T> method to consume messages
 *       from a queue with a type-safe async handler.
 *     - Provide DeclareSimulatorTimeQueueAsync to create and bind the
 *       per-simulator time queue (energy.simulator.{meterId}.time).
 *
 * Why this exists:
 *     Wrapping the low-level RabbitMQ .NET client in a shared service
 *     simplifies the code in ClockService, simulator hosts and the
 *     Aggregator, and centralizes connection handling, serialization and
 *     topology concerns in a single, testable abstraction.
 */

public interface IRabbitMqService : IAsyncDisposable
{
    Task DeclareTopologyAsync(CancellationToken ct = default);
    Task PublishAsync<T>(string exchange, string routingKey, T message, CancellationToken ct = default);
    Task<IDisposable> SubscribeAsync<T>(string queueName, Func<T, Task> handler, CancellationToken ct = default);
    Task<string> DeclareSimulatorTimeQueueAsync(string meterId, CancellationToken ct = default);
}