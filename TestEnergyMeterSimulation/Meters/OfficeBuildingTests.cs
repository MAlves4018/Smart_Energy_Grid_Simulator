using System;
using System.Threading.Tasks;
using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Time;
using Shared;
using Xunit;

namespace TestEnergyMeterSimulation.Meters
{
    /// <summary>
    /// Unit tests for the OfficeBuilding load model.
    /// These tests cover identity, theoretical limits, weekday/weekend behavior,
    /// seasonal effects and core invariants.
    /// </summary>
    public class OfficeBuildingTests
    {
        /// <summary>
        /// This test verifies that OfficeBuilding is a Consumer and preserves identity values.
        /// </summary>
        [Fact]
        public void Create_OfficeBuilding_HasConsumerType_And_PreservesIdentity()
        {
            // Arrange & Act
            var office = new OfficeBuilding("HQ Building", "CBD");

            // Assert
            Assert.NotNull(office);
            Assert.Equal(MeterType.Consumer, office.Type);
            Assert.Equal("HQ Building", office.Name);
            Assert.Equal("CBD", office.Location);
        }

        /// <summary>
        /// This test validates that TheoreticalMaxPerInterval matches the documented formula:
        /// PeakKwh * WinterMultiplier * (1 + VariationPct) = 150 * 1.20 * 1.05.
        /// </summary>
        [Fact]
        public void TheoreticalMaxPerInterval_Matches_Design_Formula()
        {
            // Arrange
            const double expected = 150.0 * 1.20 * 1.05;

            // Act
            var max = OfficeBuilding.TheoreticalMaxPerInterval;

            // Assert
            Assert.Equal(expected, max, 6);
        }

        /// <summary>
        /// This parameterized test checks representative timestamps for each time-band
        /// (peak, evening, night), different seasons (winter, summer, shoulder)
        /// and weekend vs weekday, asserting that the output stays in the expected
        /// jitter window around the target load.
        /// </summary>
        [Theory]
        // Winter weekday, peak hours: 150 * 1.0 * 1.20 = 180 kWh
        [InlineData(2025, 1, 13, 10, false, 180.0)]
        // Summer weekday, evening hours: 50 * 1.0 * 1.15 = 57.5 kWh
        [InlineData(2025, 7, 15, 18, false, 57.5)]
        // Spring weekend, night hours: 20 * 0.30 * 1.0 = 6.0 kWh
        [InlineData(2025, 4, 19, 2,  true,  6.0)]
        public async Task ComputeKwh_Stays_Within_Expected_Window(
            int year,
            int month,
            int day,
            int hour,
            bool isWeekend,
            double expectedTarget)
        {
            // Arrange
            var ts = new DateTime(year, month, day, hour, 0, 0);
            // Sanity check on weekend flag – helpful if test data is changed later.
            if (isWeekend)
            {
                Assert.True(ts.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday,
                    "Timestamp must represent a weekend day for this test case.");
            }
            else
            {
                Assert.False(ts.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday,
                    "Timestamp must represent a weekday for this test case.");
            }

            var office = new OfficeBuilding("HQ Building", "CBD");

            // 5% jitter window around the target.
            var minExpected = expectedTarget * 0.95;
            var maxExpected = expectedTarget * 1.05;

            // Act
            var kwh = await office.GetEnergyReadingAsync(ts);

            // Assert
            Assert.InRange(kwh, minExpected, maxExpected);
            Assert.False(double.IsNaN(kwh) || double.IsInfinity(kwh),
                "OfficeBuilding consumption must be finite.");
        }

        /// <summary>
        /// This test compares a weekday (Friday) with a weekend day (Saturday)
        /// and verifies that the total weekday consumption is higher than the weekend one.
        /// </summary>
        [Fact]
        public async Task Weekday_Consumption_Is_Higher_Than_Weekend()
        {
            // Arrange
            var weekday = new DateTime(2025, 7, 18); // Friday
            var weekend = new DateTime(2025, 7, 19); // Saturday

            var officeWeekday = new OfficeBuilding("HQ Building", "CBD");
            var officeWeekend = new OfficeBuilding("HQ Building", "CBD");

            // Act
            var weekdayTotal = await SumDayAsync(officeWeekday, weekday);
            var weekendTotal = await SumDayAsync(officeWeekend, weekend);

            // Assert
            Assert.True(weekdayTotal > weekendTotal,
                $"Expected weekday consumption ({weekdayTotal}) to be higher than weekend ({weekendTotal}).");
        }

        /// <summary>
        /// This test scans a full weekday and ensures that every per-interval value
        /// is finite, non-negative and does not exceed the theoretical maximum.
        /// </summary>
        [Fact]
        public async Task PerInterval_Consumption_Is_Finite_NonNegative_And_Bounded()
        {
            // Arrange
            var date = new DateTime(2025, 7, 18); // Friday
            var office = new OfficeBuilding("HQ Building", "CBD");
            var theoreticalMax = OfficeBuilding.TheoreticalMaxPerInterval;

            // Act & Assert
            foreach (var ts in SimulationClock.GenerateDayStamps(date))
            {
                var kwh = await office.GetEnergyReadingAsync(ts);
                Assert.True(kwh >= 0.0, "OfficeBuilding consumption must never be negative.");
                Assert.True(kwh <= theoreticalMax,
                    "OfficeBuilding consumption must not exceed the theoretical maximum.");
                Assert.False(double.IsNaN(kwh) || double.IsInfinity(kwh),
                    "OfficeBuilding consumption must be a finite value.");
            }
        }

        /// <summary>
        /// Helper that sums one full day of OfficeBuilding consumption.
        /// </summary>
        private static async Task<double> SumDayAsync(OfficeBuilding office, DateTime date)
        {
            var total = 0.0;
            foreach (var ts in SimulationClock.GenerateDayStamps(date))
            {
                total += await office.GetEnergyReadingAsync(ts);
            }

            return total;
        }
    }
}
