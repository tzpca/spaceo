namespace Spaceo.Sim;

public static class SectorMapFactory
{
    public static SectorDefinition CreateDefaultSector()
    {
        var systems = new[]
        {
            new StarSystem("solara", "Solara", 180, 400, Faction.Player, 10),
            new StarSystem("vega-gate", "Vega Gate", 420, 180, Faction.Neutral, 6),
            new StarSystem("nadir-drift", "Nadir Drift", 420, 640, Faction.Neutral, 4),
            new StarSystem("kestrel-hub", "Kestrel Hub", 540, 400, Faction.Neutral, 12),
            new StarSystem("cinder-reach", "Cinder Reach", 760, 680, Faction.Neutral, 8),
            new StarSystem("ochre-belt", "Ochre Belt", 800, 420, Faction.Neutral, 7),
            new StarSystem("terminus", "Terminus", 780, 160, Faction.Neutral, 5)
        };

        var lanes = new[]
        {
            CanonicalLane("solara", "vega-gate", 324),
            CanonicalLane("solara", "nadir-drift", 342),
            CanonicalLane("solara", "kestrel-hub", 360),
            CanonicalLane("vega-gate", "kestrel-hub", 252),
            CanonicalLane("nadir-drift", "cinder-reach", 342),
            CanonicalLane("nadir-drift", "kestrel-hub", 270),
            CanonicalLane("kestrel-hub", "ochre-belt", 258),
            CanonicalLane("kestrel-hub", "terminus", 342),
            CanonicalLane("cinder-reach", "ochre-belt", 264),
            CanonicalLane("ochre-belt", "terminus", 258)
        };

        var fleets = new[]
        {
            new Fleet("fleet-1", Faction.Player, 1, "solara", null, 0, false)
        };

        return new SectorDefinition(systems, lanes, startingOre: 60, fleets);
    }

    internal static Lane CanonicalLane(string a, string b, int length)
    {
        return string.CompareOrdinal(a, b) <= 0
            ? new Lane(a, b, length)
            : new Lane(b, a, length);
    }
}
