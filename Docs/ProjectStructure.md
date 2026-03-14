# Project Structure

## Purpose

This document reflects the **current** project layout so contributors can find where things are without digging through the repo. For target architecture and future layout, see Design Document Section 9 and the notes below.

**Platform**: Godot-first (Resources, `res://`, `addons/mythic_gen/`, `user://`). A Unity editor plugin is a future goal; Core and neutral schemas are the reuse boundary. See Design Document Section 9.10.

---

## Current Layout (reference)

### Root

- `README.md` — project overview, commands, structure summary
- `AGENTS.md` — working agreement, workflow, build/test, AI use and provenance logging
- `AI-Use-Statement.md` — full AI use policy
- `VERSION.md` — version history and change notes
- `MythicWorldGen.sln`, `MythicWorldGen.csproj`, `project.godot` — solution and project files
- `export_presets.cfg` — Godot export presets

### Source and tests

- `src/` — application and domain code
  - `src/domain/` — pure logic and neutral contracts (cosmology, world, rng, export, surface, etc.)
  - `src/services/` — persistence, export, manifests
  - `src/app/` — Godot scenes, navigation, workbench UI, surface preview (SurfaceTextureBuilder, SurfaceGlobePreviewNode, SurfaceDebugPreviewNode), surface_preview (SurfacePreview screen)
- `Tests/` — C# test suites and GDScript headless harness (`RunTestsHeadless.gd`, `TestRegistry.cs`)

### Content and data

- `Content/` — first-party content and samples (e.g. `Content/Samples/CosmologyDossiers/`; CosmologyDossier review deferred)
- `Schemas/` — ruleset-agnostic neutral schemas
- `Compatibility/` — ruleset-specific adapters and export packs (modular)
- `Sources/` — research workflow: `ResearchMap.md`, `AnnotatedBibliography.md`, `SourceReviewProcedure.md`
- `Concepts/` — prototypes not yet folded into main

### Docs and scripts

- `Docs/` — product and workflow documentation
  - `DesignDocument.md` — vision, World Model, technical architecture, SurfaceView spec (Section 9.1), Annex A (StarGen)
  - `ProjectStructure.md` — this document
  - `Roadmap.md` — version focus, efforts, gates
  - `AI-Assistance-Log.md` — record of significant AI-assisted artifacts
  - `Releases/v0.1.0.0/` — release scope, release notes draft
- `Scripts/` — build and release automation (e.g. `BuildRelease.ps1`)
- `.github/` — CI workflows

### User data (runtime)

- `user://mythic_gen/` — saves, imported packs, exports, logs (distinct from `res://`)

---

## Target layout (summary)

Migration to the full target structure is a separate effort. The target uses `MythicGen/Core/`, `MythicGen/Resources/`, `MythicGen/Data/`, `MythicGen/Scenes/`, `MythicGen/Tests/`, and `addons/mythic_gen/` for the editor plugin. Dependency rule: `app → services → domain`; domain must not depend on Godot Nodes, SceneTree, or file I/O. Details: Design Document Section 9 and AGENTS.md.

---

## Notes

- **Resources vs JSON**: Resources (`.tres`) are the primary authoring format for first-party content in the Godot build. JSON is for external pack interchange and user-managed packs under `user://`.
- **Editor plugin**: `addons/mythic_gen/` (when present) provides authoring workflows; C# addons must be built with the project before enabling.
- **Licensing**: `Schemas/` is ruleset-agnostic; `Content/` is first-party; `Compatibility/` is modular and system-specific. Core must not embed proprietary lore from compatibility targets.
