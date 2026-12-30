# v0.1: Architecture, Dev/Build Loop, and Walking Skeleton — implementation spec

- **Repository:** `tzpca/spaceo`, base `main` = `999ede199ea43152c6c7eaaa0edb6597cbcc4524`
- **Suggested branch:** `feat/v01-walking-skeleton`
- **Requested by:** Project Spaceo (`project-spaceo`)
- **Intake Issue:** https://github.com/tzpca/spaceo/issues/1 (labelled `spec`)
- **Status:** ready for Code

## 1. Goal & Non-Goals

**Goal**

- Establish the `Spaceo.Sim` / `Spaceo.Client` architecture and the end-to-end
  develop, test, and native desktop build loop, proven with a minimal playable
  2D walking skeleton, per Issue #1 and `DESIGN.md` decisions D-001..D-003.

**Non-goals (deferred to v0.2+)**

- AI rivals, combat/engagements, supply-line networks, weapons, multiple ship
  classes, save/load, diplomacy/barter/tech acquisition, 3D `SubViewport`
  views, and polished art/audio.
- Multi-hop pathfinding or queued fleet orders, fleet splitting/merging UI,
  and rival-owned systems.

## 2. Behavior, Copy & Assets

**Sector (hardcoded, 7 star systems)**

| Id | Name | X | Y | Start owner | Ore/sec |
| --- | --- | --- | --- | --- | --- |
| `solara` | Solara | 180 | 400 | Player | 10 |
| `vega-gate` | Vega Gate | 420 | 180 | Neutral | 6 |
| `nadir-drift` | Nadir Drift | 420 | 640 | Neutral | 4 |
| `kestrel-hub` | Kestrel Hub | 540 | 400 | Neutral | 12 |
| `cinder-reach` | Cinder Reach | 760 | 680 | Neutral | 8 |
| `ochre-belt` | Ochre Belt | 800 | 420 | Neutral | 7 |
| `terminus` | Terminus | 780 | 160 | Neutral | 5 |

- Start state: Player Ore `60`; one Player fleet `fleet-1` with `1` ship
  stationed at `solara`; tick `0`; speed `Normal` (1x).
- Bidirectional lanes (planar, no crossings), with fixed integer lengths in map
  units (travel time at 1x = length / 120 s):

  | Lane | Length | 1x travel |
  | --- | --- | --- |
  | solara – vega-gate | 324 | 2.70 s |
  | solara – nadir-drift | 342 | 2.85 s |
  | solara – kestrel-hub | 360 | 3.00 s |
  | vega-gate – kestrel-hub | 252 | 2.10 s |
  | nadir-drift – cinder-reach | 342 | 2.85 s |
  | nadir-drift – kestrel-hub | 270 | 2.25 s |
  | kestrel-hub – ochre-belt | 258 | 2.15 s |
  | kestrel-hub – terminus | 342 | 2.85 s |
  | cinder-reach – ochre-belt | 264 | 2.20 s |
  | ochre-belt – terminus | 258 | 2.15 s |

**2D Sector Map**

- `Camera2D`: pan by dragging with the right or middle mouse button, or with
  `WASD` / arrow keys; zoom with the mouse wheel and the HUD `+` / `-`
  buttons. Clamp zoom to a sensible range (e.g. `0.5x`–`2.5x`).
- Draw lane lines between connected systems and a node for each system.
- Ownership is **never shown by color alone**: Player systems use a filled
  circle with a double border and the text badge `[PLAYER]`; Neutral systems
  use a hollow diamond with a single border and the text badge `[NEUTRAL]`.
  Each node also shows its system name and a ship-count badge (total Player
  ships stationed there; hidden when 0).
- Fleet markers (a chevron) are drawn at their system when stationed, and
  smoothly interpolated along the lane by `TravelProgress` while in transit.
  A selected fleet is highlighted with an outline ring.

**HUD (top bar)**

- `Ore: <n>` (Player stockpile), `Tick: <n>` and time `<m:ss>`
  (`tick / 20`), and buttons `Pause`, `1x`, `2x`, `+`, `-`. The active
  speed button is shown pressed/highlighted.
- `Space` toggles pause: pauses when running; when paused, resumes the speed
  that was active before pausing (default `1x`).
- A one-line status/message area shows the last command rejection text.

**System Inspector (side panel, opens when a system is clicked)**

- Shows `Name`, `Owner` (`Player` / `Neutral`), `Ore Rate: <n>/sec`, and
  stationed fleets (`<fleet id>: <n> ships`, or `None`).
- Button `Build Scout (50 Ore)`, enabled only when the system is
  Player-owned **and** Player Ore >= 50; disabled otherwise.
- Clicking a stationed Player fleet entry (or its marker) selects that fleet.

**Fleet command loop**

1. Select a Player fleet by clicking its marker, or by selecting a stationed
   Player fleet in the inspector of its system.
2. Click a system connected by a lane to the fleet's current system: the fleet
   is dispatched and travels along the lane in real time (subject to
   pause/speed).
3. On arrival at a Neutral system, it is claimed for the Player: owner badge
   and shape update immediately, and its ore rate starts adding to passive
   mining.
4. Clicking a non-adjacent system, or issuing an order to a fleet in transit,
   leaves state unchanged and shows the rejection message.

**Copy (exact strings)**

- Badges: `[PLAYER]`, `[NEUTRAL]`. Buttons: `Pause`, `1x`, `2x`, `+`,
  `-`, `Build Scout (50 Ore)`.
- Rejection messages: `Not enough ore.`, `System is not owned by you.`,
  `Target is not connected by a lane.`, `Fleet is in transit.`,
  `Fleet is already there.`

**Assets**

- No external art or audio in v0.1. Draw nodes, lanes, badges, and fleet
  markers with Godot primitives (`_Draw`, `Polygon2D`/`Line2D`) and the
  default engine font.

## 3. Technical Contract

**Files allowed to change**

| File | Change |
| --- | --- |
| `Spaceo.sln` | New root solution (.NET 8) containing the three projects |
| `src/Spaceo.Sim/Spaceo.Sim.csproj` | New `net8.0` class library, no Godot or third-party references |
| `src/Spaceo.Sim/*.cs` | Simulation models, sector factory, and `GameSimulation` |
| `tests/Spaceo.Sim.Tests/Spaceo.Sim.Tests.csproj` | New `net8.0` xUnit test project referencing `Spaceo.Sim` |
| `tests/Spaceo.Sim.Tests/*.cs` | Permanent unit tests for AC-1..AC-6 |
| `src/Spaceo.Client/project.godot` | New Godot 4.3 .NET project, `gl_compatibility` renderer |
| `src/Spaceo.Client/Spaceo.Client.csproj` | New `Godot.NET.Sdk/4.3.0`, `net8.0`, `ProjectReference` to `Spaceo.Sim` |
| `src/Spaceo.Client/**` (`Main.tscn`, `SectorMapController.cs`, `HudController.cs`, etc.) | Thin Godot scenes/scripts: rendering, input, HUD |
| `.github/workflows/ci.yml` | Add .NET 8 build and `dotnet test` steps |
| `.gitignore` | Ignore `bin/`, `obj/` (any depth) and `.godot/` |
| `README.md`, `AGENTS.md` | Install, build, run, and test commands; project layout |
| `tests/README.md` | Catalog permanent unit tests and desktop/manual checks |

**Files that must stay unchanged:** `DESIGN.md` (owned by `@Code Planner`),
this spec, and the `secret-and-pii-check` job in CI.

**Interfaces (`Spaceo.Sim`, namespace `Spaceo.Sim`)**

```csharp
public enum Faction { Neutral, Player }
public enum SimSpeed { Paused = 0, Normal = 1, Fast = 2 }

public sealed record StarSystem(string Id, string Name, double X, double Y,
                                Faction Owner, int OrePerSecond);
public sealed record Lane(string FromSystemId, string ToSystemId, int Length);
public sealed record Fleet(string Id, Faction Owner, int ShipCount,
                           string CurrentSystemId, string? TargetSystemId,
                           double TravelProgress, bool IsInTransit);

public enum SimEventType { ShipBuilt, FleetDispatched, FleetArrived, SystemClaimed }
public sealed record SimEvent(SimEventType Type, long Tick, string? SystemId,
                              string? FleetId);

public enum CommandError { None, UnknownSystem, UnknownFleet, NotOwned,
                           InsufficientOre, NotAdjacent, FleetInTransit,
                           SameSystem, InvalidSpeed }
public sealed record CommandResult(bool Success, CommandError ErrorCode, string Message);

public static class SectorMapFactory
{
    public static SectorDefinition CreateDefaultSector(); // 7 systems, 10 lanes, start state
}

public sealed class GameSimulation
{
    public GameSimulation(SectorDefinition sector);
    public const int TickRateHz = 20;
    public const double FixedDeltaSeconds = 0.05;
    public const int ShipCostOre = 50;
    public const double FleetSpeedUnitsPerSecond = 120.0;

    public void Step(double realDeltaSeconds);
    public void StepTicks(int ticks);
    public CommandResult SetSpeed(SimSpeed speed);
    public CommandResult BuildShip(string systemId);
    public CommandResult OrderFleetMove(string fleetId, string targetSystemId);
    public IReadOnlyList<SimEvent> DrainEvents();
    public SimulationSnapshot GetSnapshot(); // read-only view
}
```

- Equivalent shapes (classes vs records, extra read-only convenience members)
  are acceptable if names, constants, and semantics match. `Lane` is stored
  once per pair and is traversable in both directions.

**Simulation rules**

- **Clock:** `Step(realDeltaSeconds)` accumulates `realDeltaSeconds` (ignore
  values <= 0) and runs `floor(accumulated * TickRateHz * (int)Speed)` fixed
  ticks, keeping the remainder, so results do not depend on frame rate.
  `StepTicks(n)` advances exactly `n` ticks regardless of speed (test hook;
  `n <= 0` does nothing). Tick count is a `long`.
- **Ore:** Player Ore is an integer (`long`). Each Player-owned system keeps an
  integer mining accumulator; each tick it adds `OrePerSecond`, and while the
  accumulator is `>= TickRateHz` it subtracts `TickRateHz` and adds 1 to
  Player Ore. Neutral systems never add ore. No floating-point ore math.
- **BuildShip:** succeeds only if the system exists, is Player-owned, and
  Player Ore `>= 50`. It deducts `50`, adds one ship to a stationed Player
  fleet at that system (or creates a new fleet `fleet-<n>` with 1 ship if none
  is stationed there; ids increase deterministically), and emits `ShipBuilt`.
  Otherwise it returns a failure (`UnknownSystem`, `NotOwned`,
  `InsufficientOre`) and changes nothing.
- **OrderFleetMove:** succeeds only if the fleet exists, is Player-owned, is
  not in transit, the target exists, differs from the current system, and is
  connected by a lane. It sets the target, `TravelProgress = 0`,
  `IsInTransit = true`, and emits `FleetDispatched`. Failures
  (`UnknownFleet`, `UnknownSystem`, `SameSystem`, `FleetInTransit`,
  `NotAdjacent`) change nothing. One hop per order; no multi-hop routing.
- **Travel:** each tick an in-transit fleet advances `6` map units
  (`FleetSpeedUnitsPerSecond / TickRateHz`). `TravelProgress` =
  distance travelled / lane length, clamped to `0..1`. When distance travelled
  reaches the lane length, the fleet arrives: `CurrentSystemId = target`,
  `TargetSystemId = null`, `IsInTransit = false`, `TravelProgress = 0`, and
  it emits `FleetArrived`. All lane lengths are multiples of 6, so arrival
  lands on a tick boundary.
- **Claiming:** if the arrival system is Neutral, set `Owner = Player` and
  emit `SystemClaimed` (after `FleetArrived`). Its mining starts on the
  following tick. Arrival at a Player-owned system emits only `FleetArrived`.
  Fleets of the same owner may share a system; they stay separate fleets.
- **SetSpeed:** accepts `Paused`, `Normal`, `Fast`; any other value returns
  `InvalidSpeed` without change.
- **Events:** queued in emission order; `DrainEvents()` returns and clears
  the queue.
- **Determinism:** the same sequence of commands and `Step`/`StepTicks`
  calls from the default sector yields identical snapshots. `SimulationSnapshot`
  exposes tick, speed, Player Ore, systems, lanes, and fleets in ordinal id
  order, plus a canonical invariant-culture string form so tests can compare
  snapshots byte-for-byte.

**`Spaceo.Client`**

- `project.godot`: Godot 4.3, C#/.NET, main scene `Main.tscn`, renderer
  `gl_compatibility` (runs on software/headless Linux desktop GPUs).
- `Spaceo.Client.csproj`: `Godot.NET.Sdk/4.3.0`, `net8.0`, referencing
  `src/Spaceo.Sim/Spaceo.Sim.csproj`.
- Thin scenes/scripts: `Main.tscn`, `SectorMapController.cs`,
  `HudController.cs` (an inspector controller may be separate). `_Process`
  calls `Step(delta)`, then redraws from `GetSnapshot()` and
  `DrainEvents()`. Input only calls command methods; the client never mutates
  simulation state directly and contains no game rules.
- `Spaceo.Sim` must not reference `GodotSharp` or any Godot assembly.

**CI (`.github/workflows/ci.yml`)**

- In `build-and-test`, add `actions/setup-dotnet@v4` with
  `dotnet-version: '8.0.x'`, `dotnet build Spaceo.sln`, and
  `dotnet test tests/Spaceo.Sim.Tests/Spaceo.Sim.Tests.csproj --verbosity normal`.
  Keep the existing Node steps (they skip when no `package.json` exists) and
  the `secret-and-pii-check` job unchanged. CI does not install Godot.

**Documentation**

- `README.md` and `AGENTS.md`: exact commands to install the .NET 8 SDK and
  Godot 4.3 (.NET edition); `dotnet build Spaceo.sln`;
  `dotnet test tests/Spaceo.Sim.Tests/Spaceo.Sim.Tests.csproj`; build the
  client C# (`dotnet build src/Spaceo.Client/Spaceo.Client.csproj`); import
  assets (`godot --headless --path src/Spaceo.Client --import` or the
  editor's build); run (`godot --path src/Spaceo.Client`); and the project
  layout. Use the actual binary name available on the shared computer (e.g.
  `godot` or `godot4`) and say which one.
- `tests/README.md`: list every permanent unit test file with what it
  verifies, and list the Godot desktop smoke and Owner checks as manual/desktop.

**Dependencies**

- .NET 8 SDK, Godot 4.3 .NET edition (`Godot.NET.Sdk/4.3.0`), xUnit and
  `Microsoft.NET.Test.Sdk` (and the standard xUnit runner). All open source;
  no other third-party packages.

**Compatibility**

- Linux desktop (shared computer and Owner's desktop); simulation library is
  platform-neutral `net8.0`.

## 4. Acceptance Criteria

- **AC-1 `[unit]`:** Solution and zero-Godot boundary: `Spaceo.Sim` builds on
  `net8.0` and its project and compiled assembly reference no `Godot`
  assembly. `SectorMapFactory.CreateDefaultSector()` returns 7 connected star
  systems (1 Player: `solara`, starting ore 60, one 1-ship Player fleet; 6
  Neutral with positive ore rates) joined by the bidirectional lanes above.
- **AC-2 `[unit]`:** Fixed-step clock and time controls: while `Paused`,
  `Step` advances 0 ticks; at `1x`, 1.0 s of `Step` time advances 20 ticks;
  at `2x`, 40 ticks; results are independent of how the second is split into
  frames. Identical command sequences produce byte-identical canonical
  snapshots.
- **AC-3 `[unit]`:** Passive ore mining: Player-owned systems add exactly
  their integer ore rate per simulated second (e.g. `solara` adds 10 ore after
  20 ticks); Neutral systems add nothing to Player Ore.
- **AC-4 `[unit]`:** Ship production: `BuildShip` at an owned system with
  enough ore deducts 50 ore and adds one Player ship there, emitting
  `ShipBuilt`. Neutral/unknown systems or ore < 50 return a failure and leave
  the snapshot unchanged.
- **AC-5 `[unit]`:** Fleet movement: `OrderFleetMove` accepts only an
  adjacent, lane-connected target for a stationed Player fleet; disconnected,
  same-system, unknown, or in-transit orders fail without changing state. An
  accepted order advances `TravelProgress` from 0 toward 1 deterministically
  over ticks and completes arrival (`FleetArrived`) after
  `length / 6` ticks.
- **AC-6 `[unit]`:** Neutral claiming: a Player fleet arriving at a Neutral
  system sets its `Owner` to `Player`, emits `SystemClaimed`, and that
  system's ore rate is included in passive mining from subsequent ticks.
- **AC-7 `[ci]`:** CI and permanent test catalog: `.github/workflows/ci.yml`
  builds `Spaceo.sln` and runs `dotnet test` for `Spaceo.Sim.Tests` green on
  Linux without Godot; `tests/README.md` catalogs all permanent unit tests
  and the desktop/manual checks.
- **AC-8 `[e2e]`:** Godot 4.3 (.NET) desktop build and smoke:
  `src/Spaceo.Client` compiles with .NET 8 + Godot 4.3 (.NET) and launches on
  the Linux desktop (or headless/software rendering) with no script errors,
  showing the `Spaceo.Sim` sector: 7 systems, lanes, non-color ownership
  badges, pan/zoom, Pause/1x/2x, system inspector, Build Scout, and
  click-to-move fleet with neutral-system claim. Verified by `@Build` and
  `@Test` on the shared computer (not in GitHub Actions, per D-003), and
  recorded in `tests/README.md`.
- **AC-9 `[manual-only: requires Owner's native desktop display/input]`:**
  Interactive pan/zoom feel, visual readability, and a playable
  walking-skeleton spot check on the Owner's desktop.
- **AC-10 `[ci]`:** Privacy, licensing, and commit hygiene: 100% open-source
  tools only, `tzpca` noreply commit identity, and zero PII/secrets
  (`secret-and-pii-check` green).

## 5. Guardrails & Release Gate

- **Guardrails:** Follow `DESIGN.md` (including D-001..D-003): 100%
  open-source toolchain, `Spaceo.Sim` strictly free of Godot, all state
  changes through commands, integer ore, non-color-only ownership cues, no
  personal information or secrets, `tzpca` noreply commit identity.
- **Tests:** unit tests by `@Code` (AC-1..AC-6, committed permanently); native
  Godot build by `@Build`; independent functional/desktop QA by `@Test`
  (AC-8); CI must pass.
- **Release gate:** CI green (`dotnet test` + `secret-and-pii-check`),
  `@Build` native Godot 4.3 (.NET) build verified, `@Test` independent QA
  `QA_PASSED`, `@Code Planner` review, `tests/README.md` updated, and
  `README.md` and `AGENTS.md` updated with exact commands. On merge, delete
  `specs/001-v01-walking-skeleton.md` and close Issue #1.
- **Approval:** none beyond the merge gate.
- **Retry cap:** 3 fix cycles, then escalate to `@Code Planner`.
