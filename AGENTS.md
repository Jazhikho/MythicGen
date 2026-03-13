# MythicWorldGen Working Agreement

## What We Are Building

MythicWorldGen is a deterministic procedural fantasy worldbuilding platform for mythic cosmology, species formation, anthropological realism, interspecies dynamics, historical layering, and ruleset-portable exports.

Bootstrap is complete when the repository:

- opens in Godot .NET 4.6.1
- builds with `dotnet build MythicWorldGen.sln`
- runs the headless test harness
- keeps license boundaries and workflow rules visible from day one

## Dependency and Naming Rules

- **Dependency**: `app → services → domain` where applicable. **Domain must not depend on Godot Nodes, SceneTree, or file I/O.** Editor plugin may depend on Core and Resources. Resources are the primary authoring format for first-party content under `res://MythicGen/Data/Models/`. JSON is used for external pack interchange under `user://mythic_gen/`.
- **Prose**: **MythicWorldGen**. **Addon/code slug**: `mythic_gen`.
- **Platform**: Godot editor tool and standalone app today; Core/domain is engine-agnostic for future reuse. Full strategy: Design Document Section 9.10 and `Docs/ProjectStructure.md`.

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
- **Versioning** (record every change in `VERSION.md`): feature work increments `0.0.1` and reset lower fields; bug fixes and document only changes `0.0.0.1`; refactors `0.1` and reset lower fields. **Commit the repository when updating VERSION.md** so version history and code stay in sync.

## Build and Test

Build:

```powershell
dotnet build MythicWorldGen.sln
```

**Note**: Editor plugins (addons) require a build before enabling in the editor. C# addons must be built with the project.

Run app:

```powershell
godot-mono.exe --path .
```

Run headless tests:

```powershell
godot-mono.exe --path . --headless --script res://Tests/RunTestsHeadless.gd
```

Draft release packaging:

```powershell
.\Scripts\BuildRelease.ps1
```

**User data**: Saves, imported packs, and exports live under `user://mythic_gen/` and are distinct from `res://` project content.

## Documentation Rules

- Update affected docs before commit.
- Keep public contracts described in docs when they change.
- Keep roadmap effort alignment explicit for non-trivial changes.
- **Doc ownership**: `Docs/DesignDocument.md` = product vision, World Model, technical architecture (Section 9), platform strategy. `Docs/ProjectStructure.md` = current and target folder layout, engine-specific paths. `Docs/Roadmap.md` = efforts, gates, version focus. Avoid duplicating layout or effort lists; use cross-references.

## AI Use and Provenance Logging

AI is permitted as an assistive tool within a human-led workflow. It must not replace authorship, judgment, source verification, bias review, licensing review, or release approval.

**Required chain for AI-assisted output**: Human task definition → AI assistance → human review → human revision or integration → validation → human approval.

**Logging**: For each significant AI-assisted artifact, record in `Docs/AI-Assistance-Log.md`: date; tool or model used; task purpose; input materials used; what AI produced; what the user accepted, rejected, or changed; validation method used; final approver. See `AI-Use-Statement.md` for full policy.

**Workflow rules**: Do not treat AI as authority for ontology design, culture/species modeling, anthropological realism claims, licensing judgments, or release approval. Do not merge AI-assisted code, docs, or release copy that has not been substantively reviewed and revised, integrated, or tested by a human. AI is not a source—verify any AI-suggested facts, citations, or licensing interpretations against acceptable sources. Before release, review AI-assisted material for hallucinated facts, stereotype drift, protected-setting imitation, and contradictions with project goals; revise or remove if it fails.

## Testing

- All non-trivial logic changes ship with tests.
- Determinism tests are mandatory for generators.
- Integration tests must cover scene boot and key navigation flows.
- Keep the C# test registry current so headless and interactive harnesses run the same suite list.
- Keep sample dossiers in `Content/Samples/` aligned with their golden-master tests where applicable.

## Prototypes

Anything beyond current core scope should start as a prototype under `Concepts/` and only move into the main codebase (currently `src/`; target layout is `MythicGen/` per `Docs/ProjectStructure.md`) after these gates are satisfied:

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
- Core engine code is MIT-licensed unless explicitly noted otherwise. Schema, content, and compatibility licensing must remain separable. Do not merge proprietary compatibility assumptions into neutral world data.

## Release Review

- Final release approval is human-only.
- Before release, review AI-assisted materials per the checks in `AI-Use-Statement.md`; revise or remove any that fail.
