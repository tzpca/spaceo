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

## Assets

When assets are added later, they will use FOSS/CC0 sources (SVG with Inkscape
or Krita, low-poly `.glb`/`.gltf` models with Blender, CC0 audio with Audacity
or LMMS) and OFL fonts. Sources and licenses will be tracked in
`assets/CREDITS.md`.

## Project status

The project is in its initial setup stage. Game code has not been added yet;
v0.1 will establish the architecture and the develop, test, and build loop.
GitHub Actions currently checks privacy and commit identity. Build, run, and test
instructions will be added here in v0.1.

- [AGENTS.md](AGENTS.md): project rules
- [DESIGN.md](DESIGN.md): design guardrails
- [specs/TEMPLATE.md](specs/TEMPLATE.md): template for implementation specs
- [tests/README.md](tests/README.md): test catalog
