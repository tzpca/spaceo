namespace Spaceo.Sim;

public sealed class SectorDefinition
{
    public SectorDefinition(
        IReadOnlyList<StarSystem> systems,
        IReadOnlyList<Lane> lanes,
        long startingOre,
        IReadOnlyList<Fleet> startingFleets,
        long startingTick = 0,
        SimSpeed startingSpeed = SimSpeed.Normal)
    {
        Systems = systems;
        Lanes = lanes;
        StartingOre = startingOre;
        StartingFleets = startingFleets;
        StartingTick = startingTick;
        StartingSpeed = startingSpeed;
    }

    public IReadOnlyList<StarSystem> Systems { get; }
    public IReadOnlyList<Lane> Lanes { get; }
    public long StartingOre { get; }
    public IReadOnlyList<Fleet> StartingFleets { get; }
    public long StartingTick { get; }
    public SimSpeed StartingSpeed { get; }
}
