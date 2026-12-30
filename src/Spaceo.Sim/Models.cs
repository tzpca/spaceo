namespace Spaceo.Sim;

public enum Faction
{
    Neutral,
    Player
}

public enum SimSpeed
{
    Paused = 0,
    Normal = 1,
    Fast = 2
}

public sealed record StarSystem(
    string Id,
    string Name,
    double X,
    double Y,
    Faction Owner,
    int OrePerSecond);

public sealed record Lane(string FromSystemId, string ToSystemId, int Length);

public sealed record Fleet(
    string Id,
    Faction Owner,
    int ShipCount,
    string CurrentSystemId,
    string? TargetSystemId,
    double TravelProgress,
    bool IsInTransit);

public enum SimEventType
{
    ShipBuilt,
    FleetDispatched,
    FleetArrived,
    SystemClaimed
}

public sealed record SimEvent(
    SimEventType Type,
    long Tick,
    string? SystemId,
    string? FleetId);

public enum CommandError
{
    None,
    UnknownSystem,
    UnknownFleet,
    NotOwned,
    InsufficientOre,
    NotAdjacent,
    FleetInTransit,
    SameSystem,
    InvalidSpeed
}

public sealed record CommandResult(bool Success, CommandError ErrorCode, string Message)
{
    public static CommandResult Ok() => new(true, CommandError.None, string.Empty);

    public static CommandResult Fail(CommandError error, string message) =>
        new(false, error, message);
}

public static class CommandMessages
{
    public const string NotEnoughOre = "Not enough ore.";
    public const string SystemNotOwned = "System is not owned by you.";
    public const string TargetNotConnected = "Target is not connected by a lane.";
    public const string FleetInTransit = "Fleet is in transit.";
    public const string FleetAlreadyThere = "Fleet is already there.";
    public const string UnknownSystem = "Unknown system.";
    public const string UnknownFleet = "Unknown fleet.";
    public const string InvalidSpeed = "Invalid speed.";
}
