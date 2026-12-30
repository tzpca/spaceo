# Project Spaceo — Design

**Code and permanent tests are the sole source of truth for what the project
does.** This document records compact design guardrails for Project Spaceo, a
single-player space fleet and territorial conquest simulator game, and is owned
by `@Code Planner`. Update it in place only when architecture, constraints, or
hard-to-reverse decisions change.

## Design principles

- Favor clear, responsive controls and readable tactical information over
  physical realism when the two conflict.
- Keep simulation rules independent of frame rate and reproducible for testing,
  including wherever randomness is involved.
- Prefer incremental, playable prototypes over building a large engine up front.
- Present important tactical information clearly and never through color alone.

## Goals & Non-goals

**Goals**

- Build a purely single-player native desktop space fleet and territorial
  conquest simulator. Its long-term pillars are territorial conquest (attacking
  and defending systems), resource gathering (ore), production (ships and
  weapons), fleet command, supply-line management, and acquiring technology from
  rival factions through conquest or barter.

**Non-goals**

- Full physical simulation of orbital mechanics or a specific real spacecraft.
- Online multiplayer, player accounts, and cloud services.

## Architecture & Module Boundaries

Built with **Godot 4 + C# (.NET)**, using .NET 8.

- **`Spaceo.Sim`:** Pure headless C# class library with zero Godot
  dependencies. Owns game rules and state, runs a deterministic fixed-step
  real-time tick loop with pause and speed controls, and has fast `dotnet test`
  unit tests in CI that run without launching Godot.
- **`Spaceo.Client`:** Godot 4 C# native desktop client, depending on
  `Spaceo.Sim`. Mostly a 2D tactical starmap and HUD, with embedded 3D
  `SubViewport` hooks for future 3D map views and combat monitoring.

Input produces commands for the simulation; presentation reads simulation state
and changes it only through those commands. Keep tunable game data separate from
simulation logic, and put any saved game state behind a separate persistence
boundary.

## Hard Constraints & Invariants

- **Open source only:** Use a 100% open-source toolchain and dependencies. No
  freemium, proprietary engines, or paid tiers.
- **Platform and play:** Purely single-player and native desktop. Real-time
  gameplay with pause and speed controls.
- **Separation:** `Spaceo.Sim` must remain strictly independent of
  `Spaceo.Client` and Godot, and headlessly testable.
- **Accessibility:** Aim for keyboard-operable menus, configurable or clearly
  documented controls, sufficient contrast, and redundant cues for important
  events. Offer a way to reduce flashing effects and intense motion, and allow
  audio to be muted.
- **Performance:** Keep the game responsive, including during later combat.
  Define target hardware and measurable frame-rate goals with the first
  implementation.
- **Privacy and security:** No personal information or secrets in the
  repository, logs, built game, or tests. Do not collect player data or send it
  to third-party services without the Owner's approval. Validate data loaded
  from saved games and external files.
- **Assets:** When needed later, use only FOSS/CC0 assets and OFL fonts: SVG
  vector art (Inkscape, Krita), low-poly `.glb`/`.gltf` models (Blender), and
  CC0 audio (Audacity, LMMS). Track sources and licenses in
  `assets/CREDITS.md`.
- **Dependencies:** Keep third-party dependencies limited.
- **Release:** GitHub Pages remains disabled unless the Owner approves enabling it.

## Testing & CI

- Unit tests: `dotnet test` for the headless `Spaceo.Sim` (added in v0.1)
- E2E tests: `tests/e2e/` — define the command with the first implementation
- Test catalog: `tests/README.md`
- CI: `.github/workflows/ci.yml`

## Active Decisions

- **AD-1 (2026-12-30, active):** Godot 4 + C# (.NET) for a purely single-player
  native desktop game, split into headless `Spaceo.Sim` and `Spaceo.Client`.
  Alternatives considered: browser-based TypeScript, Godot with GDScript, and
  Rust with Bevy.

- **D-001 (2026-12-30, active) — Solution & project split:** Root `Spaceo.sln`
  (.NET 8) with `src/Spaceo.Sim/Spaceo.Sim.csproj` (`net8.0`, zero Godot or
  external dependencies), `tests/Spaceo.Sim.Tests/Spaceo.Sim.Tests.csproj`
  (`net8.0`, xUnit, runs via `dotnet test` in CI without Godot), and
  `src/Spaceo.Client/Spaceo.Client.csproj` (`Godot.NET.Sdk/4.3.0`, `net8.0`,
  referencing `Spaceo.Sim`, with `project.godot` in `src/Spaceo.Client/`).
  Rejected: Godot-coupled simulation scripts (breaks headless `dotnet test`
  CI); Unity/Unreal (proprietary/freemium).
- **D-002 (2026-12-30, active) — Deterministic fixed-step simulation & command
  boundary:** `Spaceo.Sim` runs an integer-tick fixed-step clock
  (`TickRateHz = 20`, `FixedDeltaSeconds = 0.05`; speeds `Paused = 0`,
  `Normal = 1`, `Fast = 2`) with integer ore amounts (`int`/`long`, no
  floating-point ore drift). All mutations go through explicit command methods
  (`BuildShip`, `OrderFleetMove`, `SetSpeed`) returning typed result values
  and emitting domain events (`ShipBuilt`, `FleetArrived`, `SystemClaimed`).
  `Spaceo.Client` is strictly a rendering/input shell consuming `Spaceo.Sim`
  snapshots and events.
- **D-003 (2026-12-30, active) — CI & native desktop build loop:** GitHub
  Actions CI runs .NET 8 (`actions/setup-dotnet@v4`) build +
  `dotnet test tests/Spaceo.Sim.Tests/Spaceo.Sim.Tests.csproj` +
  `secret-and-pii-check` on every PR and push to `main`. Native Godot 4.3
  (.NET) desktop compilation and launch smoke tests run locally via `@Build` /
  `@Test` on the shared computer (and the Owner's desktop) using documented
  commands in `README.md`.

<!-- Record hard-to-reverse architectural choices above with an ID, date, decision, rejected alternatives, and status. When a decision is reversed, mark it as superseded and move it to an archived-decisions section. -->
