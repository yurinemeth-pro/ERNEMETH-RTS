# Open Questions

These questions affect game rules, map structure, or technical choices. Do not assign final values without the owner's direction. Work can proceed on independent prototypes while a value is open, provided the assumption is labeled and easy to change.

## World scale and navigation

- What should one world unit represent, and how will that relate to compressed astronomical distances?
- How should planets, moons, spacecraft, and orbital regions compare in world space and on screen?
- How are orbital regions and local quadrants defined? Are quadrants a navigation aid, a strategic sector, or both?
- How does the player travel between Solar System regions and then navigate locally?
- How should camera zoom affect selection tolerance, labels, unit representation, and the transition between overview and local control?
- The Neptune prototype now keeps entities at fixed world size and switches their visuals by projected pixel size. Which final thresholds and minimum screen sizes should be used across target resolutions and for other entity classes?
- How should physical distance map to travel time, and how do propulsion, routes, and time controls affect it?
- Should later campaign travel use a physically calculated gravity-assist route? The current Voyager intro now bends a cinematic spline with softened gravity-like deflection and planetary orbital direction, but it has no planetary masses, launch velocity, or launch epoch and is not a physical solver.

## Units, carriers, and combat

- What are the operational roles and size classes for human and alien units?
- Which carrier classes exist, and what are their capacities, launch/recovery rules, repair abilities, and crew requirements? Current fighter/medium capacity figures are examples, not balance decisions.
- What orders, targeting rules, defenses, damage, retreat, and loss conditions define a combat encounter?
- How do battles relate to the continuously advancing strategic simulation?
- How should tactical victories, defeats, and retreats affect campaign and Free Mode state?

## Alien coordination

- What information does a pheromone trail store, how does it spread and decay, and how do different alien types respond to it?
- What decisions can a queen or other coordinating entity influence, and what happens to a swarm when that entity is disrupted?
- How do exploration, resource discovery, colony growth, opportunistic attacks, and large coordinated attacks compete for worker units?
- Which alien behaviors should remain active when groups are represented or simulated at lower detail?

## Economy and people

- Which resources are required for construction, repairs, fuel, and research, and which are consumed continuously?
- Which T1–T4 groupings in the fluxogram are hard eligibility rules, and how do the listed resources map to extraction buildings?
- Where are mining, storage, refining, production, and delivery facilities placed and connected?
- What transport classes and local handling systems move resources, and how does capacity constrain logistics?
- How are population, recruitment, training duration, skill, crew assignment, casualties, and replacement handled?
- What values replace each training “X”, and how should the 24-to-20 cohort change and the final “Soldiers” versus “Pilots” labels be reconciled?
- What does meaningful construction and delivery time feel like at each map scale?

## Campaign and modes

- What are the key objectives, failure states, branching choices, and optional tasks in each campaign beat?
- How does player action in Free Mode prevent, delay, or reshape campaign events?
- What scenario, difficulty, save, and starting-condition choices distinguish the two modes?
- Which campaign events must be deterministic or authored, and which can emerge from the simulation?

## Technical baseline and scale

- Which Unity and URP package versions should be supported, and what is the intended rendering-pipeline configuration for clean checkouts?
- What are the final failure conditions and campaign consequences for the Neptune mission, and how does the data capsule's journey affect the Solar System campaign state?
- What hardware, frame-time budget, resolution, and minimum quality define performance success?
- What is the acceptable simulation decision cadence at each distance and for each entity type?
- Which lower-cost representation should aggregate very large groups while preserving strategic intent?

## Visual direction and interface

- Which final menu artwork, visual-identity assets, and high-contrast warning palette should extend the current portfolio-inspired interface?
- How should human units, alien castes, damage, ownership, and status read at each zoom level?
- Which gameplay overlays are essential, and how does the player switch, combine, or compare them?
- Which interface elements should remain visible in a far Solar System view, and which belong in object inspection?
