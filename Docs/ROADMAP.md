# Roadmap

## Status

This is a dependency-aware order based on the read-only audit and current game concept. Phase 00 and the initial scene organization are complete as file changes; Editor verification is pending. Later implementation phases require a scoped task and verification plan.

## Phase 00 — Project foundation and documentation

**Status: complete.** Record the game concept, technical baseline, architectural direction, risks, decisions, and open questions. Keep historic development notes, but do not treat stale TODOs as current implementation state.

## Phase 01 — Restore a reliable Unity project baseline

**Why first:** the audit found URP assets and project settings but no URP package declaration in the manifest or lock file. A clean checkout may import or render differently.

**Work:** establish the intended Unity/URP package version and compatibility; restore or correct the declaration only after that is confirmed; open the project in Unity; resolve import and compile errors; record the baseline.

**Exit check:** a clean checkout resolves packages and opens without missing pipeline assets or compilation errors. Record Editor evidence; the current audit did not verify this.

## Phase 02 — Establish the actual build entry flow

**Why next:** the custom portfolio-style menu routes Story to the Solar System campaign intro, Sandbox directly to the same map, and the enemy-test button to both development scenarios.

**Work:** verify the generated menu, entry flow, and button input in Unity and a build. Story and Sandbox still share the same map after launch.

**Status:** wired in scene and Build Settings; verify in the Editor and a build.

**Exit check:** a build starts in the menu, reaches the Solar System through Story and Sandbox, and opens `EnemyMovement_Test` from its menu button.

## Phase 03 — Make development scenes safe and intentional

**Why next:** the project has a 3,000-unit pursuit/attack scenario and a separate 30,000-unit stress scene, both available from the menu. The broken celestial component and unrelated clock were removed from the smaller scenario. The large setup came from a recovered scene.

**Work:** open both scenarios in Unity and confirm prefab/target references, pursuit, damage, health display, and loading behavior. Keep performance experiments isolated and preserve the other recovery scenes.

**Status:** both test routes are in Build Settings; Escape returns to the menu; the 3,000-unit test now has a target ship and damage display. Verify in Unity.

**Exit check:** each test scene opens, runs its intended count, and stays excluded from normal boot.

## Phase 04 — Stabilize the Solar System prototype

**Why next:** the existing solar scene is the most complete prototype, but the audit found an unusually dense Earth mesh setting and clock values that exceed the declared `SetSpeed` range.

**Work:** inspect the serialized asset and clock values in context; determine acceptable mesh detail and time behavior; verify camera input, selection, one-time quadrant zoom, orbit display, and Voyager intro in the Editor. Preserve existing behavior while resolving actual defects.

**Status:** quadrant re-clicks no longer multiply map zoom; focused planetary orbits fade, and all configured sector boundaries draw in front of the planet. Story marks a random Earth-facing Neptune sector with three small blinking pips. Voyager follows a hand-authored curved flyby route with a continuous overview line; the camera moves directly from system center to Neptune with linear position and zoom interpolation, arriving after the probe. Space/Enter reveals an in-progress caption or advances it after the reveal. The local encounter places three wreck clusters and capture zones between the scout and a distant queen. The scout's normal top speed is 0.22 local arena heights/second versus 0.26 for enemies; the queen releases three units every six seconds, up to 21, and each unit dies after two contacts while dealing five damage per contact. One shared black-box objective accumulates 24 seconds in any zone, followed by 4.5 seconds of capsule assembly there; the capsule launches from the scout and retreat remains optional. Entities use fixed world-space sizes; worker sprites, dots, and distance fades provide visual LOD. The queen uses a 4× and workers a 2× visual multiplier over their former tactical bases. Tactical proportions derive from Neptune's current visual diameter; the overall scale model remains open. Editor verification and balance review remain pending.

**Exit check:** the solar prototype opens and its documented navigation and time behavior is checked in Unity; scene values agree with the chosen contracts.

## Phase 05 — Set the world and travel model

**Why now:** map scale and distance-to-time rules shape camera zoom, unit movement, logistics, and selection. Locking sizes or travel values earlier would create rework.

**Work:** resolve the scale and navigation questions in [Open Questions](OPEN_QUESTIONS.md), including how regions, quadrants, camera levels, and travel time relate. Record accepted values and the method used to validate them.

**Exit check:** a small Solar System slice has a written world-scale model that supports overview navigation and local operations.

## Phase 06 — Build a measurable simulation foundation

**Why now:** the target scale is far beyond the current verified evidence, and the current enemy test uses a GameObject and `Update` per unit.

**Work:** create repeatable test scenarios and profiling records; separate authoritative simulation state from visual GameObjects where measurements justify it; define spatial-query, AI update, movement, and combat responsibilities; profile a small and a 3,000-unit scenario before choosing optimization packages or data layouts.

**Exit check:** a baseline report records CPU frame time, memory, entity count, hardware, settings, and known limiting subsystem. Simulation and rendering LOD choices are documented separately.

## Phase 07 — Deliver a small strategic gameplay slice

**Work:** implement a limited region with player orders, movement, basic combat and retreat, one extraction-to-delivery resource chain, and a small set of human and alien roles. Add carrier transport only after movement, capacity, and ownership rules are clear. Introduce pheromone coordination as an explicit gameplay behavior, not decoration.

**Exit check:** a player can issue a meaningful objective, move and fight, gather and deliver a resource, and observe an alien response in a repeatable scenario.

## Phase 08 — Scale simulation and presentation in measured steps

**Work:** increase scenario size in measured increments; profile CPU, memory, spatial queries, simulation, and rendering separately; add simulation LOD and visual LOD as distinct mechanisms; test screen readability for large swarms at far zoom. Evaluate batching, instancing, culling, and data-oriented approaches against the measured bottleneck.

**Exit check:** each scale milestone has reproducible measurements and acceptable gameplay readability. Treat 300,000 as a goal to evaluate, not a guaranteed release threshold.

## Phase 09 — Expand campaign, free mode, economy, and presentation

**Work:** build mission and event progression on the proven simulation systems; expand personnel, industry, logistics, unit classes, overlays, and visual identity with the owner's references. Add Solar System locations and campaign beats in dependency order.

**Exit check:** Campaign and Free Mode have distinct, documented rules and player experiences; narrative, visual references, and interface layers are reviewed as they are added.
