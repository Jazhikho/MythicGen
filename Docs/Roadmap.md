# MythicWorldGen Roadmap

Godot 4.6.1 | C#-first runtime | deterministic generation | license-aware worldbuilding

## Overview

Work is organized as efforts. Contributors pick an effort and keep implementation aligned with deterministic generation, neutral schemas, clear provenance, and visible licensing boundaries.

**First milestone (v0.1)**: SurfaceView vertical slice end-to-end—user seed and world parameters (e.g. hydrology, resolution, land fraction); deterministic world generation (high-detail map); feature-detection pipeline; shader/GLSL-building pipeline; display on 3D globe with beauty and debug modes. Welcome screen offers only SurfaceView Preview; “Generate World” runs the pipeline and shows the result. See Design Document Section 9.1 (SurfaceView). Later milestones: one default model pack, region generator, matrix viewer, trace view, and authoring loop (v0.2+).

## Version Focus

| Version | Focus |
|---------|--------|
| **v0.1** | **SurfaceView** vertical slice: user seed/params → world generation → feature-detection pipeline → shader/GLSL-building pipeline → `SurfaceDataPackage`, validator, texture builder, material binder, 3D globe + 2D debug preview, beauty/debug render modes. |
| **v0.2** | **ASCOPE/PMESII-PT** model infrastructure: analysis matrix types, cell keys, world elements, note entries, and the fact-driven pipeline foundation. |
| **TBA** | **Cosmology** (dossier generation, soul models, sacred geography, Markdown/JSON dossier export). Deferred from v0.1. |

## Current Slice

v0.1.0.0 is scoped to **SurfaceView** as the first shipped vertical slice. Work before release: implement SurfaceView per Section 9.1 (user seed/params, world generation, feature-detection pipeline, shader/GLSL-building pipeline, data contract, validator, texture pipeline, Godot integration, preview), then release engineering, documentation polish, and quality fixes.

The design framework (five layers, FactStore spine, ASCOPE/PMESII matrix, Resource-based model data, editor plugin) is documented in `Docs/DesignDocument.md` Section 9 and `Docs/ProjectStructure.md`. Migration to the target structure proceeds alongside or after the SurfaceView slice.

## Definition of Done

- `dotnet build MythicWorldGen.sln` passes
- Godot opens `project.godot` without script errors
- relevant automated tests pass
- docs and `VERSION.md` are updated
- new public contracts are documented

## Efforts

### Ungated / repo-wide

- **Research** — Build and maintain the project's working bibliography, research map, and design references. Research pertains to the repo as a whole and informs multiple subsystems; it is not gated by or tied to a single numbered effort. Scholarship and craft heuristics should be clearly distinguished; AI is not a source. See `Sources/` and `AI-Use-Statement.md`.

### Numbered efforts

| ID Number | Name | Summary | Gates |
|------:|------|---------|-------|
| 1 | Bootstrap and workflow | Establish repo layout, runtime shell, docs, tests, and license boundaries. | — |
| 2 | SurfaceView (v0.1) | Implement SurfaceView vertical slice: user seed/params, deterministic world generation, feature-detection pipeline, shader/GLSL-building pipeline, SurfaceDataPackage, validator, texture builder, material binder, globe + debug preview, beauty/debug modes. See Design Document Section 9.1 (SurfaceView). | World foundations and technical spine |
| 3 | ASCOPE/PMESII-PT model (v0.2) | Build model infrastructure for ASCOPE/PMESII-PT analysis: matrix types (CellKey, WorldElement, NoteEntry), fact-driven pipeline, materialization pass. | World foundations and technical spine |
| 4 | Cosmology engine (TBA) | Generate cosmology, soul models, sacred geography, and metaphysical constraints using fact-driven pipeline and model Resources. Deferred; release TBA. | World foundations and technical spine |
| 5 | Species and interspecies contact | Model species origins, constraints, coexistence, friction, and contact outcomes using fact-driven pipeline and model Resources. | World foundations and technical spine |
| 6 | History, settlement, and conflict generation | Layer migrations, memory, settlements, institutions, and structural conflicts using fact-driven pipeline and model Resources. | Cosmology engine; Species and interspecies contact |
| 7 | Translation and export layers | Map neutral world data to system-neutral packets and modular compatibility exports. | World foundations and technical spine |
| 8 | Editor plugin and authoring surface | Build Godot `EditorPlugin` under `addons/mythic_gen/` with docks (Model Pack Editor, Rule Trace/Explain, Region Generator, Matrix Viewer), inspector plugins (ModelPack, RuleSet, OptionPool), and import plugins (JSON model packs, external packs). C# addons must be built before enabling. | World foundations and technical spine |

## Notes

- New work should fit an effort. If not, add a new effort before implementation.
- Prototypes belong in `Concepts/` until they satisfy migration gates.
- Compatibility work must remain modular and should not leak proprietary setting identity into core code or schemas.
- **Future delivery**: A Unity editor plugin is intended after the Godot + standalone milestone. Core and schemas are shared; only editor and asset layers are engine-specific. Do not hard-code Godot/Unity APIs in Core.
