# Neptune main menu

[Interactive console reference](https://www.figma.com/design/y6kPdhfVrBOyUFnXZ4nvCR?node-id=1-14) · [Play Mode capture](Console.png) · [Earlier simplified reference](Reference.png)

Open MainMenu, the first enabled build scene. Its 1920 × 1080 Canvas scales with the screen. The Neptune briefing keeps the original title, subtitle, six commands, keyboard hint and three contact hit areas. The static chart, development and quit buttons are inactive. Their original assets and methods remain available. Runtime layers appear in Play Mode.

## Editing

- On MenuManager, MainMenuController owns the palette, console labels and signal pulse. Edit the heading, keyboard hint and six command labels directly on their TextMesh Pro objects under Canvas / Neptune briefing. Keep the buttons ordered as Story, War, Almanac, Settings, Manual, Credits.
- MenuRadar owns the scan period, echo attack and decay, sector pulse, parallax, contact labels and planetary shading. The menu reuses OrbitalSky with independent material parameters. MenuRadar.shader draws only the menu's disk, rings, bearing marks and sweep. The map and tactical camera are independent.
- CommandMenuButton applies focus styling to each existing button. The EventSystem starts on Story. Pointer entry selects the row. Up and Down wrap through the six commands. Enter submits. Escape closes the existing panels.
- The intercepted signal and −63 dBm are authored briefing content. The animated bars do not measure a live connection. The unknown object and debris fade between sweeps while the interceptor stays visible. Click any of the three to inspect it.
- Story sets GameLaunchContext.Mode to Story and loads SolarSystem. Declare War retains the skirmish information panel and Free Mode link. Display settings, almanac, manual and credits retain their existing panels.

## Visual checks

Run at 1920 × 1080 and 1280 × 720. Move the cursor across the chart and inspect the independent depth shifts. Watch one 8-second revolution. Verify that both echoes brighten at the beam and dim smoothly. Check cyan selection and the orange War exception, open a contact and close it, then submit Story.
