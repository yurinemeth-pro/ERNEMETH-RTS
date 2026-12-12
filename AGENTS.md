# Working on ERNEMETH-RTS

## Project

ERNEMETH-RTS is a Unity 6 project for a large-scale, top-down Solar System RTS. The owner directs the game's design and intended behavior. Help translate that direction into clear specifications and maintainable implementation.

## Documentation map

- [Game design](Docs/GAME_DESIGN.md) is the current concept for play, factions, modes, and campaign.
- [Architecture](Docs/ARCHITECTURE.md) describes system boundaries and the intended technical direction.
- [Roadmap](Docs/ROADMAP.md) records the proposed implementation order and dependencies.
- [Decisions](Docs/DECISIONS.md) records confirmed choices and recommendations awaiting review.
- [Art guide](Docs/ART_GUIDE.md) records visual direction and pending references.
- [Performance](Docs/PERFORMANCE.md) records targets, static risks, and the measurement plan.
- [Open questions](Docs/OPEN_QUESTIONS.md) lists decisions that need the owner's input.
- [Project audit](Docs/PROJECT_AUDIT.md) captures the read-only technical baseline and its limits.
- `Docs/DEVLOG.md` is historical session context. Treat its implementation notes and TODOs as claims to recheck against current files.

When documents differ, follow the latest explicit direction from the owner for design, then update the relevant durable document. Do not copy the full design into this file.

## Working conventions

- Use clear, consistent English names for code and technical documentation. Preserve the language and historical content of existing notes unless asked to rewrite them.
- Inspect the affected scripts, scenes, assets, project settings, and Git status before making changes. A script's presence alone does not prove that a feature works.
- Keep observed facts, static inferences, runtime-verified behavior, recommendations, and planned work clearly distinguished.
- Preserve existing work. Do not discard uncommitted changes, run destructive Git operations, or delete or move scenes, assets, prefabs, or packages without explicit authorization.
- Keep scene responsibilities clear. Development and performance scenes may remain useful; do not let them enter the main game flow accidentally.
- Avoid large coupled scripts, abstractions without a concrete need, and new packages without explaining their purpose and impact.
- Ask the owner before fixing unresolved game-design values such as world scale, travel timing, unit capacity, or campaign outcomes. Do not make those values up.
- For broad code changes, first describe the inspected baseline and a scoped implementation plan. Explain significant architectural choices in accessible language and list affected files and systems.
- Keep documentation current when a design decision or implementation changes. Summarize what changed and how it was checked; state clearly when the Unity Editor, compilation, build, or Play Mode was not used.

## Preservation and scope

The Unity project and Git history contain work that may not be represented by the current main scenes. Preserve the recovery scenes and the experimental enemy prototype unless the owner explicitly asks otherwise. Do not alter runtime code, scenes, assets, packages, or Unity settings for documentation-only work.
