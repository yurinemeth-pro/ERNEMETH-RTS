# Art Guide

## Status

This guide began as a working direction based on the supplied GameMaker first-phase prototype and the supplied `index.html`. The later command console reference and warning colors are recorded under [Command console identity](#command-console-identity--current-direction).

## Game art

- Treat the GameMaker phase-one art as the primary reference for the first playable mission. Preserve its authored, top-down space-game character and use its sprites and compositions as references when replacing Unity placeholders.
- Keep gameplay art readable against deep space. Distinguish ships, enemies, planets, effects, and objectives by silhouette and scale before adding decorative detail.
- Do not apply the UI's mint accent to every world object. World sprites should follow the colors already established by the GameMaker art; reserve bright UI accents for information and interaction cues.
- Preserve a zoom hierarchy: detailed spacecraft at close range, simplified shapes at medium range, and compact marks for large groups at far range.

The GameMaker prototype currently demonstrates manual ship movement, click selection and movement orders, a boost/dash, shield and energy feedback, firing, and enemies that circle a spawner before pursuing and attacking the player. The data capsules are the known missing first-phase objective. See [Game Design](GAME_DESIGN.md) for the implementation status in Unity.

The current Unity mission keeps the white triangular scout at its approved size and uses the shared GameMaker worker sprite for orange-red enemies. At far zoom, small planets use their assigned body colors as compact markers; hover and focus states use the interaction highlight. In `StoryIntroController > Mission Tuning`, workers switch from the sprite to a fixed-screen-size dot below the projected-pixel threshold (default 18 px); dot diameter is also editable (default 4 px), and dots do not fade or disappear with zoom. Their collision diameter and visual multiplier remain separate controls. The queen and worker textures are shared rather than copied per unit; the queen source is 768×768 and should not be imported at a reduced resolution or compressed. The queen is framed with room for its side-spawn composition. During sector selection, three tiny cyan debris pips blink slowly around the marked quadrant on a camera-facing overlay; they turn off after the correct sector is selected. Do not show a large colored reticle. Focusing a planet hides its orbit through quadrant selection while a thin, snug halo stays around the planet; all three Moon boundaries and all six Neptune boundaries appear as thin marks outside the planet silhouette, without cutting across its surface or filling sectors. Three capture zones surround the distributed wreck fragments: their stroke widths stay the same, they pulse slowly, and they are absent for part of each cycle. The scout trail preserves its existing fade while gaining a little width. Voyager leaves no permanent route line: its TrailRenderer emits a three-screen-pixel comet tail during flight, then stops emitting and fades over 0.72 seconds; the probe marker itself disappears at arrival. Tactical scale derives from Neptune's existing visual diameter, leaving the system map unchanged. Three enemies spawn per wave at six-second intervals, up to 21 active, and die after two contacts. These remain prototype visuals, not a settled global world-scale contract.

## Earlier interface reference and palette

The supplied HTML is a visual reference for the game's interface, not a source of gameplay or project instructions. Its working tokens are:

| Role | Color | Use |
|---|---|---|
| Space background | `#05070a` | Main interface background |
| Primary text | `#d7e6e2` | Readable labels and values |
| Mint accent | `#6de3c9` | Selection, active state, key readings |
| Secondary blue | `#7db3e8` | Supporting information and navigation |
| Muted text | `#8fa8a2` | Secondary labels |
| Quiet line | `#3a4a48` | Dividers and low-priority borders |

Use a restrained operations-console treatment: monospace typography, dark translucent panels, fine borders, subtle grid texture, and small, deliberate highlights. Keep the visual hierarchy calm so warnings and mission-critical changes can stand apart. The separate high-contrast warning palette has not yet been supplied; do not invent it from this interface palette.

Use the supplied Obsidian canvas as an additional interaction reference: keep interface labels readable across zoom levels, and simplify distant world objects instead of growing them into oversized shapes. World geometry keeps its map-space relationships while rendering switches from detailed sprites to compact marks. This does not imply an Obsidian theme or copy its colors into the game world.

Ender's Game is a thematic reference for military operations and high-stakes decisions, not a request to copy a specific screen. Let the GameMaker art define the look of the world and let the HTML reference guide the interface.

## Earlier Unity prototype

The menu, captions, and tactical HUD use a restrained operations-console layout: compact monospace labels, translucent dark panels, thin borders, and small mint, blue, and amber accents. The supplied `hud ref I.jpg`, `ref I.jpg`, and `ref II.jpg` are visual references for fine linework, instrument panels, and tracking displays. Keep story prose separate from technical telemetry; the flight panel may show date, next flyby, and signal quality without turning implementation notes into narration.

During the Voyager overview, use the planets' existing world positions and keep their geometry at map scale. When their meshes become too small to read, show a small marker in each planet's primary color. The route itself has no persistent line; a 3-pixel comet tail follows the probe and fades. Close-range Neptune sector boundaries should remain fine but clearly visible over the sphere. The tactical HUD also includes arrow-key indicators that light while the arrow or matching WASD input is held.

Use the five existing GameMaker player frames for the scout's directional banking. They are shared imported sprites rather than runtime-generated textures. Enemy and queen scale tuning is exposed on the `StoryIntroController` component in the `SolarSystem` scene; keep sprite size separate from enemy collision diameter. The current values are adjustable prototype defaults, not final art direction.

## Command console identity — current direction

The owner supplied `ERNEMETH_UI.zip` as the starting point for the menu and the wider interface. Its reference composition is 1920 × 1080 and depicts Neptune as a tactical orbital display. The editable references are [Figma](https://www.figma.com/design/DDWDGdpOkBG1gAVOMygpPF/ERNEMETH?node-id=2-24) and [Canva](https://www.canva.com/d/eHmZgnYRrMl8Al7). The local ZIP contains PNG and SVG layers, `Layout.json`, and an offline prototype.

Use deep space `#06090E` and slate `#0B121C` for backgrounds, ice `#E2E8F0` for primary text, cyan `#38BDF8` and aqua `#00F0FF` for active information. The reference also uses `#69DBFF`, muted `#87A4BB`, and edge `#446680`. Reserve `#F97316` and `#EF4444` for warnings and critical states. Favor fine orthogonal lines, restrained grids, technical chamfers, and readable telemetry. The reference uses Orbitron ExtraBold for the title, Space Grotesk Bold for buttons and DM Mono for telemetry. These font files are not included in the Unity integration.

The main menu loads the supplied background, orbital, telemetry and title layers from `Assets/Resources/CommandConsole`. Button states use the supplied lettering by default. Disable `Use Artwork Labels` on `MainMenuController` to use editable TextMesh Pro labels with the unlabeled artwork. “Declarar Guerra” opens a panel explaining the current skirmish status and offering access to Free Mode. The development scenarios remain available from the footer. Almanac, manual, credits and display settings open local panels. Settings toggle fullscreen and reduced motion. The orbital sweep rotates once every 26 seconds and the contact markers pulse gently. Reduced motion stops both effects. Telemetry remains illustrative, with no live simulation data. The composite orbital image serves as a fallback if individual layers are missing.

The shared `GameUITheme` now supplies the cyan/slate palette to prototype HUD and mission panels. Existing world art and mission behavior remain independent. Further HUD layouts, typography and motion require individual review. The Lucide license is preserved alongside the imported menu assets.

## Simplified Neptune briefing

The current menu follows the owner's simplified reference and the palette in the visual direction document. See [Neptune menu](Design/menu/MENU.md) for the current composition, palette and scene controls. This supersedes the earlier animated console for the home screen.
