# Test Catalog

Plain-English inventory of every permanent automated test that runs in GitHub
Actions CI for this repository.

## Permanent automated tests

| Test file | Type | What it verifies (plain English) | Owner |
| --- | --- | --- | --- |
| `.github/workflows/ci.yml` | CI | Tracked files contain no detected secrets or personal information | `@Code` |
| `.github/workflows/ci.yml` | CI | Commit authors and committers use GitHub noreply email addresses | `@Code` |
| `.github/workflows/ci.yml` | CI | `dotnet build Spaceo.sln` and `dotnet test` for `Spaceo.Sim.Tests` succeed on Linux without Godot | `@Code` |
| `tests/Spaceo.Sim.Tests/ArchitectureAndSectorTests.cs` | unit | `Spaceo.Sim` is `net8.0` with no Godot assembly or package reference; the default sector has 7 connected systems, start ore 60, one Player fleet at Solara, and the 10 bidirectional lanes | `@Code` |
| `tests/Spaceo.Sim.Tests/ClockAndDeterminismTests.cs` | unit | Pause advances 0 ticks; 1x and 2x convert one second of `Step` time into 20 and 40 ticks; frame splitting does not change the result; identical command sequences produce byte-identical canonical snapshots | `@Code` |
| `tests/Spaceo.Sim.Tests/MiningTests.cs` | unit | Player-owned Solara adds exactly 10 ore after 20 ticks; Neutral systems add nothing to Player Ore | `@Code` |
| `tests/Spaceo.Sim.Tests/BuildShipTests.cs` | unit | `BuildShip` deducts 50 ore, adds a Player ship, and emits `ShipBuilt`; Neutral, unknown, and insufficient-ore attempts fail and leave the snapshot unchanged | `@Code` |
| `tests/Spaceo.Sim.Tests/FleetMovementTests.cs` | unit | Fleet orders succeed only for adjacent stationed Player fleets; invalid orders fail without state change; travel progress advances and arrival occurs after `length / 6` ticks | `@Code` |
| `tests/Spaceo.Sim.Tests/ClaimingTests.cs` | unit | Arrival at a Neutral system claims it, emits `SystemClaimed` after `FleetArrived`, and includes that system's ore rate in mining from subsequent ticks | `@Code` |

## Manual-only or intentionally not automated

- Godot 4.3 (.NET) desktop build and smoke (`@Build` / `@Test`, AC-8): compile `src/Spaceo.Client`, import, and launch on Linux desktop or headless/software rendering with no script errors. Confirm 7 systems, lanes, non-color ownership badges (`[PLAYER]` filled double-border circle vs `[NEUTRAL]` hollow diamond), pan/zoom, Pause/1x/2x, system inspector, `Build Scout (50 Ore)`, click-to-move fleets, and Neutral claim on arrival. Not run in GitHub Actions (D-003).
- Owner desktop check (AC-9): interactive pan/zoom feel, visual readability, and a playable walking-skeleton spot check on the Owner's native display.
- Manual playtesting of control feel, balance, audio, and visual polish.

## How to run

- Unit tests: `dotnet test tests/Spaceo.Sim.Tests/Spaceo.Sim.Tests.csproj`
- Solution build: `dotnet build Spaceo.sln`
- Godot import: `godot --headless --path src/Spaceo.Client --import`
- Godot desktop run: `godot --path src/Spaceo.Client`
- End-to-end tests: no automated e2e suite in v0.1; use the Godot desktop smoke checks above
- CI workflow: `.github/workflows/ci.yml`
