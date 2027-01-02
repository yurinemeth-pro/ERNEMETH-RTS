# Architecture

## Purpose and status

This document describes system responsibilities for the intended game and separates them from the current prototype. The audit baseline is summarized in [Project Audit](PROJECT_AUDIT.md). Recommendations below are a direction for future work, not a claim that the corresponding systems already exist.

## One-minute architecture summary

The player starts at the menu and enters one Solar System game world. Simulation systems own the world and its state; the camera, sprites, overlays, and interface present that state. Campaign and Free Mode configure the same simulation through different rules. Enemy scenes are isolated test scenarios, not alternative entry points into the game.

```mermaid
flowchart TD
    Player[Player] --> Menu[Main menu]
    Menu --> Session[Campaign or Free Mode session]
    Session --> Sim[Simulation]
    Sim --> World[World and strategic time]
    Sim --> Forces[Units, movement, AI, and combat]
    Sim --> Logistics[Economy, transport, and personnel]
    Campaign[Campaign events and objectives] --> Sim
    Free[Free Mode rules] --> Sim
    Sim --> View[Camera, rendering, and information layers]
    View --> Player
    Tests[Enemy test scenarios] --> Sim
```

The diagram is the target direction. The project currently has a launch-mode flag for Story, Sandbox, and development tests, a cinematic campaign intro, a local Neptune encounter, and isolated enemy movement tests. The intro chooses and marks a Neptune sector; `CameraZoom` draws its sector boundary and reports clicks to the campaign controller. The encounter creates a scout, Voyager wreck, and distant queen. `QueenSpawner` produces the brood in waves; `EnemyUnit` handles pursuit, contact damage, and close/far sprite LOD. `VoyagerRecoveryObjective` tracks one black-box data read, capsule assembly and launch, and retreat. These scene-local systems are a first-mission prototype; they do not provide campaign save/state, a general combat system, an economy, strategic logistics, or personnel.

## Current prototype

The project has four clearly assigned scenes: `MainMenu` starts the build, `SolarSystem` is the main map, `EnemyMovement_Test` is a 3,000-unit pursuit/attack prototype, and `SampleScene` is a 30,000-unit stress test recovered from an earlier scene. A portfolio-inspired runtime menu routes to story, sandbox, and both enemy scenarios; Escape returns from either test to the menu. All four scenes are in Build Settings, while only `MainMenu` is the normal boot scene. The new flows have not been checked in the Unity Editor; see the read-only baseline in [Project Audit](PROJECT_AUDIT.md).

The Solar System prototype uses `ScriptableObject` assets for celestial-body definitions and global scale settings. `OrbitalBody` currently combines mesh generation, orbital position, rotation, orbit rendering, and highlighting; its focused-planet halo is independent of the hidden orbit line. `CameraZoom` handles navigation, hover, focus, quadrant interaction, camera transitions, and tactical following in `LateUpdate`; a planet's quadrant only applies the map-scale zoom on its first click. It renders all configured radial sector lines in front of the planet surface and carries the orbit-hidden state through the transition into tactical play. The Moon asset defines three quadrants and Neptune inherits the six-quadrant default. `GameClock` exposes simulated date, pause, direction, and speed. Story mode shows typed cards: Space/Enter skips the current reveal, and another press advances. Voyager follows a smooth, off-center visual flyby route; its softened gravity-like deflection is an approximation, with no planetary masses or launch-state data feeding an orbital solver. The route is drawn for overview visibility. After Voyager arrives, the prologue and manual planet focus share an eased logarithmic zoom. The projected target travels to the center as view size decreases. The campaign prepares the local encounter during the loss-of-signal card, with controls locked and the tactical layer excluded. `SectorGuide`, the existing pips and the radial lines fade with scale. Selecting the marked wedge skips the generic quadrant zoom. `NeptuneMissionController` rebases the camera while matching the planet's screen position and size, then fades the tactical sprites in during a single approach. `PlayerShipController` owns the heading-based scout controls adapted from the GameMaker manual movement branch and hull, while `QueenSpawner` and `EnemyUnit` produce the persistent erratic swarm, with approach, contact, departure and return passes. The queen visual multiplier is now 4× and the worker visual multiplier 2× their former bases; worker contact range is unchanged. Far-zoom workers remain individual dots until below the rendering threshold; there is no group mark. `VoyagerRecoveryObjective` owns three pulsing capture-zone outlines, shared black-box data progress, capsule assembly/flight from the player, and retreat. The Neptune encounter uses a local origin and the Tactical Space layer. The tactical view shares Neptune's mesh and material with a local renderer behind the units. A layer-specific light retains the solar direction. The camera follows the player in the same frame and map updates are suspended while hidden. Zooming out restores the map and keeps the encounter for reentry. The map position is retained for the transition and Earth direction. Tactical units also accumulate positions in double precision. The two development tests use the same worker movement, including periodic sampled separation. These are prototype arrangements, not a recommended final architecture.

The resource and pilot-training flows shown in the Obsidian canvas are design references, not runtime systems. Keep their chain definitions and the unresolved values in [Game Design](GAME_DESIGN.md) and the source [fluxogram report](../relatorio-fluxogramas-codex.md). Do not build extraction or training logic into `OrbitalBody`, the Neptune mission controller, or UI scripts.

## Source organization

Current domain grouping:

```text
Assets/Scripts/
├── Camera/                                      # CameraZoom
├── Campaign/                                    # Neptune local encounter and scout control
├── Development/
│   ├── EnemySimulation/                         # Spawning, pursuit/attack, and test target
│   └── LegacySolar/                             # Unused belt and ring prototype scripts
├── Solar/                                       # Solar System clock, data, and world behavior
└── UI/Menu/                                     # Menu, launch context, and story intro
```

Future gameplay code should be added by responsibility—units, AI, combat, economy, logistics, campaign, presentation, and UI—when those systems are implemented. Do not create empty folders or move the existing Solar scripts just to match a diagram. `OrbitalBody` is a candidate for later separation after the Solar System prototype has a verified baseline.

## Target responsibilities

Keep responsibilities separable so that scale, game modes, and testing can grow without forcing every feature into the main scene or one manager script.

| Area | Responsibility | Direction |
|---|---|---|
| Session and modes | Start a session, select campaign or free mode, and coordinate save/session setup | Keep menu flow separate from simulation startup |
| World and regions | Represent the Solar System, orbital regions, locations, and navigation context | Establish spatial scale before locking object sizes or travel rules |
| Simulation clock | Advance strategic time and notify time-dependent systems | Keep battle-time behavior explicit and separate from strategic time controls |
| Entity definitions and state | Store reusable unit/building definitions separately from changing session state | Avoid using scene GameObjects as the authoritative database for every unit |
| Movement and spatial queries | Move units and answer proximity, selection, and region queries | Provide query paths that do not scan every rendered object each frame |
| AI and coordination | Choose goals, explore, coordinate through pheromone information, and issue orders | Separate decision frequency from per-frame movement and visual updates |
| Combat | Resolve detection, targeting, attacks, damage, retreat, and destruction | Keep combat outcomes testable without requiring high-detail rendering |
| Economy and logistics | Produce, carry, process, store, and deliver resources; track personnel | Make transport capacity and travel time explicit game rules |
| Campaign progression | Schedule narrative events, mission objectives, discoveries, and outcomes | Let campaign rules configure simulation systems rather than own them |
| Rendering and LOD | Show sprites, simplified shapes, icons, and group marks at appropriate zoom | Keep visual LOD separate from simulation LOD |
| Interface and selection | Turn player input into commands and show inspection, overlays, and region information | Read simulation state and submit commands through clear boundaries |
| Development and performance tools | Provide isolated scenes, repeatable scenarios, counters, and profiling hooks | Keep experiments from entering normal gameplay accidentally |

## Dependency direction

- The simulation owns authoritative unit, resource, world, and clock state.
- AI and player controls submit intent or commands to simulation systems; they do not own or directly render the world.
- Rendering reads simulation state and chooses the visual representation for the current camera scale.
- The interface reads state for inspection and overlays, then sends player commands through the simulation boundary.
- Campaign rules configure missions and events through stable game systems. They should not replace the economy, movement, or combat model.
- Development tools set up repeatable scenarios and collect evidence without changing the meaning of the production rules.

These boundaries can begin as clear code ownership within the existing assembly. Creating assembly definitions or adopting a data-oriented package should follow a concrete need and a measured benefit, not precede them.

## Scalability principles

- Treat up to 300,000 units as an aspirational target that requires profiling, not as a current capacity guarantee.
- Apply simulation detail and rendering detail independently. A distant unit may need simple or infrequent decision logic and a cheap group representation; those are separate choices.
- Avoid per-unit work that is unnecessary at the current distance or state. Preserve meaningful aggregate behavior when individual detail is reduced.
- Keep spatial queries, selection, and rendering from depending on searching every scene object each frame.
- Build representative performance scenarios early and record hardware, settings, entity counts, frame time, and memory.

See [Performance](PERFORMANCE.md) for candidate techniques and the measurement plan. No package, render pipeline, or simulation framework change is approved by this architecture document.
