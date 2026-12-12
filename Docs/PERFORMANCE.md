# Performance

## Targets and evidence

The long-term exploration target is approximately **300,000 units**. This is aspirational and requires staged measurement; it is not a current capacity claim or guarantee.

The project now has two isolated enemy scenarios: `EnemyMovement_Test` is configured for 3,000 units, and `SampleScene` was restored from a recovery scene configured for 30,000. `Docs/DEVLOG.md` also records a historical 35,000–40,000-unit experiment. These are configuration/history claims, not verified runtime performance benchmarks. The current enemy prototype creates a GameObject per unit and updates each unit separately; see [Project Audit](PROJECT_AUDIT.md).

No frame-time, memory, or platform measurements were collected for this documentation phase. Reported bottlenecks below are static risks to investigate, not profiled causes.

## Areas to measure

Measure these separately so a rendering cost is not mistaken for a simulation cost:

- Simulation state updates and AI decision work.
- Movement, collision assumptions, and spatial queries.
- Combat targeting and resolution.
- Rendering submission, overdraw, mesh generation, and visual detail.
- Camera selection, hover, and interface updates.
- Scene loading, asset memory, and allocations during play.

The current audit identified candidate risks: one GameObject and `Update` per enemy, a broad celestial-body search during camera hover, and Earth data configured at sphere resolution 512. The generated sphere is about 526,000 vertices and 3.1 million indices; this is a static calculation from the mesh-generation code and asset value, not a measured runtime cost.

## Separate simulation LOD from rendering LOD

**Rendering LOD** selects how a unit is drawn: detailed sprite, simplified form, icon, or group mark. It should also consider culling, batching, atlases, and how large swarms remain legible at far zoom.

**Simulation LOD** selects how much decision and movement work a unit receives. It may update distant or low-priority groups less often or represent them in aggregate while preserving meaningful outcomes.

The two systems are related through distance and visibility but are not the same setting. A unit can be represented by a point and still need active strategic simulation; a detailed sprite does not require frequent AI decisions.

The Neptune campaign currently shares worker artwork across units and caps the small mission swarm at 21. Rendering LOD is based on projected pixel size: workers use the sprite above 18 pixels, dots below that, and remain visible down to 0.12 pixels; no group mark is rendered. The queen fades below 1.4 pixels and disappears below 0.45 pixels. After the latest video review, the worker visual multiplier changed from 10× to 2× and the queen multiplier from 20× to 4× over their earlier tactical bases; logical worker collision range is unchanged. These are rendering thresholds and local encounter values; they do not reduce the number of active units or their updates. The imported worker image remains at its native 40×32 size; the 768×768 queen art is capped to 256×256 and compressed on import. This avoids allocating a texture per unit, but it still consumes memory for the shared assets and has not been measured in a Unity build.

## Measurement plan

1. Select and record a target test machine, Unity version, graphics settings, resolution, and build configuration.
2. Create repeatable scenarios with fixed unit counts, initial positions, commands, and durations. Preserve the existing 3,000-unit test configuration until its scene references and purpose are resolved.
3. Measure idle baseline, movement, coordinated behavior, combat, and far-zoom rendering separately. Record frame-time percentiles, CPU and GPU time when available, memory, active entities, and allocations.
4. Increase the entity count in measured steps. The exact checkpoints should follow the available test environment; do not treat 300,000 as the first pass/fail gate.
5. Profile one subsystem at a time, make a bounded change, and repeat the same scenario. Preserve readability and gameplay behavior when comparing results.
6. Evaluate batching, instancing, culling, lower-frequency AI, spatial partitioning, and data-oriented or job-based approaches against measured bottlenecks. Do not add a package before establishing why it is needed.

## Open performance questions

Target hardware, frame-time budget, visual quality at each zoom, acceptable decision delay, crowd aggregation rules, and the definition of success at 300,000 units remain open. Resolve these with the owner as the project approaches the profiling roadmap phase.
