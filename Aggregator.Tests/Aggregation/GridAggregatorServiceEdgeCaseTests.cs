using System;
using System.Collections.Generic;
using System.Reflection;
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

public sealed class GridAggregatorServiceEdgeCaseTests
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

        m.Should().NotBeNull();

        var taskObj = m!.Invoke(sut, new object?[] { ch, msg, deliveryTag, ct });
        taskObj.Should().BeAssignableTo<Task>();
        return (Task)taskObj!;
    }

    private static T GetPrivateField<T>(object obj, string fieldName)
    {
        var f = obj.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        f.Should().NotBeNull();
        return (T)f!.GetValue(obj)!;
    }

    [Fact]
    public async Task HandleReadingAsync_WhenMeterAlreadyRegistered_IgnoresMessageType_AndUsesStoredType()
    {
        // Arrange
        var sut = CreateSut();
        var ch = A.Fake<IChannel>();

        A.CallTo(() => ch.BasicAckAsync(A<ulong>._, A<bool>._, A<CancellationToken>._))
            .ReturnsLazily(_ => new ValueTask());

        var ts = new DateTime(2025, 7, 15, 12, 0, 0, DateTimeKind.Utc);

        // First message registers meter as Producer (via "not registered" branch)
        var first = new EnergyReadingMessage
        {
            MeterId = "m-1",
            MeterName = "M1",
            Type = MeterType.Producer,
            Timestamp = ts,
            EnergyKwh = 10
        };

        // Second message *lies* and says Consumer, but service should use stored Producer
        var second = new EnergyReadingMessage
        {
            MeterId = "m-1",
            MeterName = "M1",
            Type = MeterType.Consumer, // should be ignored
            Timestamp = ts,
            EnergyKwh = 7
        };

        // Act
        await InvokeHandleReadingAsync(sut, ch, first, 1);
        await InvokeHandleReadingAsync(sut, ch, second, 2);

        // Assert: both readings counted as production
        GetPrivateField<double>(sut, "_totalProduction").Should().Be(17);
        GetPrivateField<double>(sut, "_totalConsumption").Should().Be(0);

        // meterTypes should remain Producer
        var meterTypes = GetPrivateField<Dictionary<string, MeterType>>(sut, "_meterTypes");
        meterTypes["m-1"].Should().Be(MeterType.Producer);

        // active meters should contain only one id
        var active = GetPrivateField<HashSet<string>>(sut, "_activeMeters");
        active.Should().BeEquivalentTo(new[] { "m-1" });

        // Ack called for both deliveries
        A.CallTo(() => ch.BasicAckAsync(1, false, A<CancellationToken>._)).MustHaveHappenedOnceExactly();
        A.CallTo(() => ch.BasicAckAsync(2, false, A<CancellationToken>._)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task HandleReadingAsync_TickChange_ResetsTotalsAndActiveMeters_Completely()
    {
        // Arrange
        var sut = CreateSut();
        var ch = A.Fake<IChannel>();

        A.CallTo(() => ch.BasicAckAsync(A<ulong>._, A<bool>._, A<CancellationToken>._))
            .ReturnsLazily(_ => new ValueTask());

        A.CallTo(() => ch.BasicPublishAsync(
                A<string>._, A<string>._, A<bool>._, A<BasicProperties>._, A<ReadOnlyMemory<byte>>._, A<CancellationToken>._))
            .ReturnsLazily(_ => new ValueTask());

        var ts1 = new DateTime(2025, 7, 15, 12, 0, 0, DateTimeKind.Utc);
        var ts2 = ts1.AddMinutes(15);

        // Two meters in tick 1
        var r1 = new EnergyReadingMessage { MeterId = "p", MeterName = "P", Type = MeterType.Producer, Timestamp = ts1, EnergyKwh = 100 };
        var r2 = new EnergyReadingMessage { MeterId = "c", MeterName = "C", Type = MeterType.Consumer, Timestamp = ts1, EnergyKwh = 40 };

        // Tick 2 starts: should publish tick 1 and reset, then count this only
        var r3 = new EnergyReadingMessage { MeterId = "p", MeterName = "P", Type = MeterType.Producer, Timestamp = ts2, EnergyKwh = 5 };

        // Act
        await InvokeHandleReadingAsync(sut, ch, r1, 1);
        await InvokeHandleReadingAsync(sut, ch, r2, 2);
        await InvokeHandleReadingAsync(sut, ch, r3, 3);

        // Assert: publish once (for tick 1)
        A.CallTo(() => ch.BasicPublishAsync(
                "energy.balance", "", false,
                A<BasicProperties>.That.Matches(p => p.ContentType == "application/json"),
                A<ReadOnlyMemory<byte>>._,
                A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();

        // Assert internal state is tick2 only
        GetPrivateField<double>(sut, "_totalProduction").Should().Be(5);
        GetPrivateField<double>(sut, "_totalConsumption").Should().Be(0);

        var active = GetPrivateField<HashSet<string>>(sut, "_activeMeters");
        active.Should().BeEquivalentTo(new[] { "p" });
    }
}
