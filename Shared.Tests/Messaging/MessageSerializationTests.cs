using System;
using System.Collections.Generic;
using System.Text.Json;
using FluentAssertions;
using Shared.Messages;
using Shared.Time;
using Xunit;

namespace Shared.Tests.Messaging
{
    public class MessageSerializationTests
    {
        private static T RoundTrip<T>(T message)
        {
            var json = JsonSerializer.Serialize(message);
            var result = JsonSerializer.Deserialize<T>(json);

            Assert.NotNull(result);
            return result!;
        }
        
        [Fact]
        public void EnergyReadingMessage_SerializesAndDeserializes_Correctly()
        {
            // Arrange
            var original = new EnergyReadingMessage
            {
                MeterId = "test-001",
                MeterName = "Test Meter",
                Type = MeterType.Producer,
                Timestamp = DateTime.UtcNow,
                EnergyKwh = 1234.56,
                Metadata = new Dictionary<string, object>
                {
                    { "temperature", 25.5 },
                    { "efficiency", 0.95 }
                }
            };
            // Act
            var json = JsonSerializer.Serialize(original);
            var deserialized = JsonSerializer.Deserialize<EnergyReadingMessage>(json);
            // Assert
            deserialized.Should().NotBeNull();
            deserialized!.MeterId.Should().Be(original.MeterId);
            deserialized.MeterName.Should().Be(original.MeterName);
            deserialized.Type.Should().Be(original.Type);
            deserialized.EnergyKwh.Should().Be(original.EnergyKwh);
            deserialized.Timestamp.Should().BeCloseTo(original.Timestamp, TimeSpan.FromMilliseconds(100));

            deserialized.Metadata.Should().NotBeNull();
            deserialized.Metadata!.Should().ContainKeys("temperature", "efficiency");

            GetDouble(deserialized.Metadata["temperature"]).Should().Be(25.5);
            GetDouble(deserialized.Metadata["efficiency"]).Should().Be(0.95);
        }
        
        private static double GetDouble(object value)
        {
            return value switch
            {
                double d => d,
                float f => f,
                decimal m => (double)m,
                JsonElement je when je.ValueKind == JsonValueKind.Number => je.GetDouble(),
                _ => throw new InvalidOperationException($"Metadata value is not a number. Type={value?.GetType().Name}")
            };
        }

        [Fact]
        public void EnergyReadingMessage_RoundTrip_Preserves_Values()
        {
            // Arrange
            var msg = new EnergyReadingMessage
            {
                MeterId = "pv-001",
                MeterName = "Solar Farm 001",
                Type = MeterType.Producer,
                Timestamp = new DateTime(2025, 7, 15, 12, 0, 0, DateTimeKind.Utc),
                EnergyKwh = 123.45,
                TickNumber = 42,
                Metadata = null
            };

            // Act
            var clone = RoundTrip(msg);

            // Assert
            Assert.Equal(msg.MeterId, clone.MeterId);
            Assert.Equal(msg.MeterName, clone.MeterName);
            Assert.Equal(msg.Type, clone.Type);
            Assert.Equal(msg.Timestamp, clone.Timestamp);
            Assert.Equal(msg.EnergyKwh, clone.EnergyKwh, precision: 6);
            Assert.Equal(msg.TickNumber, clone.TickNumber);
            Assert.Null(clone.Metadata);
        }

        [Fact]
        public void MeterRegistrationMessage_RoundTrip_Preserves_Values()
        {
            // Arrange
            var msg = new MeterRegistrationMessage
            {
                MeterId = "wind-002",
                MeterName = "Wind Turbine 002",
                Type = MeterType.Producer,
                RegisteredAt = new DateTime(2025, 7, 15, 8, 30, 0, DateTimeKind.Utc)
            };

            // Act
            var clone = RoundTrip(msg);

            // Assert
            Assert.Equal(msg.MeterId, clone.MeterId);
            Assert.Equal(msg.MeterName, clone.MeterName);
            Assert.Equal(msg.Type, clone.Type);
            Assert.Equal(msg.RegisteredAt, clone.RegisteredAt);
        }

        [Fact]
        public void GridBalanceMessage_RoundTrip_Preserves_Values()
        {
            // Arrange
            var msg = new GridBalanceMessage(new List<string> { "pv-001", "wind-002" })
            {
                Timestamp = new DateTime(2025, 7, 15, 12, 0, 0, DateTimeKind.Utc),
                TotalProduction = 1000,
                TotalConsumption = 1500,
                GridBalance = -500
            };

            // Act
            var clone = RoundTrip(msg);

            // Assert
            Assert.Equal(msg.Timestamp, clone.Timestamp);
            Assert.Equal(msg.TotalProduction, clone.TotalProduction, precision: 6);
            Assert.Equal(msg.TotalConsumption, clone.TotalConsumption, precision: 6);
            Assert.Equal(msg.GridBalance, clone.GridBalance, precision: 6);

            Assert.NotNull(clone.ActiveMeterIds);
            Assert.Equal(msg.ActiveMeterIds.Count, clone.ActiveMeterIds.Count);
            Assert.Equal(msg.ActiveMeterIds, clone.ActiveMeterIds);
        }

        [Fact]
        public void TimeTickMessage_RoundTrip_Preserves_Values()
        {
            // Arrange
            var msg = new TimeTickMessage
            {
                SimulatedTime = new DateTime(2025, 7, 15, 12, 0, 0, DateTimeKind.Utc),
                TickNumber = 99,
                Interval = TimeSpan.FromMinutes(15)
            };

            // Act
            var clone = RoundTrip(msg);

            // Assert
            Assert.Equal(msg.SimulatedTime, clone.SimulatedTime);
            Assert.Equal(msg.TickNumber, clone.TickNumber);
            Assert.Equal(msg.Interval, clone.Interval);
        }

        [Fact]
        public void ClockControlMessage_RoundTrip_Preserves_Values()
        {
            // Arrange
            var msg = new ClockControlMessage
            {
                Command = ClockCommand.Pause,
                SpeedFactor = 2.0
            };

            // Act
            var clone = RoundTrip(msg);

            // Assert
            Assert.Equal(msg.Command, clone.Command);
            Assert.Equal(msg.SpeedFactor, clone.SpeedFactor);
        }
    }
}
