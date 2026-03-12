# MythicWorldGen Working Agreement

## What We Are Building

MythicWorldGen is a deterministic procedural fantasy worldbuilding platform for mythic cosmology, species formation, anthropological realism, interspecies dynamics, historical layering, and ruleset-portable exports.

Bootstrap is complete when the repository:

- opens in Godot .NET 4.6.1
- builds with `dotnet build MythicWorldGen.sln`
- runs the headless test harness
- keeps license boundaries and workflow rules visible from day one

## Architecture

### Layers

- `res://src/domain/` pure logic, neutral contracts, deterministic generation inputs and outputs
- `res://src/services/` persistence, manifests, pack discovery, and adapters
- `res://src/app/` scenes, UI, navigation, rendering, and editor-facing tooling

Dependency direction:

```text
app -> services -> domain
```

Domain code must not depend on Godot Nodes, SceneTree APIs, or file I/O.

## Determinism and Provenance

- All randomness flows through an injected seeded RNG wrapper.
- Generators must accept explicit specs and return explicit results.
- Generated outputs must store provenance: seed, generator version, schema version, and source identifiers where applicable.
- No silent fallbacks. Invalid inputs should fail loudly with descriptive exceptions or test failures.

## Repo Discipline

- Default branch is `main`.
- After bootstrap, substantive work happens on short-lived branches named `codex/<effort-slug>`.
- Keep code changes aligned to an effort in `Docs/Roadmap.md`.
- If a requested feature does not fit an active effort, add a new effort before implementing.

## Testing

- All non-trivial logic changes ship with tests.
- Determinism tests are mandatory for generators.
- Integration tests must cover scene boot and key navigation flows.
- Keep the C# test registry current so headless and interactive harnesses run the same suite list.

## Documentation

- Update affected docs before commit.
- Keep `Docs/ProjectStructure.md`, `Docs/Roadmap.md`, and `Docs/Workflow.md` in sync with code changes.
- Record version bumps and change notes in `VERSION.md`.

## Prototypes

Anything beyond current core scope should start as a prototype under `Concepts/` and only move into `src/` after these gates are satisfied:

1. Determinism is demonstrated.
2. Architecture matches `domain/services/app`.
3. No global mutable generation state exists.
4. Tests cover non-trivial logic.
5. Documentation explains purpose and migration path.
6. A fold-in branch proves the prototype can integrate cleanly.

## Licensing Boundaries

- `Schemas/` is ruleset-agnostic source of truth.
- `Content/` is for first-party worldbuilding packs and templates.
- `Compatibility/` contains system-specific mapping packs and must remain modular.
- Core code must not embed proprietary lore from compatibility targets.

