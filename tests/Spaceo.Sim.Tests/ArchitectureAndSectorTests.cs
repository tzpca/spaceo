using Spaceo.Sim;
using Xunit;

namespace Spaceo.Sim.Tests;

public class ArchitectureAndSectorTests
{
    [Fact]
    public void SpaceoSim_TargetsNet80_AndReferencesNoGodotAssembly()
    {
        var assembly = typeof(GameSimulation).Assembly;
        Assert.Equal("Spaceo.Sim", assembly.GetName().Name);

        var referenced = assembly.GetReferencedAssemblies();
        Assert.DoesNotContain(
            referenced,
            name => name.Name is not null &&
                    name.Name.Contains("Godot", StringComparison.OrdinalIgnoreCase));

        var projectPath = FindRepoFile("src", "Spaceo.Sim", "Spaceo.Sim.csproj");
        var projectText = File.ReadAllText(projectPath);
        Assert.Contains("<TargetFramework>net8.0</TargetFramework>", projectText);
        Assert.DoesNotContain("Godot", projectText, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("PackageReference", projectText, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CreateDefaultSector_HasSevenSystems_StartState_AndBidirectionalLanes()
    {
        var sector = SectorMapFactory.CreateDefaultSector();
        Assert.Equal(7, sector.Systems.Count);
        Assert.Equal(10, sector.Lanes.Count);
        Assert.Equal(60, sector.StartingOre);
        Assert.Equal(0, sector.StartingTick);
        Assert.Equal(SimSpeed.Normal, sector.StartingSpeed);

        var byId = sector.Systems.ToDictionary(s => s.Id, StringComparer.Ordinal);
        Assert.Equal(Faction.Player, byId["solara"].Owner);
        Assert.Equal("Solara", byId["solara"].Name);
        Assert.Equal(180, byId["solara"].X);
        Assert.Equal(400, byId["solara"].Y);
        Assert.Equal(10, byId["solara"].OrePerSecond);

        foreach (var id in new[] { "vega-gate", "nadir-drift", "kestrel-hub", "cinder-reach", "ochre-belt", "terminus" })
        {
            Assert.Equal(Faction.Neutral, byId[id].Owner);
            Assert.True(byId[id].OrePerSecond > 0);
        }

        Assert.Single(sector.StartingFleets);
        var fleet = sector.StartingFleets[0];
        Assert.Equal("fleet-1", fleet.Id);
        Assert.Equal(Faction.Player, fleet.Owner);
        Assert.Equal(1, fleet.ShipCount);
        Assert.Equal("solara", fleet.CurrentSystemId);
        Assert.False(fleet.IsInTransit);

        var expectedLanes = new Dictionary<(string, string), int>
        {
            [Ordered("solara", "vega-gate")] = 324,
            [Ordered("solara", "nadir-drift")] = 342,
            [Ordered("solara", "kestrel-hub")] = 360,
            [Ordered("vega-gate", "kestrel-hub")] = 252,
            [Ordered("nadir-drift", "cinder-reach")] = 342,
            [Ordered("nadir-drift", "kestrel-hub")] = 270,
            [Ordered("kestrel-hub", "ochre-belt")] = 258,
            [Ordered("kestrel-hub", "terminus")] = 342,
            [Ordered("cinder-reach", "ochre-belt")] = 264,
            [Ordered("ochre-belt", "terminus")] = 258
        };

        foreach (var lane in sector.Lanes)
        {
            var key = Ordered(lane.FromSystemId, lane.ToSystemId);
            Assert.True(expectedLanes.ContainsKey(key), $"Unexpected lane {lane.FromSystemId}-{lane.ToSystemId}");
            Assert.Equal(expectedLanes[key], lane.Length);
            Assert.Equal(0, lane.Length % 6);
        }

        Assert.True(IsConnected(sector));

        foreach (var lane in sector.Lanes)
        {
            AssertMoveAccepted(lane.FromSystemId, lane.ToSystemId);
            AssertMoveAccepted(lane.ToSystemId, lane.FromSystemId);
        }

        var snapshot = new GameSimulation(sector).GetSnapshot();
        Assert.Equal(
            snapshot.Systems.Select(s => s.Id).OrderBy(id => id, StringComparer.Ordinal),
            snapshot.Systems.Select(s => s.Id));
        Assert.Equal(
            snapshot.Fleets.Select(f => f.Id).OrderBy(id => id, StringComparer.Ordinal),
            snapshot.Fleets.Select(f => f.Id));
    }

    private static void AssertMoveAccepted(string from, string to)
    {
        var sector = SectorMapFactory.CreateDefaultSector();
        var fleets = new[]
        {
            new Fleet("fleet-1", Faction.Player, 1, from, null, 0, false)
        };
        var systems = sector.Systems
            .Select(s => s.Id == from ? s with { Owner = Faction.Player } : s)
            .ToArray();
        var custom = new SectorDefinition(systems, sector.Lanes, 60, fleets);
        var sim = new GameSimulation(custom);
        var result = sim.OrderFleetMove("fleet-1", to);
        Assert.True(result.Success, $"{from} -> {to} should be accepted: {result.Message}");
    }

    private static bool IsConnected(SectorDefinition sector)
    {
        var adjacency = sector.Systems.ToDictionary(s => s.Id, _ => new List<string>(), StringComparer.Ordinal);
        foreach (var lane in sector.Lanes)
        {
            adjacency[lane.FromSystemId].Add(lane.ToSystemId);
            adjacency[lane.ToSystemId].Add(lane.FromSystemId);
        }

        var seen = new HashSet<string>(StringComparer.Ordinal);
        var queue = new Queue<string>();
        queue.Enqueue(sector.Systems[0].Id);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (!seen.Add(current))
            {
                continue;
            }

            foreach (var next in adjacency[current])
            {
                queue.Enqueue(next);
            }
        }

        return seen.Count == sector.Systems.Count;
    }

    private static (string, string) Ordered(string a, string b) =>
        string.CompareOrdinal(a, b) <= 0 ? (a, b) : (b, a);

    internal static string FindRepoFile(params string[] relativeParts)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var candidate = Path.Combine(new[] { dir.FullName }.Concat(relativeParts).ToArray());
            if (File.Exists(candidate))
            {
                return candidate;
            }

            dir = dir.Parent;
        }

        throw new FileNotFoundException(string.Join("/", relativeParts));
    }
}
