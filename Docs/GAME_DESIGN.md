# Game Design

## Status and purpose

This document records the current game concept. The campaign sequence is a narrative direction, not a finalized mission specification. Numbers described as examples are placeholders. Implemented features are tracked separately in [the project audit](PROJECT_AUDIT.md).

## Vision

ERNEMETH-RTS is a large-scale, 2D top-down real-time strategy game set across the Solar System. The player manages time, forces, resources, and strategic locations while humanity confronts an expanding alien civilization.

The reference points have distinct purposes:

- **Ender's Game:** strategic space warfare, asymmetric threats, and high-consequence military decisions.
- **Mindustry:** top-down industrial systems, resource extraction, production, and logistics.
- **Zombies Aren't Real:** technical inspiration for simulating large crowds, swarms, movement, and combat.

These references guide different parts of the game. They are not a request to combine their visual styles.

## Modes

### Campaign

A structured progression introduces discoveries, missions, enemy capabilities, and human technology at controlled moments. Mission details, branching outcomes, and exact pacing remain open.

### Free Mode

The Solar System simulation continues while the player sets priorities, develops technology, gathers and moves resources, protects strategic locations, and responds to events. The player may prevent or change events that occur in the campaign.

### Current entry prototype

Selecting Story opens a full-system view and presents short, typed captions. Space or Enter reveals text that is still typing; a later press advances the card. Voyager 2's cinematic timeline is anchored to its launch on 20 August 1977 and the Jupiter, Saturn, Uranus, and Neptune encounter dates (1979, 1981, 1986, and 1989). The existing circular-orbit periods advance during the 20-second crossing, and each route leg curves past the corresponding planet with a safe off-center clearance. This is a visual gravity-assist approximation: it uses the project's current orbital radii, periods, and starting angles, not JPL ephemerides, measured planet masses, or an integrated spacecraft trajectory. The current starting angles therefore do not reproduce historical planetary positions exactly.

The overview camera stays still while the probe and orbital clock advance. After the signal-loss card, the camera pans and zooms linearly to Neptune over 8 seconds. The permanent route line is removed; the probe leaves a 3-screen-pixel TrailRenderer tail that fades over 0.72 seconds. Telemetry shows the simulated date, the next flyby, signal quality, and the 1977–1989 timeline. The player-facing story says that contact was lost near Neptune and leaves the cause unknown. It does not state that the spacecraft was destroyed.

When the player focuses Neptune, three small pips mark the selected debris sector; they disappear when the correct sector is selected. Neptune's six sector boundaries and the Moon's three boundaries render as fine, screen-sized lines in front of their spheres. At the system overview, planets whose meshes project below 8 pixels gain a small 4-pixel marker in their main highlight color.

Selecting the marked Neptune sector opens the local recovery encounter. Solar System time pauses during the tactical scene. The scout uses W/Up to thrust, A/D or Left/Right to turn, S/Down for a light brake, and Space for a short boost. Its acceleration and turning preserve the GameMaker manual movement ratios (0.2 speed units and 3.5 degrees per reference frame at 60 Hz), with a Unity speed cap of 0.22 arena heights per second. The five original GameMaker player frames are reused for the scout's banking animation. The gameplay HUD shows the four directional keys and lights each one while its key or corresponding WASD key is pressed.

Workers retain an erratic kamikaze approach but use continuous acceleration and light drag instead of abruptly replacing their velocity at each decision. The prototype defaults their maximum speed to 0.18 arena heights per second, below the scout's 0.22, so the player can evade them. Three workers spawn per wave at six-second intervals, up to 21 active; each is removed after two contacts. On the StoryIntroController component in SolarSystem, the Inspector exposes player diameter, worker collision diameter, worker sprite multiplier, queen base diameter, queen sprite multiplier, and worker maximum speed. These values remain prototype tuning parameters.
## Campaign concept

The sequence below is the current narrative arc; mission rules and outcomes have not been finalized.

1. **Neptune:** The intro follows Voyager 2 to Neptune and shows a corrupted image of an unidentified object. The first mission marks a random debris sector, has the player read the black-box data, assemble and launch one capsule toward Earth, then optionally retreat while a distant queen replenishes the swarm. This is a local prototype; broader campaign consequences and the capsule's strategic arrival remain open.
2. **Uranus:** Humanity sends an initial combat force of about five spacecraft. The player learns that the aliens collect water and other resources. Victory, defeat, and tactical retreat are possible outcomes to define.
3. **Saturn:** Alien forces grow as they collect resources. More durable enemy types appear, along with the first human carrier. The player manages fighters, carrier defenses, turrets, and autonomous combat behavior.
4. **Jupiter and the asteroid belt:** Conflict expands and extraction, transport, and industrial infrastructure become more important.
5. **Mars and the Moon:** Humanity builds strategic bases and expands its capabilities. The alien threat eventually overwhelms human defenses, culminating in the destruction of the Moon base.
6. **Earth:** Humanity confronts a much larger force. New technology reveals pheromone trails and a superior queen or coordinating entity. A powerful weapon can destroy thousands of enemies but cannot stop the invasion; the decisive action requires a major human spacecraft to sacrifice itself and disrupt enemy coordination.
7. **Reclamation:** Humanity begins to recover the Solar System, build industry, train pilots, and expand its fleet.

The arc should show the conflict growing in scale and human technology changing over time.

## Factions and units

### Humanity

Human forces include small spacecraft, medium spacecraft, and large carriers. A useful role analogy is motorcycle, car, and truck: a carrier transports smaller craft. Carrier capacities such as 20–30 fighters or about five medium units are examples only; class rules and capacity are unresolved.

Carriers should defend themselves and support launching, recovering, transporting, and potentially repairing smaller spacecraft. Human small units should read visually at roughly three to four times the size of the smallest aliens, subject to the world-scale and camera decisions in [Open Questions](OPEN_QUESTIONS.md).

### Alien collective

Alien behavior draws on ant-colony and collective biological behavior. The faction should eventually support:

- Resource gathering and expansion.
- Workers with multiple useful functions.
- Pheromone-based coordination, exploration, and opportunistic attacks.
- Large attacks following pheromone trails.
- Kamikaze and durable specialist units.
- A queen or command entity that can influence large groups.

Pheromones are a possible core AI and gameplay system, not just a visual effect. Their rules and player-facing counters remain to be designed.

## Economy, logistics, and time

Time is the most important strategic resource. A conventional money economy is not planned at this stage. The intended material resources include water and ice, iron and nickel, platinum-group metals, helium-3, and helium-4.

The economy should connect extraction, transport, processing, storage, and delivery. Potential sources include asteroids, moons, and planets; facilities include mines, refineries, and industrial sites. Transport spacecraft and small handling vehicles inspired by forklifts and container handling move cargo. Construction and transportation should take meaningful time. A mine is useful only when its output reaches somewhere it can be processed or used.

Human population and trained personnel are limited operational resources. People are recruited and trained on Earth, then assigned to roles such as pilot, transport operator, or crew member. Recruitment, training, assignment, and availability still need rules.

The existing development notes describe separate strategic time controls and normal-time battles; see [Decisions](DECISIONS.md). The current serialized clock values need reconciliation before they can be treated as a stable contract.

## Player experience

The player should be able to move between a readable Solar System overview and more local views, understand the shape and movement of large swarms, inspect objects, and switch between ordinary gameplay and information-focused views. The interface should help answer questions about units, resources, logistics, and strategic regions without hiding the scale of the conflict.

World scale, camera levels, navigation, and interface direction are not finalized. See [Art Guide](ART_GUIDE.md) and [Open Questions](OPEN_QUESTIONS.md).
