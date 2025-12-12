using System;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ClockService;
using FakeItEasy;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.Time;
using Xunit;

namespace ClockService.Tests.RabbitMq;

public class RabbitMqServiceTests
{
    // Cria SUT via reflection: ctor private (logger, config, connection, channel, channelAdapter)
    private static ClockService.RabbitMqService CreateSut(
        IConnection connection,
        IChannel channel,
        IChannelAdapter adapter)
    {
        var logger = A.Fake<ILogger<ClockService.RabbitMqService>>();
        var cfg = new ClockService.RabbitConfig
        {
            Host = "fake",
            Port = 5672,
            Username = "u",
            Password = "p"
        };

        var t = typeof(ClockService.RabbitMqService);

        var ctor = t.GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic)
            .FirstOrDefault(c =>
            {
                var p = c.GetParameters();
                return p.Length == 5
                       && p[0].ParameterType == typeof(ILogger<ClockService.RabbitMqService>)
                       && p[1].ParameterType == typeof(ClockService.RabbitConfig)
                       && p[2].ParameterType == typeof(IConnection)
                       && p[3].ParameterType == typeof(IChannel)
                       && p[4].ParameterType == typeof(ClockService.IChannelAdapter);
            });

        ctor.Should().NotBeNull("RabbitMqService should have a private ctor (logger, config, connection, channel, channelAdapter)");

        return (ClockService.RabbitMqService)ctor!.Invoke(new object[] { logger, cfg, connection, channel, adapter });
    }

    [Fact]
    public async Task PublishAsync_WithValidMessage_PublishesToChannel()
    {
        var connection = A.Fake<IConnection>();
        var channel = A.Fake<IChannel>();
        var adapter = A.Fake<IChannelAdapter>();
        
        var sut = CreateSut(connection, channel, adapter);

        var msg = new TimeTickMessage
        {
            SimulatedTime = DateTime.UtcNow,
            TickNumber = 1,
            Interval = TimeSpan.FromMinutes(15)
        };

        await sut.PublishAsync("test.exchange", "test.key", msg);

        A.CallTo(() => adapter.BasicPublishAsync(
                "test.exchange",
                "test.key",
                false,
                A<BasicProperties>.That.Matches(p => p != null && p.ContentType == "application/json"),
                A<ReadOnlyMemory<byte>>.That.Matches(b => b.Length > 0),
                A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task SubscribeAsync_WhenValidJson_InvokesHandler_And_Acks()
    {
        var connection = A.Fake<IConnection>();
        var channel = A.Fake<IChannel>();
        var adapter = A.Fake<IChannelAdapter>();

        AsyncEventingBasicConsumer? capturedConsumer = null;

        A.CallTo(() => adapter.BasicConsumeAsync(
                A<string>._,
                A<bool>._,
                A<AsyncEventingBasicConsumer>._,
                A<CancellationToken>._))
            .Invokes(call => capturedConsumer = (AsyncEventingBasicConsumer)call.Arguments[2]!)
            .Returns(Task.FromResult("tag-1"));

        A.CallTo(() => adapter.BasicCancelAsync(A<string>._, A<CancellationToken>._))
            .Returns(Task.CompletedTask);

        var sut = CreateSut(connection, channel, adapter);

        var handlerCalled = false;
        Func<TimeTickMessage, Task> handler = _ =>
        {
            handlerCalled = true;
            return Task.CompletedTask;
        };

        using var sub = await sut.SubscribeAsync("queue.test", handler);
        capturedConsumer.Should().NotBeNull("SubscribeAsync should register a consumer");
        capturedConsumer.Should().NotBeNull("SubscribeAsync should register a consumer");
        var payload = JsonSerializer.Serialize(new TimeTickMessage { TickNumber = 7, Interval = TimeSpan.FromMinutes(15), SimulatedTime = DateTime.UtcNow });
        var body = Encoding.UTF8.GetBytes(payload);

        await InvokeHandleDeliveryAsync(
            consumer: capturedConsumer!,
            consumerTag: "tag-1",
            deliveryTag: 42UL,
            exchange: "x",
            routingKey: "rk",
            body: body);

        handlerCalled.Should().BeTrue();

        A.CallTo(() => adapter.BasicAckAsync(42UL, false, A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task SubscribeAsync_WhenHandlerThrows_Nacks()
    {
        var connection = A.Fake<IConnection>();
        var channel = A.Fake<IChannel>();
        var adapter = A.Fake<IChannelAdapter>();

        AsyncEventingBasicConsumer? capturedConsumer = null;

        A.CallTo(() => adapter.BasicConsumeAsync(
                A<string>._,
                A<bool>._,
                A<AsyncEventingBasicConsumer>._,
                A<CancellationToken>._))
            .Invokes(call => capturedConsumer = (AsyncEventingBasicConsumer)call.Arguments[2]!)
            .Returns(Task.FromResult("tag-1"));
        
        A.CallTo(() => adapter.BasicCancelAsync(A<string>._, A<CancellationToken>._))
            .Returns(Task.CompletedTask);
        var sut = CreateSut(connection, channel, adapter);

        Func<TimeTickMessage, Task> handler = _ => throw new InvalidOperationException("boom");

        using var sub = await sut.SubscribeAsync("queue.test", handler);

        var payload = JsonSerializer.Serialize(new TimeTickMessage { TickNumber = 99 , Interval = TimeSpan.FromMinutes(15), SimulatedTime = DateTime.UtcNow});
        var body = Encoding.UTF8.GetBytes(payload);

        await InvokeHandleDeliveryAsync(
            consumer: capturedConsumer!,
            consumerTag: "tag-1",
            deliveryTag: 100UL,
            exchange: "x",
            routingKey: "rk",
            body: body);

        A.CallTo(() => adapter.BasicNackAsync(100UL, false, false, A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task SubscribeAsync_WhenInvalidJson_Nacks_And_DoesNotCallHandler()
    {
        var connection = A.Fake<IConnection>();
        var channel = A.Fake<IChannel>();
        var adapter = A.Fake<IChannelAdapter>();

        AsyncEventingBasicConsumer? capturedConsumer = null;

        A.CallTo(() => adapter.BasicConsumeAsync(
                A<string>._,
                A<bool>._,
                A<AsyncEventingBasicConsumer>._,
                A<CancellationToken>._))
            .Invokes(call => capturedConsumer = (AsyncEventingBasicConsumer)call.Arguments[2]!)
            .Returns(Task.FromResult("tag-1"));
        A.CallTo(() => adapter.BasicCancelAsync(A<string>._, A<CancellationToken>._))
            .Returns(Task.CompletedTask);
        
        var sut = CreateSut(connection, channel, adapter);

        var handlerCalled = false;
        Func<TimeTickMessage, Task> handler = _ =>
        {
            handlerCalled = true;
            return Task.CompletedTask;
        };

        using var sub = await sut.SubscribeAsync("queue.test", handler);

        var body = Encoding.UTF8.GetBytes("{ not valid json }");

        await InvokeHandleDeliveryAsync(
            consumer: capturedConsumer!,
            consumerTag: "tag-1",
            deliveryTag: 200UL,
            exchange: "x",
            routingKey: "rk",
            body: body);

        handlerCalled.Should().BeFalse();

        A.CallTo(() => adapter.BasicNackAsync(200UL, false, false, A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
    }

    private static Task InvokeHandleDeliveryAsync(
        AsyncEventingBasicConsumer consumer,
        string consumerTag,
        ulong deliveryTag,
        string exchange,
        string routingKey,
        byte[] body
    )
    {
        var method = consumer.GetType()
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .Where(m => m.Name == "HandleBasicDeliverAsync")
            .FirstOrDefault(m => typeof(Task).IsAssignableFrom(m.ReturnType));

        if (method is null)
            throw new InvalidOperationException(
                $"Consumer type {consumer.GetType().FullName} does not expose HandleBasicDeliverAsync");

        var props = new BasicProperties(); // normalmente implementa IReadOnlyBasicProperties
        var pars = method.GetParameters();

        int stringIndex = 0;
        string NextString() => stringIndex++ switch
        {
            0 => consumerTag,
            1 => exchange,
            2 => routingKey,
            _ => ""
        };

        object?[] args = new object?[pars.Length];

        for (int i = 0; i < pars.Length; i++)
        {
            var t = pars[i].ParameterType;

            if (t == typeof(string))
                args[i] = NextString();
            else if (t == typeof(ulong))
                args[i] = deliveryTag;
            else if (t == typeof(bool))
                args[i] = false; // redelivered
            else if (t == typeof(ReadOnlyMemory<byte>))
                args[i] = new ReadOnlyMemory<byte>(body);
            else if (t == typeof(CancellationToken))
                args[i] = CancellationToken.None;
            else if (t.IsAssignableFrom(typeof(BasicProperties)) || t.IsAssignableFrom(typeof(IReadOnlyBasicProperties)))
                args[i] = props;
            else if (t.IsValueType)
                args[i] = Activator.CreateInstance(t); // default(T)
            else
                args[i] = null;
        }

        var result = method.Invoke(consumer, args);
        return result as Task ?? throw new InvalidOperationException("HandleBasicDeliverAsync did not return a Task.");
    }

}
