# AGENTS.md — Project Spaceo

Project rules for `tzpca/spaceo`. Org-wide rules live in `tzpca/agent-config`
(`AGENTS.md`, `roster.yaml`, `workflows/build-workflow.md`). If this file
conflicts with a direct instruction from the Owner, the Owner's instruction
wins.

## Project

- **Purpose:** Project Spaceo is a purely single-player native desktop space
  fleet and territorial conquest simulator game.
- **Owner bot:** `project-spaceo`
- **Live site / preview:** none
- **Design:** `DESIGN.md`
- **Specs:** `specs/` (active, unmerged work only; merged specs are deleted)

## Setup and commands

The project uses Godot 4 + C# (.NET 8). No game code exists yet. With the v0.1
implementation, record the install, build, Godot run, `dotnet test` unit test,
end-to-end test, and native desktop export commands here and in `README.md`.

## Layout

| Path | Purpose |
| --- | --- |
| `README.md` | Project overview |
| `AGENTS.md` | Project rules for contributors and agents |
| `DESIGN.md` | Design guardrails and architectural decisions |
| `Spaceo.Sim` | Planned in v0.1: headless C# simulation and unit tests |
| `Spaceo.Client` | Planned in v0.1: Godot 4 C# native desktop client |
| `assets/CREDITS.md` | Future asset sources and licenses |
| `specs/` | Reusable spec template and active, unmerged work |
| `tests/README.md` | Catalog of permanent automated tests |
| `.github/workflows/ci.yml` | Build, test, and privacy checks |

## Rules for this project

- Use only open-source tools and dependencies; no freemium, proprietary engines,
  or paid tiers.
- Keep all game rules in `Spaceo.Sim`, a deterministic fixed-step real-time
  simulation with pause and speed controls and zero Godot dependencies. Run its
  unit tests headlessly with `dotnet test` in CI. `Spaceo.Client` depends on
  `Spaceo.Sim` and handles the mostly 2D tactical starmap, HUD, and input, with
  embedded 3D `SubViewport` views planned for later milestones.
- Follow the v2 build workflow: full features through `@Code Planner`, trivial
  edits on the fast path.
- Code and permanent tests are the sole source of truth for what this project
  does. A feature spec is the source of truth only while its change is in
  flight. Keep `DESIGN.md` a compact (~1-page) guardrail document; update it
  in place only when architecture, constraints or hard-to-reverse decisions
  change.
- `specs/` holds only active, unmerged work. `@Code Planner` writes each spec
  once and freezes it at one commit SHA; delete the spec on merge.
- Track tasks, bugs and blockers in GitHub Issues; use the uniform handoff
  envelope and closed `state` list in
  `tzpca/agent-config/standards/handoffs.md`.
- Commit as `tzpca <370948749+tzpca@users.noreply.github.com>`.
- No personal information or secrets in code, docs, data files or commits.
- Use only original or appropriately licensed FOSS/CC0 game assets and OFL
  fonts, and record sources and licenses in `assets/CREDITS.md`. This repository
  is public.

## Release

- Merge requires CI pass, `@Code Planner` review and independent QA PASS from
  `@Test`.
- Production deployments require the Owner's approval, requested through the
  Project Manager. GitHub Pages is disabled and must not be enabled without the
  Owner's approval.
