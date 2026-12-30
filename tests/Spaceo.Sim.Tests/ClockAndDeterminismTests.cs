using Spaceo.Sim;
using Xunit;

namespace Spaceo.Sim.Tests;

public class ClockAndDeterminismTests
{
    [Fact]
    public void Paused_Step_AdvancesZeroTicks()
    {
        var sim = NewSim();
        Assert.True(sim.SetSpeed(SimSpeed.Paused).Success);
        sim.Step(1.0);
        sim.Step(0.25);
        Assert.Equal(0, sim.GetSnapshot().Tick);
        Assert.Equal(SimSpeed.Paused, sim.GetSnapshot().Speed);
    }

    [Fact]
    public void NormalSpeed_OneSecondOfStep_AdvancesTwentyTicks()
    {
        var sim = NewSim();
        sim.Step(1.0);
        Assert.Equal(20, sim.GetSnapshot().Tick);
    }

    [Fact]
    public void FastSpeed_OneSecondOfStep_AdvancesFortyTicks()
    {
        var sim = NewSim();
        Assert.True(sim.SetSpeed(SimSpeed.Fast).Success);
        sim.Step(1.0);
        Assert.Equal(40, sim.GetSnapshot().Tick);
    }

    [Theory]
    [InlineData(new[] { 1.0 })]
    [InlineData(new[] { 0.5, 0.5 })]
    [InlineData(new[] { 0.25, 0.25, 0.25, 0.25 })]
    [InlineData(new[] { 0.1, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1, 0.1 })]
    public void NormalSpeed_TickCount_IsIndependentOfFrameSplit(double[] frames)
    {
        var sim = NewSim();
        foreach (var frame in frames)
        {
            sim.Step(frame);
        }

        Assert.Equal(20, sim.GetSnapshot().Tick);
    }

    [Fact]
    public void Step_IgnoresNonPositiveDeltas()
    {
        var sim = NewSim();
        sim.Step(0);
        sim.Step(-0.5);
        Assert.Equal(0, sim.GetSnapshot().Tick);
    }

    [Fact]
    public void StepTicks_AdvancesExactlyRegardlessOfSpeed_AndIgnoresNonPositive()
    {
        var sim = NewSim();
        Assert.True(sim.SetSpeed(SimSpeed.Paused).Success);
        sim.StepTicks(7);
        Assert.Equal(7, sim.GetSnapshot().Tick);
        sim.StepTicks(0);
        sim.StepTicks(-3);
        Assert.Equal(7, sim.GetSnapshot().Tick);
    }

    [Fact]
    public void SetSpeed_RejectsInvalidValuesWithoutChange()
    {
        var sim = NewSim();
        var before = sim.GetSnapshot().ToCanonicalString();
        var result = sim.SetSpeed((SimSpeed)99);
        Assert.False(result.Success);
        Assert.Equal(CommandError.InvalidSpeed, result.ErrorCode);
        Assert.Equal(before, sim.GetSnapshot().ToCanonicalString());
    }

    [Fact]
    public void IdenticalCommandSequences_ProduceByteIdenticalCanonicalSnapshots()
    {
        var first = RunScript();
        var second = RunScript();
        Assert.Equal(first, second);
    }

    private static string RunScript()
    {
        var sim = NewSim();
        sim.Step(0.2);
        sim.BuildShip("solara");
        sim.OrderFleetMove("fleet-1", "kestrel-hub");
        sim.SetSpeed(SimSpeed.Fast);
        sim.Step(0.5);
        sim.SetSpeed(SimSpeed.Paused);
        sim.Step(1.0);
        sim.SetSpeed(SimSpeed.Normal);
        sim.StepTicks(40);
        sim.DrainEvents();
        return sim.GetSnapshot().ToCanonicalString();
    }

    private static GameSimulation NewSim() => new(SectorMapFactory.CreateDefaultSector());
}
