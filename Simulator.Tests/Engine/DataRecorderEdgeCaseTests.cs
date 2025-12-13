using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Energy_Meter_Simulation.Domain.Meters;
using Energy_Meter_Simulation.Domain.Meters.Consumer;
using Energy_Meter_Simulation.Domain.Time;
using Energy_Meter_Simulation.Engine;
using Shared;
using Xunit;

namespace Simulator.Tests.Engine;

public class DataRecorderEdgeCaseTests
{
    private sealed class NonEnergyMeterFake : IEnergyMeter
    {
        public NonEnergyMeterFake(MeterType type, string name)
        {
            Type = type;
            Name = name;
            Id = Guid.NewGuid().ToString("N");
        }

        public string Id { get; }
        public string Name { get; }
        public MeterType Type { get; }

        public Task<double> GetEnergyReadingAsync(DateTime timestamp) => Task.FromResult(0.0);
    }

    [Fact]
    public void GetCombinedTotals_Ignores_Grid_And_Throws_On_Unknown_Type()
    {
        // Arrange: not EnergyMeter => GetDailyTotal returns 0.0
        var grid = new NonEnergyMeterFake(MeterType.Grid, "Grid");
        var prod = new NonEnergyMeterFake(MeterType.Producer, "P");
        var cons = new NonEnergyMeterFake(MeterType.Consumer, "C");

        var recorder = new DataRecorder(new List<IEnergyMeter> { grid, prod, cons });

        // Act
        var totals = recorder.GetCombinedTotals();

        // Assert
        Assert.Equal(0.0, totals.Production);
        Assert.Equal(0.0, totals.Consumption);

        // default branch: invalid MeterType
        var invalid = new NonEnergyMeterFake((MeterType)12345, "Invalid");
        var recorder2 = new DataRecorder(new List<IEnergyMeter> { invalid });

        Assert.Throws<ArgumentOutOfRangeException>(() => recorder2.GetCombinedTotals());
    }

    [Fact]
    public void GetPeakLoad_And_MinLoad_When_No_ConsumerProfileData_Return_Default_Extremes()
    {
        // Arrange: consumer but not EnergyMeter => GetDayProfile returns []
        var cons = new NonEnergyMeterFake(MeterType.Consumer, "C1");
        var recorder = new DataRecorder(new List<IEnergyMeter> { cons });

        // Act
        var peak = recorder.GetPeakLoad();
        var min = recorder.GetMinLoad();

        // Assert: no candidates found
        Assert.Equal(default, peak.Time);
        Assert.Equal(double.MinValue, peak.Value);

        Assert.Equal(default, min.Time);
        Assert.Equal(double.MaxValue, min.Value);
    }

    [Fact]
    public void ExportFlat_When_MetersAreNot_EnergyMeter_Is_Empty()
    {
        var m1 = new NonEnergyMeterFake(MeterType.Producer, "P1");
        var m2 = new NonEnergyMeterFake(MeterType.Consumer, "C1");

        var recorder = new DataRecorder(new List<IEnergyMeter> { m1, m2 });

        var flat = recorder.ExportFlat().ToList();

        Assert.Empty(flat);
    }

    [Fact]
    public void RowsForTick_Skips_NonEnergyMeter_And_Returns_Empty()
    {
        var m = new NonEnergyMeterFake(MeterType.Consumer, "C1");
        var recorder = new DataRecorder(new List<IEnergyMeter> { m });

        var ts = new DateTime(2025, 7, 15, 12, 0, 0);

        var rows = recorder.RowsForTick(ts);

        Assert.Empty(rows);
    }

    [Fact]
    public void RowsForTick_Skips_When_CurrentDay_Not_Full_96_Ticks()
    {
        // Arrange: use a real EnergyMeter-derived consumer and run a day to populate CurrentDay
        var meters = new List<IEnergyMeter>
        {
            new OfficeBuilding("Office", "City")
        };

        var start = new DateTime(2025, 7, 15);
        var engine = new SimulationEngine(meters, start);
        engine.RunFullDay();

        var em = (EnergyMeter)meters.Single(); // OfficeBuilding derives from EnergyMeter in this project

        // Make CurrentDay incomplete to trigger: if (em.CurrentDay.Count != SimulationClock.MaxTicks) continue;
        // TimeInterval has 2 args in your project; we don't create new ones here, just remove one.
        Assert.Equal(SimulationClock.MaxTicks, em.CurrentDay.Count);
        em.CurrentDay.RemoveAt(em.CurrentDay.Count - 1);
        Assert.NotEqual(SimulationClock.MaxTicks, em.CurrentDay.Count);

        var recorder = new DataRecorder(meters);

        var ts = new DateTime(2025, 7, 15, 12, 0, 0);

        // Act
        var rows = recorder.RowsForTick(ts);

        // Assert
        Assert.Empty(rows);
    }

    [Fact]
    public void RowsForTick_Skips_When_Timestamp_Not_Aligned_To_Day()
    {
        // Arrange: real meter with full day
        var meters = new List<IEnergyMeter>
        {
            new OfficeBuilding("Office", "City")
        };

        var start = new DateTime(2025, 7, 15);
        var engine = new SimulationEngine(meters, start);
        engine.RunFullDay();

        var em = (EnergyMeter)meters.Single();
        Assert.Equal(SimulationClock.MaxTicks, em.CurrentDay.Count);

        var recorder = new DataRecorder(meters);

        // timestamp on another day => IsAlignedToDay(dayStart, ts) == false => continue
        var tsOtherDay = new DateTime(2025, 7, 16, 12, 0, 0);

        // Act
        var rows = recorder.RowsForTick(tsOtherDay);

        // Assert
        Assert.Empty(rows);
    }

    [Fact]
    public void TimeInterval_PrimaryConstructor_Has_TwoArgs_SanityCheck()
    {
        // Este teste só existe para evitar voltares a cair no erro "2 params but invoked with 3"
        var start = new DateTime(2025, 7, 15, 0, 0, 0);

        // TimeInterval in your project is constructed with 2 args (Start, EnergyKwh)
        var ti = new TimeInterval(start, 1.0);

        Assert.Equal(start, ti.Start);
        Assert.Equal(1.0, ti.EnergyKwh);
    }
}
