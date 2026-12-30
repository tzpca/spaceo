using Spaceo.Sim;
using Xunit;

namespace Spaceo.Sim.Tests;

public class FleetMovementTests
{
    [Fact]
    public void OrderFleetMove_AdjacentTarget_DispatchesAndEmitsFleetDispatched()
    {
        var sim = new GameSimulation(SectorMapFactory.CreateDefaultSector());
        var result = sim.OrderFleetMove("fleet-1", "kestrel-hub");
        Assert.True(result.Success);

        var fleet = Assert.Single(sim.GetSnapshot().Fleets);
        Assert.True(fleet.IsInTransit);
        Assert.Equal("kestrel-hub", fleet.TargetSystemId);
        Assert.Equal(0, fleet.TravelProgress);

        var dispatched = Assert.Single(sim.DrainEvents());
        Assert.Equal(SimEventType.FleetDispatched, dispatched.Type);
        Assert.Equal("fleet-1", dispatched.FleetId);
        Assert.Equal("kestrel-hub", dispatched.SystemId);
    }

    [Theory]
    [InlineData("fleet-1", "terminus", CommandError.NotAdjacent, CommandMessages.TargetNotConnected)]
    [InlineData("fleet-1", "solara", CommandError.SameSystem, CommandMessages.FleetAlreadyThere)]
    [InlineData("fleet-1", "missing", CommandError.UnknownSystem, CommandMessages.UnknownSystem)]
    [InlineData("fleet-9", "vega-gate", CommandError.UnknownFleet, CommandMessages.UnknownFleet)]
    public void OrderFleetMove_InvalidOrders_FailWithoutChangingState(
        string fleetId,
        string target,
        CommandError error,
        string message)
    {
        var sim = new GameSimulation(SectorMapFactory.CreateDefaultSector());
        var before = sim.GetSnapshot().ToCanonicalString();
        var result = sim.OrderFleetMove(fleetId, target);
        Assert.False(result.Success);
        Assert.Equal(error, result.ErrorCode);
        Assert.Equal(message, result.Message);
        Assert.Equal(before, sim.GetSnapshot().ToCanonicalString());
        Assert.Empty(sim.DrainEvents());
    }

    [Fact]
    public void OrderFleetMove_WhileInTransit_FailsWithoutChangingState()
    {
        var sim = new GameSimulation(SectorMapFactory.CreateDefaultSector());
        Assert.True(sim.OrderFleetMove("fleet-1", "vega-gate").Success);
        sim.DrainEvents();
        sim.StepTicks(3);

        var before = sim.GetSnapshot().ToCanonicalString();
        var result = sim.OrderFleetMove("fleet-1", "kestrel-hub");
        Assert.False(result.Success);
        Assert.Equal(CommandError.FleetInTransit, result.ErrorCode);
        Assert.Equal(CommandMessages.FleetInTransit, result.Message);
        Assert.Equal(before, sim.GetSnapshot().ToCanonicalString());
    }

    [Fact]
    public void AcceptedOrder_AdvancesTravelProgress_AndArrivesAfterLengthOverSixTicks()
    {
        const int length = 360;
        var ticksToArrive = length / 6;
        var sim = new GameSimulation(SectorMapFactory.CreateDefaultSector());
        Assert.True(sim.OrderFleetMove("fleet-1", "kestrel-hub").Success);
        sim.DrainEvents();

        sim.StepTicks(1);
        var afterOne = Assert.Single(sim.GetSnapshot().Fleets);
        Assert.True(afterOne.IsInTransit);
        Assert.Equal(6.0 / length, afterOne.TravelProgress, 10);

        sim.StepTicks(ticksToArrive - 2);
        var beforeArrival = Assert.Single(sim.GetSnapshot().Fleets);
        Assert.True(beforeArrival.IsInTransit);
        Assert.InRange(beforeArrival.TravelProgress, 0.0001, 0.9999);

        sim.StepTicks(1);
        var arrived = Assert.Single(sim.GetSnapshot().Fleets);
        Assert.False(arrived.IsInTransit);
        Assert.Equal("kestrel-hub", arrived.CurrentSystemId);
        Assert.Null(arrived.TargetSystemId);
        Assert.Equal(0, arrived.TravelProgress);

        var events = sim.DrainEvents();
        Assert.Contains(events, e => e.Type == SimEventType.FleetArrived && e.FleetId == "fleet-1");
    }
}
