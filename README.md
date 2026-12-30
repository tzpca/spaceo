# Project Spaceo

Project Spaceo is a purely single-player native desktop space fleet and
territorial conquest simulator game.

## Architecture

Project Spaceo uses **Godot 4 + C# (.NET 8)** and only open-source tools.

- **`Spaceo.Sim`:** Pure headless C# class library containing the deterministic
  fixed-step real-time simulation, with pause and speed controls. It has no
  Godot dependencies and is tested with `dotnet test`.
- **`Spaceo.Client`:** Godot 4 C# desktop client that uses `Spaceo.Sim`, with
  a mostly 2D tactical starmap and HUD and embedded 3D `SubViewport` support
  for later 3D map views and combat monitoring.

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (open-source SDK)
- [Godot 4.3 .NET edition](https://godotengine.org/download/archive/4.3-stable/) for the desktop client
- Linux desktop (shared computer and Owner desktop). The simulation library is platform-neutral `net8.0`.

On the shared Linux computer the Godot 4.3 .NET binary is invoked as `godot`.
If a machine provides `godot4` instead, substitute that name in the commands below.

## Install

1. Install the .NET 8 SDK and confirm with `dotnet --list-sdks` (an `8.0.x` SDK must appear).
2. Download Godot 4.3 stable **.NET / mono** for Linux from the Godot archive, extract it, and put the editor binary on `PATH` as `godot`.

## Build, test, and run

From the repository root:

```bash
dotnet build Spaceo.sln
dotnet test tests/Spaceo.Sim.Tests/Spaceo.Sim.Tests.csproj
dotnet build src/Spaceo.Client/Spaceo.Client.csproj
godot --headless --path src/Spaceo.Client --import
godot --path src/Spaceo.Client
```

`dotnet build Spaceo.sln` builds the simulation, unit tests, and Godot C# client.
Unit tests run headlessly and do not launch Godot.

Native Linux desktop export (requires Godot 4.3 .NET export templates installed):

```bash
mkdir -p build
godot --headless --path src/Spaceo.Client --export-release "Linux/X11" ../../build/Spaceo.x86_64
```

End-to-end Godot desktop smoke checks are manual/`@Test` work on the shared
computer; GitHub Actions CI builds the .NET solution and runs `dotnet test`
without installing Godot.

## Controls (v0.1)

- Pan: drag with the right or middle mouse button, or `WASD` / arrow keys
- Zoom: mouse wheel or HUD `+` / `-` (clamped to 0.5x–2.5x)
- Pause: `Space` toggles pause; HUD `Pause`, `1x`, and `2x` set speed
- Select a Player fleet by clicking its marker or its inspector entry
- Click a lane-connected system to dispatch the selected fleet
- Click a system to open the inspector and use `Build Scout (50 Ore)` on owned systems

## Assets

When assets are added later, they will use FOSS/CC0 sources (SVG with Inkscape
or Krita, low-poly `.glb`/`.gltf` models with Blender, CC0 audio with Audacity
or LMMS) and OFL fonts. Sources and licenses will be tracked in
`assets/CREDITS.md`. v0.1 draws the sector with Godot primitives and the default engine font.

## Project layout

| Path | Purpose |
| --- | --- |
| `Spaceo.sln` | .NET 8 solution |
| `src/Spaceo.Sim/` | Headless simulation library |
| `src/Spaceo.Client/` | Godot 4.3 C# desktop client |
| `tests/Spaceo.Sim.Tests/` | Permanent xUnit tests (`dotnet test`) |
| `tests/README.md` | Test catalog |
| `DESIGN.md` | Design guardrails |
| `AGENTS.md` | Contributor and agent rules |

## Project status

v0.1 establishes the architecture and a playable 2D walking skeleton: seven
star systems, ore mining, scout production, fleet movement, and neutral-system claims.

- [AGENTS.md](AGENTS.md): project rules
- [DESIGN.md](DESIGN.md): design guardrails
- [specs/TEMPLATE.md](specs/TEMPLATE.md): template for implementation specs
- [tests/README.md](tests/README.md): test catalog
