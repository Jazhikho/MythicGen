# MythicWorldGen Roadmap

Godot 4.6.1 | C#-first runtime | deterministic generation | license-aware worldbuilding

## Overview

Work is organized as efforts. Contributors pick an effort and keep implementation aligned with deterministic generation, neutral schemas, clear provenance, and visible licensing boundaries.

## Current Slice

The repo now includes a pre-release **Cosmology Dossier Alpha** implementation in main. Remaining work before `v0.1.0.0` is release engineering, documentation polish, export verification, and any final quality fixes discovered during release rehearsal.

## Definition of Done

- `dotnet build MythicWorldGen.sln` passes
- Godot opens `project.godot` without script errors
- relevant automated tests pass
- docs and `VERSION.md` are updated
- new public contracts are documented

## Efforts

| Order | Name | Summary | Gates |
|------:|------|---------|-------|
| 1 | Bootstrap and workflow | Establish repo layout, runtime shell, docs, tests, and license boundaries. | — |
| 2 | Research corpus and design references | Build the project's working bibliography and map scholarly and craft sources to generator subsystems and author-facing outputs. | Bootstrap and workflow |
| 3 | World foundations | Define neutral world schema, provenance, and deterministic generator contracts. | Bootstrap and workflow; Research corpus and design references |
| 4 | Cosmology engine | Generate cosmology, soul models, sacred geography, and metaphysical constraints. | World foundations; Research corpus and design references |
| 5 | Species and interspecies contact | Model species origins, constraints, coexistence, friction, and contact outcomes. | World foundations; Research corpus and design references |
| 6 | History, settlement, and conflict generation | Layer migrations, memory, settlements, institutions, and structural conflicts. | Cosmology engine; Species and interspecies contact |
| 7 | Translation and export layers | Map neutral world data to system-neutral packets and modular compatibility exports. | World foundations |
| 8 | UI workbench and authoring tools | Build the editor-facing workflow for browsing, configuring, and exporting generated worlds. | World foundations |

## Notes

- New work should fit an effort. If not, add a new effort before implementation.
- Prototypes belong in `Concepts/` until they satisfy migration gates.
- Compatibility work must remain modular and should not leak proprietary setting identity into core code or schemas.
- Research should include both scholarship and clearly-labeled craft heuristics when those improve author-facing usefulness.
