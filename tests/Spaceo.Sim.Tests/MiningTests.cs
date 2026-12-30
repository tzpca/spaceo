using Spaceo.Sim;
using Xunit;

namespace Spaceo.Sim.Tests;

public class MiningTests
{
    [Fact]
    public void Solara_AddsTenOre_AfterTwentyTicks()
    {
        var sim = new GameSimulation(SectorMapFactory.CreateDefaultSector());
        Assert.Equal(60, sim.GetSnapshot().PlayerOre);
        sim.StepTicks(20);
        Assert.Equal(70, sim.GetSnapshot().PlayerOre);
    }

    [Fact]
    public void NeutralSystems_AddNothingToPlayerOre()
    {
        var sector = SectorMapFactory.CreateDefaultSector();
        var sim = new GameSimulation(sector);
        sim.StepTicks(20);
        var snapshot = sim.GetSnapshot();
        Assert.Equal(70, snapshot.PlayerOre);
        Assert.All(
            snapshot.Systems.Where(s => s.Owner == Faction.Neutral),
            system => Assert.Equal(Faction.Neutral, system.Owner));
        Assert.Equal(6, snapshot.Systems.Count(s => s.Owner == Faction.Neutral));
    }

    [Fact]
    public void PlayerOre_IsInteger_AndMatchesPerSecondRatesOverWholeSeconds()
    {
        var sim = new GameSimulation(SectorMapFactory.CreateDefaultSector());
        sim.StepTicks(20 * 5);
        Assert.Equal(60 + 10 * 5, sim.GetSnapshot().PlayerOre);
    }
}
