namespace Spaceo.Sim;

public sealed class GameSimulation
{
    public const int TickRateHz = 20;
    public const double FixedDeltaSeconds = 0.05;
    public const int ShipCostOre = 50;
    public const double FleetSpeedUnitsPerSecond = 120.0;
    public const int FleetUnitsPerTick = 6;

    private readonly Dictionary<string, SystemState> _systems;
    private readonly List<Lane> _lanes;
    private readonly Dictionary<string, FleetState> _fleets;
    private readonly List<SimEvent> _events = new();
    private readonly Dictionary<(string A, string B), Lane> _laneLookup;

    private long _tick;
    private SimSpeed _speed;
    private long _playerOre;
    private int _nextFleetNumber;
    private double _accumulatedTicks;

    public GameSimulation(SectorDefinition sector)
    {
        ArgumentNullException.ThrowIfNull(sector);

        _systems = new Dictionary<string, SystemState>(StringComparer.Ordinal);
        foreach (var system in sector.Systems)
        {
            _systems[system.Id] = new SystemState(system);
        }

        _lanes = sector.Lanes
            .Select(lane => SectorMapFactory.CanonicalLane(lane.FromSystemId, lane.ToSystemId, lane.Length))
            .OrderBy(lane => lane.FromSystemId, StringComparer.Ordinal)
            .ThenBy(lane => lane.ToSystemId, StringComparer.Ordinal)
            .ToList();

        _laneLookup = new Dictionary<(string A, string B), Lane>();
        foreach (var lane in _lanes)
        {
            _laneLookup[(lane.FromSystemId, lane.ToSystemId)] = lane;
        }

        _fleets = new Dictionary<string, FleetState>(StringComparer.Ordinal);
        var maxFleetNumber = 0;
        foreach (var fleet in sector.StartingFleets)
        {
            _fleets[fleet.Id] = new FleetState(fleet);
            if (TryParseFleetNumber(fleet.Id, out var number) && number > maxFleetNumber)
            {
                maxFleetNumber = number;
            }
        }

        foreach (var fleet in _fleets.Values)
        {
            if (fleet.IsInTransit && fleet.TargetSystemId is not null &&
                TryGetLane(fleet.CurrentSystemId, fleet.TargetSystemId, out var lane))
            {
                fleet.LaneLength = lane.Length;
            }
        }

        _nextFleetNumber = maxFleetNumber + 1;
        _tick = sector.StartingTick;
        _speed = sector.StartingSpeed;
        _playerOre = sector.StartingOre;
    }

    public void Step(double realDeltaSeconds)
    {
        if (realDeltaSeconds <= 0)
        {
            return;
        }

        var speed = (int)_speed;
        if (speed <= 0)
        {
            return;
        }

        _accumulatedTicks += realDeltaSeconds * TickRateHz * speed;
        var ticks = (int)Math.Floor(_accumulatedTicks + 1e-9);
        if (ticks <= 0)
        {
            return;
        }

        _accumulatedTicks -= ticks;
        AdvanceTicks(ticks);
    }

    public void StepTicks(int ticks)
    {
        if (ticks <= 0)
        {
            return;
        }

        AdvanceTicks(ticks);
    }

    public CommandResult SetSpeed(SimSpeed speed)
    {
        if (speed is not (SimSpeed.Paused or SimSpeed.Normal or SimSpeed.Fast))
        {
            return CommandResult.Fail(CommandError.InvalidSpeed, CommandMessages.InvalidSpeed);
        }

        _speed = speed;
        return CommandResult.Ok();
    }

    public CommandResult BuildShip(string systemId)
    {
        if (!_systems.TryGetValue(systemId, out var system))
        {
            return CommandResult.Fail(CommandError.UnknownSystem, CommandMessages.UnknownSystem);
        }

        if (system.Owner != Faction.Player)
        {
            return CommandResult.Fail(CommandError.NotOwned, CommandMessages.SystemNotOwned);
        }

        if (_playerOre < ShipCostOre)
        {
            return CommandResult.Fail(CommandError.InsufficientOre, CommandMessages.NotEnoughOre);
        }

        _playerOre -= ShipCostOre;

        var stationed = StationedPlayerFleetsAt(systemId).FirstOrDefault();
        if (stationed is not null)
        {
            stationed.ShipCount += 1;
        }
        else
        {
            var fleetId = $"fleet-{_nextFleetNumber}";
            _nextFleetNumber += 1;
            _fleets[fleetId] = new FleetState(
                fleetId,
                Faction.Player,
                1,
                systemId,
                targetSystemId: null,
                distanceTravelled: 0,
                laneLength: 0,
                isInTransit: false);
        }

        _events.Add(new SimEvent(SimEventType.ShipBuilt, _tick, systemId, stationed?.Id ?? $"fleet-{_nextFleetNumber - 1}"));
        return CommandResult.Ok();
    }

    public CommandResult OrderFleetMove(string fleetId, string targetSystemId)
    {
        if (!_fleets.TryGetValue(fleetId, out var fleet))
        {
            return CommandResult.Fail(CommandError.UnknownFleet, CommandMessages.UnknownFleet);
        }

        if (fleet.Owner != Faction.Player)
        {
            return CommandResult.Fail(CommandError.NotOwned, CommandMessages.SystemNotOwned);
        }

        if (!_systems.ContainsKey(targetSystemId))
        {
            return CommandResult.Fail(CommandError.UnknownSystem, CommandMessages.UnknownSystem);
        }

        if (fleet.IsInTransit)
        {
            return CommandResult.Fail(CommandError.FleetInTransit, CommandMessages.FleetInTransit);
        }

        if (string.Equals(fleet.CurrentSystemId, targetSystemId, StringComparison.Ordinal))
        {
            return CommandResult.Fail(CommandError.SameSystem, CommandMessages.FleetAlreadyThere);
        }

        if (!TryGetLane(fleet.CurrentSystemId, targetSystemId, out var lane))
        {
            return CommandResult.Fail(CommandError.NotAdjacent, CommandMessages.TargetNotConnected);
        }

        fleet.TargetSystemId = targetSystemId;
        fleet.DistanceTravelled = 0;
        fleet.LaneLength = lane.Length;
        fleet.IsInTransit = true;
        _events.Add(new SimEvent(SimEventType.FleetDispatched, _tick, targetSystemId, fleet.Id));
        return CommandResult.Ok();
    }

    public IReadOnlyList<SimEvent> DrainEvents()
    {
        var drained = _events.ToArray();
        _events.Clear();
        return drained;
    }

    public SimulationSnapshot GetSnapshot()
    {
        var systems = _systems.Values
            .OrderBy(system => system.Id, StringComparer.Ordinal)
            .Select(system => system.ToRecord())
            .ToArray();

        var fleets = _fleets.Values
            .OrderBy(fleet => fleet.Id, StringComparer.Ordinal)
            .Select(fleet => fleet.ToRecord())
            .ToArray();

        return new SimulationSnapshot(_tick, _speed, _playerOre, systems, _lanes.ToArray(), fleets);
    }

    private void AdvanceTicks(int ticks)
    {
        for (var i = 0; i < ticks; i++)
        {
            AdvanceOneTick();
        }
    }

    private void AdvanceOneTick()
    {
        _tick += 1;
        MineOre();
        MoveFleets();
    }

    private void MineOre()
    {
        foreach (var system in _systems.Values.OrderBy(s => s.Id, StringComparer.Ordinal))
        {
            if (system.Owner != Faction.Player)
            {
                continue;
            }

            system.MiningAccumulator += system.OrePerSecond;
            while (system.MiningAccumulator >= TickRateHz)
            {
                system.MiningAccumulator -= TickRateHz;
                _playerOre += 1;
            }
        }
    }

    private void MoveFleets()
    {
        foreach (var fleet in _fleets.Values.OrderBy(f => f.Id, StringComparer.Ordinal))
        {
            if (!fleet.IsInTransit || fleet.TargetSystemId is null)
            {
                continue;
            }

            fleet.DistanceTravelled += FleetUnitsPerTick;
            if (fleet.DistanceTravelled < fleet.LaneLength)
            {
                continue;
            }

            var arrivedSystemId = fleet.TargetSystemId;
            fleet.CurrentSystemId = arrivedSystemId;
            fleet.TargetSystemId = null;
            fleet.IsInTransit = false;
            fleet.DistanceTravelled = 0;
            fleet.LaneLength = 0;
            _events.Add(new SimEvent(SimEventType.FleetArrived, _tick, arrivedSystemId, fleet.Id));

            var system = _systems[arrivedSystemId];
            if (system.Owner == Faction.Neutral)
            {
                system.Owner = Faction.Player;
                system.MiningAccumulator = 0;
                _events.Add(new SimEvent(SimEventType.SystemClaimed, _tick, arrivedSystemId, fleet.Id));
            }
        }
    }

    private IEnumerable<FleetState> StationedPlayerFleetsAt(string systemId)
    {
        return _fleets.Values
            .Where(fleet =>
                fleet.Owner == Faction.Player &&
                !fleet.IsInTransit &&
                string.Equals(fleet.CurrentSystemId, systemId, StringComparison.Ordinal))
            .OrderBy(fleet => fleet.Id, StringComparer.Ordinal);
    }

    private bool TryGetLane(string fromId, string toId, out Lane lane)
    {
        var key = string.CompareOrdinal(fromId, toId) <= 0 ? (fromId, toId) : (toId, fromId);
        return _laneLookup.TryGetValue(key, out lane!);
    }

    private static bool TryParseFleetNumber(string fleetId, out int number)
    {
        number = 0;
        const string prefix = "fleet-";
        if (!fleetId.StartsWith(prefix, StringComparison.Ordinal))
        {
            return false;
        }

        return int.TryParse(fleetId.AsSpan(prefix.Length), out number);
    }

    private sealed class SystemState
    {
        public SystemState(StarSystem system)
        {
            Id = system.Id;
            Name = system.Name;
            X = system.X;
            Y = system.Y;
            Owner = system.Owner;
            OrePerSecond = system.OrePerSecond;
        }

        public string Id { get; }
        public string Name { get; }
        public double X { get; }
        public double Y { get; }
        public Faction Owner { get; set; }
        public int OrePerSecond { get; }
        public int MiningAccumulator { get; set; }

        public StarSystem ToRecord() => new(Id, Name, X, Y, Owner, OrePerSecond);
    }

    private sealed class FleetState
    {
        public FleetState(Fleet fleet)
        {
            Id = fleet.Id;
            Owner = fleet.Owner;
            ShipCount = fleet.ShipCount;
            CurrentSystemId = fleet.CurrentSystemId;
            TargetSystemId = fleet.TargetSystemId;
            IsInTransit = fleet.IsInTransit;
            DistanceTravelled = 0;
            LaneLength = 0;
        }

        public FleetState(
            string id,
            Faction owner,
            int shipCount,
            string currentSystemId,
            string? targetSystemId,
            int distanceTravelled,
            int laneLength,
            bool isInTransit)
        {
            Id = id;
            Owner = owner;
            ShipCount = shipCount;
            CurrentSystemId = currentSystemId;
            TargetSystemId = targetSystemId;
            DistanceTravelled = distanceTravelled;
            LaneLength = laneLength;
            IsInTransit = isInTransit;
        }

        public string Id { get; }
        public Faction Owner { get; }
        public int ShipCount { get; set; }
        public string CurrentSystemId { get; set; }
        public string? TargetSystemId { get; set; }
        public int DistanceTravelled { get; set; }
        public int LaneLength { get; set; }
        public bool IsInTransit { get; set; }

        public Fleet ToRecord()
        {
            var progress = 0.0;
            if (IsInTransit && LaneLength > 0)
            {
                progress = Math.Clamp(DistanceTravelled / (double)LaneLength, 0, 1);
            }

            return new Fleet(Id, Owner, ShipCount, CurrentSystemId, TargetSystemId, progress, IsInTransit);
        }
    }
}
