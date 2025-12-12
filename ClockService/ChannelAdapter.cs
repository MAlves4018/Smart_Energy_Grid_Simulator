using System.Threading;
using System.Threading.Tasks;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ClockService;

public sealed class ChannelAdapter(IChannel channel) : IChannelAdapter
{
    public ValueTask BasicPublishAsync(
        string exchange,
        string routingKey,
        bool mandatory,
        BasicProperties properties,
        ReadOnlyMemory<byte> body,
        CancellationToken cancellationToken)
        => channel.BasicPublishAsync(exchange, routingKey, mandatory, properties, body, cancellationToken);

    public Task<string> BasicConsumeAsync(
        string queue,
        bool autoAck,
        AsyncEventingBasicConsumer consumer,
        CancellationToken cancellationToken)
        => channel.BasicConsumeAsync(queue, autoAck, consumer, cancellationToken);

    public ValueTask BasicAckAsync(ulong deliveryTag, bool multiple, CancellationToken cancellationToken)
        => channel.BasicAckAsync(deliveryTag, multiple, cancellationToken);

    public ValueTask BasicNackAsync(ulong deliveryTag, bool multiple, bool requeue, CancellationToken cancellationToken)
        => channel.BasicNackAsync(deliveryTag, multiple, requeue, cancellationToken);

    public Task BasicCancelAsync(string consumerTag, CancellationToken cancellationToken)
        => channel.BasicCancelAsync(consumerTag, cancellationToken: cancellationToken);
}