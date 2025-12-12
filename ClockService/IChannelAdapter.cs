using System.Threading;
using System.Threading.Tasks;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ClockService;

public interface IChannelAdapter
{
    ValueTask BasicPublishAsync(
        string exchange,
        string routingKey,
        bool mandatory,
        BasicProperties properties,
        ReadOnlyMemory<byte> body,
        CancellationToken cancellationToken);

    Task<string> BasicConsumeAsync(
        string queue,
        bool autoAck,
        AsyncEventingBasicConsumer consumer,
        CancellationToken cancellationToken);

    ValueTask BasicAckAsync(
        ulong deliveryTag,
        bool multiple,
        CancellationToken cancellationToken);

    ValueTask BasicNackAsync(
        ulong deliveryTag,
        bool multiple,
        bool requeue,
        CancellationToken cancellationToken);

    Task BasicCancelAsync(
        string consumerTag,
        CancellationToken cancellationToken);
}