using Spaceo.Sim;
using Xunit;

namespace Spaceo.Sim.Tests;

public class ClaimingTests
{
    [Fact]
    public void ArrivalAtNeutralSystem_ClaimsIt_EmitsSystemClaimed_AndMinesFromFollowingTicks()
    {
        const int length = 324;
        var ticksToArrive = length / 6;
        var sim = new GameSimulation(SectorMapFactory.CreateDefaultSector());
        Assert.True(sim.OrderFleetMove("fleet-1", "vega-gate").Success);
        sim.DrainEvents();

        sim.StepTicks(ticksToArrive - 1);
        var before = sim.GetSnapshot();
        Assert.Equal(Faction.Neutral, before.Systems.Single(s => s.Id == "vega-gate").Owner);

        var oreBeforeArrivalTick = before.PlayerOre;
        sim.StepTicks(1);
        var claimed = sim.GetSnapshot();
        Assert.Equal(Faction.Player, claimed.Systems.Single(s => s.Id == "vega-gate").Owner);

        var events = sim.DrainEvents();
        var arrivedIndex = events.ToList().FindIndex(e => e.Type == SimEventType.FleetArrived);
        var claimedIndex = events.ToList().FindIndex(e => e.Type == SimEventType.SystemClaimed);
        Assert.True(arrivedIndex >= 0);
        Assert.True(claimedIndex > arrivedIndex);
        Assert.Equal("vega-gate", events[claimedIndex].SystemId);

        // Arrival tick still mines only systems owned at the start of the tick (solara).
        // Solara produces 10 ore per 20 ticks, so one extra tick adds either 0 or 1 ore
        // depending on the accumulator; Vega Gate must not contribute on the claim tick.
        var oreOnClaimTick = claimed.PlayerOre;
        Assert.InRange(oreOnClaimTick, oreBeforeArrivalTick, oreBeforeArrivalTick + 1);

        var oreAfterClaim = claimed.PlayerOre;
        sim.StepTicks(20);
        var afterMining = sim.GetSnapshot();
        // solara 10/sec + vega-gate 6/sec = 16 ore over the next 20 ticks.
        Assert.Equal(oreAfterClaim + 16, afterMining.PlayerOre);
    }

    [Fact]
    public void ArrivalAtPlayerOwnedSystem_EmitsOnlyFleetArrived()
    {
        var sim = new GameSimulation(SectorMapFactory.CreateDefaultSector());
        Assert.True(sim.OrderFleetMove("fleet-1", "vega-gate").Success);
        sim.StepTicks(324 / 6);
        sim.DrainEvents();

        Assert.True(sim.OrderFleetMove("fleet-1", "solara").Success);
        sim.DrainEvents();
        sim.StepTicks(324 / 6);

        var events = sim.DrainEvents();
        Assert.Contains(events, e => e.Type == SimEventType.FleetArrived);
        Assert.DoesNotContain(events, e => e.Type == SimEventType.SystemClaimed);
        Assert.Equal(Faction.Player, sim.GetSnapshot().Systems.Single(s => s.Id == "solara").Owner);
    }
}
