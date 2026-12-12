# Project Audit Baseline

## Scope and confidence

This is a durable snapshot of the user-provided read-only technical audit, reconciled with a fresh repository inspection on 2026-12-10 before the follow-up mission tuning in `DEVLOG.md`. The audit describes the baseline files and serialized project state at that point, not the current implementation or proven runtime behavior. For the current design and static code summary, see [Game Design](GAME_DESIGN.md) and [Architecture](ARCHITECTURE.md). The Unity Editor was not opened, and no compile, build, or Play Mode run was performed for this audit. Treat likely exceptions and performance concerns as static inferences until checked in Unity.

The repository is on branch `main`, tracking `origin/main`. At the time of inspection, Git reported two untracked recovery-scene files, `Assets/_Recovery/0 (4).unity` and its `.meta` file. They were left untouched.

## Project shape

- Unity version: `6000.5.3f1`.
- The audit found 19 C# scripts, four primary scenes, five recovered scenes under `Assets/_Recovery`, one scene template, one enemy prefab, and no `.asmdef` or `.asmref` files.
- Runtime code is in the default `Assembly-CSharp` assembly.
- Celestial definitions and shared solar-system settings use `ScriptableObject` assets.
- The current prototype is primarily Solar System navigation, plus a separate enemy movement experiment. The audit found no implemented mining economy, fleet construction, strategic logistics, human personnel system, or campaign progression.

## Scenes and build flow

| Scene | Role now | Build status and notes |
|---|---|---|
| `Assets/Scenes/MainMenu.unity` | Build entry and menu | First enabled scene in Build Settings. Story and Sandbox are wired to the menu controller; both currently open the same Solar System scene. Options and Credits remain log-only placeholders; Quit is wired. |
| `Assets/Scenes/SolarSystem.unity` | Main Solar System map and gameplay scene | Second enabled scene in Build Settings. Renamed from `SolarSystem_Test`; its `.meta` GUID was preserved. |
| `Assets/Scenes/EnemyMovement_Test.unity` | Small enemy movement scenario | Renamed from `ERNEMETH`; configured for 3,000 enemies. The incomplete `OrbitalBody` component and unrelated `GameClock` object were removed; the Earth sprite, camera, spawner, and stimulus remain. |
| `Assets/Scenes/SampleScene.unity` | Large enemy stress scenario | Restored from the recovered `Assets/_Recovery/0.unity` scene; configured for 30,000 enemies. Excluded from Build Settings. The old template camera-and-light scene is preserved as `Assets/_Recovery/SampleScene_Template.unity`. |
| `Assets/_Recovery/0 (1..4).unity` | Earlier Solar System scene snapshots | Kept outside normal build flow. Preserve as recovery material unless the owner explicitly directs otherwise. |

The two enemy scenes are editor test scenarios, not main-game scenes. The enemy behavior currently moves units toward a fixed stimulus and wanders near it; it does not implement attacks or combat reaction. None of the scene changes or movement behavior has been verified in Unity Play Mode.

## Current code responsibilities

- `Assets/Scripts/UI/Menu/MainMenuController.cs` requests scene changes and handles placeholder Options/Credits and Quit actions.
- `Assets/Scripts/Development/EnemySimulation/EnemySpawner.cs` creates the assigned prefab. `EnemyUnit.cs` calculates movement toward or around a fixed stimulus with random directional changes. The prefab has a `SpriteRenderer` and the movement script; the audit did not find a collider, combat, or damage system.
- `CameraZoom` handles orthographic zoom, pan, hover, focus, and quadrants. It uses the legacy Unity `Input` API and searches for `OrbitalBody` objects during hover checks.
- `GameClock` tracks a simulated date, pause, direction, and speed. `OrbitalBody` generates meshes, orbital paths, rotations, and highlighting. `StarfieldLayer` generates a procedural background; a star adds `StarGlow` and `SunRays` at runtime.
- `CelestialBodyData` and derived data assets hold body definitions; `SolarSystemSettings` stores general scale and orbit opacity.
- `AsteroidBelt`, `AsteroidBeltData`, and `PlanetRings` are preserved under `Assets/Scripts/Development/LegacySolar/`; no scene or asset references their script GUIDs. The gameplay-focused asteroid-belt economy remains unimplemented.

The repository has input handling set to `Both` (`activeInputHandler: 2`), so the old input API remains enabled. An input-actions asset is present, but the audit found no game code using it.

## Project configuration risks

### URP package declaration

The project includes URP assets, and its quality and graphics settings reference the Universal Render Pipeline, but the audit found no `com.unity.render-pipelines.universal` declaration in the package manifest or lock file. A clean checkout may fail to import or render as intended. This was not confirmed in the Editor. Establish the desired compatible package version and verify a clean package resolution before trusting the current project configuration.

### Serialized data mismatches

- The former `ERNEMETH` scene had an `OrbitalBody` with missing data and settings. That component and an unrelated clock were removed while making it a focused movement test; verify the resulting scene in Unity.
- `Earth.asset` sets `sphereResolution: 512`. Given the current mesh-generation formula, that is approximately 526,000 vertices and 3.1 million triangle indices. This is a static estimate and a memory/performance risk, not a runtime measurement.
- `GameClock.SetSpeed` clamps calls to 1–100, while serialized scene data includes speeds of 5,000 and 5,000,000. Since the clock updates from the serialized field directly, these values exceed the documented range unless changed at runtime. Decide whether these are intentional test values or stale data.
- Project identity still uses `DefaultCompany` and `com.DefaultCompany.2D-URP`.

## Documentation discrepancies

`Docs/DEVLOG.md` is dated 2026-08-06 and contains useful historical design notes, but several current-state statements are stale:

- It names `TimeControlUI.cs` and `SatelliteTravel.cs`, which are absent from the current C# files.
- It lists quadrant navigation as pending, although `CameraZoom` and celestial data contain quadrant behavior now.
- It reports a historical 35,000–40,000-unit swarm experiment. The active small movement test is configured for 3,000; the restored `SampleScene` stress scenario is configured for 30,000. None of these counts has been run or performance-verified in this phase.
- It records the asteroid belt as a planned gameplay resource system. The current source still contains older belt scripts, but the audit found no active gameplay economy.

The newer design, architecture, and roadmap documents describe intent. They do not claim that planned features exist in the runtime.

## Recheck list

1. Resolve and verify the URP package in a clean project checkout.
2. Open the renamed scenes in Unity and verify menu navigation and both enemy scenarios.
3. Verify Earth mesh detail and Solar System clock speed in Unity.
4. Reconcile historical notes with current source after functionality is verified.

See [Roadmap](ROADMAP.md) for sequencing and [Performance](PERFORMANCE.md) for the benchmark plan.

## Follow-up implementation after the audit

The project routes from a custom portfolio-style runtime menu to Story, Sandbox, or the enemy test chooser. Story opens `SolarSystem` with a 20-second Voyager route, a continuous overview-to-Neptune zoom, a 10-second corrupted-signal hold, and a paced mission briefing; Sandbox opens the same map without the intro. The chooser opens either the 3,000-unit chase/attack scenario or the 30,000-unit stress scenario, and Escape returns to the menu. All four scenes are enabled in Build Settings. Re-clicking a selected planet's quadrants changes the sector without adding another zoom level.

## Neptune encounter implementation after the audit

Selecting a Neptune quadrant creates a local tactical view, a reduced white triangular scout, a visible queen silhouette, Voyager wreckage, and a data-capture radius. The queen releases three small kamikaze units every four seconds up to 15 active; units pursue erratically, cause five hull points per collision, and die after two separate contacts. Because the queen keeps replacing lost units, clearing the area is not the objective. `VoyagerRecoveryObjective` advances primary-data capture only while the scout is within range, launches a capsule in Earth's direction, offers optional black-box capture and a second capsule, or lets the player begin a retreat. The encounter pauses strategic time while combat continues on normal Unity time. Local sizes and distances derive from Neptune's scene diameter; orbital distances and global map scale are unchanged.

These updates received a static code review only. Unity Editor import, compilation, Build Settings execution, Play Mode behavior, and balance have not been verified for this follow-up. The separate 30,000-unit stress scenario also has not been rechecked.
