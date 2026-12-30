using Spaceo.Sim;
using Xunit;

namespace Spaceo.Sim.Tests;

public class BuildShipTests
{
    [Fact]
    public void BuildShip_AtOwnedSystem_DeductsOre_AddsShip_AndEmitsShipBuilt()
    {
        var sim = new GameSimulation(SectorMapFactory.CreateDefaultSector());
        var result = sim.BuildShip("solara");
        Assert.True(result.Success);

        var snapshot = sim.GetSnapshot();
        Assert.Equal(10, snapshot.PlayerOre);
        var fleet = Assert.Single(snapshot.Fleets);
        Assert.Equal(2, fleet.ShipCount);
        Assert.Equal("solara", fleet.CurrentSystemId);

        var events = sim.DrainEvents();
        var built = Assert.Single(events);
        Assert.Equal(SimEventType.ShipBuilt, built.Type);
        Assert.Equal("solara", built.SystemId);
        Assert.Empty(sim.DrainEvents());
    }

    [Fact]
    public void BuildShip_WhenNoFleetStationed_CreatesNextFleetId()
    {
        var sim = new GameSimulation(SectorMapFactory.CreateDefaultSector());
        Assert.True(sim.OrderFleetMove("fleet-1", "vega-gate").Success);
        sim.DrainEvents();

        var result = sim.BuildShip("solara");
        Assert.True(result.Success);
        var snapshot = sim.GetSnapshot();
        Assert.Equal(2, snapshot.Fleets.Count);
        Assert.Contains(snapshot.Fleets, f => f.Id == "fleet-2" && f.ShipCount == 1 && f.CurrentSystemId == "solara");
    }

    [Theory]
    [InlineData("vega-gate", CommandError.NotOwned, CommandMessages.SystemNotOwned)]
    [InlineData("missing-system", CommandError.UnknownSystem, CommandMessages.UnknownSystem)]
    public void BuildShip_InvalidSystem_FailsAndLeavesSnapshotUnchanged(
        string systemId,
        CommandError error,
        string message)
    {
        var sim = new GameSimulation(SectorMapFactory.CreateDefaultSector());
        var before = sim.GetSnapshot().ToCanonicalString();
        var result = sim.BuildShip(systemId);
        Assert.False(result.Success);
        Assert.Equal(error, result.ErrorCode);
        Assert.Equal(message, result.Message);
        Assert.Equal(before, sim.GetSnapshot().ToCanonicalString());
        Assert.Empty(sim.DrainEvents());
    }

    [Fact]
    public void BuildShip_WithInsufficientOre_FailsAndLeavesSnapshotUnchanged()
    {
        var sim = new GameSimulation(SectorMapFactory.CreateDefaultSector());
        Assert.True(sim.BuildShip("solara").Success);
        sim.DrainEvents();
        Assert.Equal(10, sim.GetSnapshot().PlayerOre);

        var before = sim.GetSnapshot().ToCanonicalString();
        var result = sim.BuildShip("solara");
        Assert.False(result.Success);
        Assert.Equal(CommandError.InsufficientOre, result.ErrorCode);
        Assert.Equal(CommandMessages.NotEnoughOre, result.Message);
        Assert.Equal(before, sim.GetSnapshot().ToCanonicalString());
        Assert.Empty(sim.DrainEvents());
    }
}
