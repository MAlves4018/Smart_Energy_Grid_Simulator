using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FakeItEasy;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using RabbitMQ.Client;
using Shared;
using Shared.Messages;
using Xunit;
using Microsoft.Extensions.Options;
using Shared.Configuration;

namespace Aggregator.Tests.Aggregation;

public sealed class GridAggregatorServiceTests
{
    private static Aggregator.GridAggregatorService CreateSut(RabbitMqOptions? opts = null)
    {
        var options = Options.Create(opts ?? new RabbitMqOptions
        {
            Host = "rabbitmq",
            Port = 5672,
            Username = "admin",
            Password = "admin123"
        });

        return new Aggregator.GridAggregatorService(
            NullLogger<Aggregator.GridAggregatorService>.Instance,
            options);
    }

    private static Task InvokeHandleReadingAsync(
        Aggregator.GridAggregatorService sut,
        IChannel ch,
        EnergyReadingMessage msg,
        ulong deliveryTag,
        CancellationToken ct = default)
    {
        var m = typeof(Aggregator.GridAggregatorService)
            .GetMethod("HandleReadingAsync", BindingFlags.Instance | BindingFlags.NonPublic);

        m.Should().NotBeNull("GridAggregatorService must have private HandleReadingAsync");

        var taskObj = m!.Invoke(sut, new object?[] { ch, msg, deliveryTag, ct });

        taskObj.Should().NotBeNull("HandleReadingAsync should return a Task-like object");
        taskObj.Should().BeAssignableTo<Task>(); // <-- aceita Task e Task<T>

        return (Task)taskObj!;
    }

    private static T GetPrivateField<T>(object obj, string fieldName)
    {
        var f = obj.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        f.Should().NotBeNull($"Missing private field '{fieldName}'");
        return (T)f!.GetValue(obj)!;
    }

    [Fact]
    public async Task HandleReadingAsync_SameTimestamp_AccumulatesProductionAndConsumption_AndAcks()
    {
        // Arrange
        var sut = CreateSut();
        var ch = A.Fake<IChannel>();

        // ValueTask-returning methods: use ReturnsLazily
        A.CallTo(() => ch.BasicAckAsync(A<ulong>._, A<bool>._, A<CancellationToken>._))
            .ReturnsLazily(_ => new ValueTask());

        // Two readings, same tick
        var ts = new DateTime(2025, 7, 15, 12, 0, 0, DateTimeKind.Utc);

        var producer = new EnergyReadingMessage
        {
            MeterId = "p-1",
            MeterName = "Producer 1",
            Type = MeterType.Producer,
            Timestamp = ts,
            EnergyKwh = 1000
        };

        var consumer = new EnergyReadingMessage
        {
            MeterId = "c-1",
            MeterName = "Consumer 1",
            Type = MeterType.Consumer,
            Timestamp = ts,
            EnergyKwh = 250
        };

        // Act
        await InvokeHandleReadingAsync(sut, ch, producer, deliveryTag: 1);
        await InvokeHandleReadingAsync(sut, ch, consumer, deliveryTag: 2);

        // Assert internal state
        GetPrivateField<double>(sut, "_totalProduction").Should().Be(1000);
        GetPrivateField<double>(sut, "_totalConsumption").Should().Be(250);

        var active = GetPrivateField<HashSet<string>>(sut, "_activeMeters");
        active.Should().BeEquivalentTo(new[] { "p-1", "c-1" });

        // Ack called once per message
        A.CallTo(() => ch.BasicAckAsync(1, false, A<CancellationToken>._)).MustHaveHappenedOnceExactly();
        A.CallTo(() => ch.BasicAckAsync(2, false, A<CancellationToken>._)).MustHaveHappenedOnceExactly();

        // No publish yet (same timestamp)
        A.CallTo(() => ch.BasicPublishAsync(
                A<string>._, A<string>._, A<bool>._, A<BasicProperties>._, A<ReadOnlyMemory<byte>>._, A<CancellationToken>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task HandleReadingAsync_WhenTimestampChanges_PublishesPreviousBalance_Resets_AndContinues()
    {
        // Arrange
        var sut = CreateSut();
        var ch = A.Fake<IChannel>();

        A.CallTo(() => ch.BasicAckAsync(A<ulong>._, A<bool>._, A<CancellationToken>._))
            .ReturnsLazily(_ => new ValueTask());

        ReadOnlyMemory<byte> publishedBody = default;

        A.CallTo(() => ch.BasicPublishAsync(
                A<string>._,
                A<string>._,
                A<bool>._,
                A<BasicProperties>._,
                A<ReadOnlyMemory<byte>>._,
                A<CancellationToken>._))
            .Invokes(call => publishedBody = (ReadOnlyMemory<byte>)call.Arguments[4]!)
            .ReturnsLazily(_ => new ValueTask());

        var ts1 = new DateTime(2025, 7, 15, 12, 0, 0, DateTimeKind.Utc);
        var ts2 = ts1.AddMinutes(15);

        var r1 = new EnergyReadingMessage
        {
            MeterId = "p-1",
            MeterName = "Producer 1",
            Type = MeterType.Producer,
            Timestamp = ts1,
            EnergyKwh = 1000
        };

        var r2 = new EnergyReadingMessage
        {
            MeterId = "c-1",
            MeterName = "Consumer 1",
            Type = MeterType.Consumer,
            Timestamp = ts1,
            EnergyKwh = 200
        };

        // This one starts a new tick -> should publish balance for ts1 and reset
        var r3 = new EnergyReadingMessage
        {
            MeterId = "p-2",
            MeterName = "Producer 2",
            Type = MeterType.Producer,
            Timestamp = ts2,
            EnergyKwh = 50
        };

        // Act
        await InvokeHandleReadingAsync(sut, ch, r1, 1);
        await InvokeHandleReadingAsync(sut, ch, r2, 2);
        await InvokeHandleReadingAsync(sut, ch, r3, 3);

        // Assert publish happened for previous tick
        A.CallTo(() => ch.BasicPublishAsync(
                "energy.balance",
                "",
                false,
                A<BasicProperties>.That.Matches(p => p.ContentType == "application/json"),
                A<ReadOnlyMemory<byte>>._,
                A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();

        publishedBody.Length.Should().BeGreaterThan(0);

        var json = Encoding.UTF8.GetString(publishedBody.ToArray());
        var balance = JsonSerializer.Deserialize<GridBalanceMessage>(json);
        balance.Should().NotBeNull();

        balance!.Timestamp.Should().Be(ts1);
        balance.TotalProduction.Should().Be(1000);
        balance.TotalConsumption.Should().Be(200);
        balance.GridBalance.Should().Be(800);
        balance.ActiveMeterIds.Should().BeEquivalentTo(new[] { "p-1", "c-1" });

        // After reset + r3, internal totals should reflect the new tick only
        GetPrivateField<double>(sut, "_totalProduction").Should().Be(50);
        GetPrivateField<double>(sut, "_totalConsumption").Should().Be(0);

        var active = GetPrivateField<HashSet<string>>(sut, "_activeMeters");
        active.Should().BeEquivalentTo(new[] { "p-2" });

        // Ack called for all messages
        A.CallTo(() => ch.BasicAckAsync(1, false, A<CancellationToken>._)).MustHaveHappenedOnceExactly();
        A.CallTo(() => ch.BasicAckAsync(2, false, A<CancellationToken>._)).MustHaveHappenedOnceExactly();
        A.CallTo(() => ch.BasicAckAsync(3, false, A<CancellationToken>._)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task HandleReadingAsync_WhenMeterNotRegistered_UsesMessageType_AndStoresIt()
    {
        // Arrange
        var sut = CreateSut();
        var ch = A.Fake<IChannel>();

        A.CallTo(() => ch.BasicAckAsync(A<ulong>._, A<bool>._, A<CancellationToken>._))
            .ReturnsLazily(_ => new ValueTask());

        var ts = new DateTime(2025, 7, 15, 12, 0, 0, DateTimeKind.Utc);

        var msg = new EnergyReadingMessage
        {
            MeterId = "unknown-1",
            MeterName = "Unknown",
            Type = MeterType.Consumer, // should be used and stored
            Timestamp = ts,
            EnergyKwh = 10
        };

        // Act
        await InvokeHandleReadingAsync(sut, ch, msg, 1);

        // Assert: consumption increased
        GetPrivateField<double>(sut, "_totalConsumption").Should().Be(10);

        // Assert: meterTypes map contains it
        var meterTypes = GetPrivateField<Dictionary<string, MeterType>>(sut, "_meterTypes");
        meterTypes.Should().ContainKey("unknown-1");
        meterTypes["unknown-1"].Should().Be(MeterType.Consumer);
    }
}
