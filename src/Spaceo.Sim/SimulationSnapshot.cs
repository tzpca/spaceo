using System.Globalization;
using System.Text;

namespace Spaceo.Sim;

public sealed class SimulationSnapshot
{
    public SimulationSnapshot(
        long tick,
        SimSpeed speed,
        long playerOre,
        IReadOnlyList<StarSystem> systems,
        IReadOnlyList<Lane> lanes,
        IReadOnlyList<Fleet> fleets)
    {
        Tick = tick;
        Speed = speed;
        PlayerOre = playerOre;
        Systems = systems;
        Lanes = lanes;
        Fleets = fleets;
    }

    public long Tick { get; }
    public SimSpeed Speed { get; }
    public long PlayerOre { get; }
    public IReadOnlyList<StarSystem> Systems { get; }
    public IReadOnlyList<Lane> Lanes { get; }
    public IReadOnlyList<Fleet> Fleets { get; }

    public string ToCanonicalString()
    {
        var culture = CultureInfo.InvariantCulture;
        var builder = new StringBuilder();
        builder.Append("tick=").Append(Tick.ToString(culture)).Append('\n');
        builder.Append("speed=").Append(Speed.ToString()).Append('\n');
        builder.Append("ore=").Append(PlayerOre.ToString(culture)).Append('\n');
        builder.Append("systems:\n");
        foreach (var system in Systems)
        {
            builder.Append(system.Id).Append('|')
                .Append(system.Name).Append('|')
                .Append(system.X.ToString("G17", culture)).Append('|')
                .Append(system.Y.ToString("G17", culture)).Append('|')
                .Append(system.Owner).Append('|')
                .Append(system.OrePerSecond.ToString(culture)).Append('\n');
        }

        builder.Append("lanes:\n");
        foreach (var lane in Lanes)
        {
            builder.Append(lane.FromSystemId).Append('|')
                .Append(lane.ToSystemId).Append('|')
                .Append(lane.Length.ToString(culture)).Append('\n');
        }

        builder.Append("fleets:\n");
        foreach (var fleet in Fleets)
        {
            builder.Append(fleet.Id).Append('|')
                .Append(fleet.Owner).Append('|')
                .Append(fleet.ShipCount.ToString(culture)).Append('|')
                .Append(fleet.CurrentSystemId).Append('|')
                .Append(fleet.TargetSystemId ?? string.Empty).Append('|')
                .Append(fleet.TravelProgress.ToString("G17", culture)).Append('|')
                .Append(fleet.IsInTransit ? "1" : "0").Append('\n');
        }

        return builder.ToString();
    }
}
