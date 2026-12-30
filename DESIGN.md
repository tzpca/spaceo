# Project Spaceo — Design

**Code and permanent tests are the sole source of truth for what the project
does.** This document records compact design guardrails for Project Spaceo, a
space combat simulator game, and is owned by `@Code Planner`. Update it in
place only when architecture, constraints, or hard-to-reverse decisions change.

## Design principles

- Favor clear, responsive controls and readable combat feedback over physical
  realism when the two conflict.
- Keep simulation rules independent of frame rate so that gameplay is consistent
  across devices.
- Make combat outcomes reproducible for testing wherever randomness is involved.
- Prefer incremental, playable prototypes over building a large engine up front.
- Present important combat information clearly and never through color alone.

## Goals & Non-goals

**Goals**

- Build an engaging space combat simulator game in which players control
  spacecraft and fight enemies.

**Non-goals**

- Full physical simulation of orbital mechanics or a specific real spacecraft.
- Online multiplayer, player accounts, and cloud services, unless the Owner
  changes the scope.

## Architecture & Module Boundaries

Separate player input, the game simulation (movement, weapons, damage, and
opposing behavior), and presentation (rendering, audio, and interface). Input
produces commands for the simulation; presentation reads simulation state and
does not change it. Keep tunable game data separate from simulation logic, and
put any saved game state behind a separate persistence boundary.

## Hard Constraints & Invariants

- **Accessibility:** Aim for keyboard-operable menus, configurable or clearly
  documented controls, sufficient contrast, and redundant cues for important
  events. Offer a way to reduce flashing effects and intense motion, and allow
  audio to be muted.
- **Performance:** Keep the game responsive during combat. Define target
  hardware and measurable frame-rate goals with the first implementation.
- **Privacy and security:** No personal information or secrets in the
  repository, logs, built game, or tests. Do not collect player data or send it
  to third-party services without the Owner's approval. Validate data loaded
  from saved games and external files.
- **Assets:** Use only original or appropriately licensed assets.
- **Stack and dependencies:** The target platform and engine have not been
  chosen. `@Code Planner` selects them in the first implementation spec, in
  line with the Owner's requirements. Keep third-party dependencies limited.
- **Release:** GitHub Pages remains disabled unless the Owner approves enabling it.

## Testing & CI

- Unit tests: `tests/unit/` — define the command once the stack is chosen
- E2E tests: `tests/e2e/` — define the command once the stack is chosen
- Test catalog: `tests/README.md`
- CI: `.github/workflows/ci.yml`

## Active Decisions

None yet. Record hard-to-reverse architectural choices here with an ID, date,
decision, rejected alternatives, and status. When a decision is reversed, mark
it as superseded and move it to an archived-decisions section.
