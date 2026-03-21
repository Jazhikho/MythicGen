# v0.1.0.0 Release Scope

## What This Release Is

`v0.1.0.0` is the **SurfaceView vertical slice**. It is a single end-to-end slice for early adopters:

- **User controls**: seed and world parameters (e.g. hydrology, climate, landmass) to deterministically build the world
- **World generation**: deterministic production of a high-detail fantasy world map from seed and parameters
- **Feature-detection pipeline**: analyzes the generated map and detects planet features (continents, coastlines, rivers, etc.)
- **Shader/GLSL-building pipeline**: produces the shading for the globe from feature and world data
- **Display**: stable data contract (`SurfaceDataPackage`), validation, Godot texture pipeline, 3D globe and 2D debug preview
- Beauty and debug render modes; equirectangular support; land/liquid/surface class/river treatment
- **App entry**: Welcome screen exposes only “SurfaceView Preview”; cosmology workbench is not in the v0.1 UI
- **Params and Generate**: Seed, resolution (low/medium/high/ultra), and land fraction; “Generate World” runs the full pipeline and displays the result on the globe and 2D debug panel

See Design Document Section 9.1 (SurfaceView) for full spec.

## Acceptance Criteria

- [ ] **Build**: `dotnet build MythicWorldGen.sln` succeeds with zero errors and zero warnings.
- [ ] **Editor**: Godot 4.6.1 opens the project without script or scene errors.
- [ ] **Welcome**: Main menu shows only “SurfaceView Preview” and “Quit” (no cosmology workbench). “Credits” button is present and opens a credits dialog.
- [ ] **Params**: SurfaceView Preview screen shows Seed, Resolution (Low/Medium/High/Ultra), and Land % controls.
- [ ] **Generate**: “Generate World” runs the pipeline; globe and 2D debug panel update with the generated map. Same seed + same params produce the same result (determinism).
- [ ] **Display**: Globe renders in Beauty mode with land/liquid/surface class; mode can be switched to Debug and Analysis. 2D debug preview shows layer content.
- [ ] **Headless tests**: All registered C# tests pass when run via `godot-mono --path . --headless --script res://Tests/RunTestsHeadless.gd`.
- [ ] **Credits**: Credits dialog attributes Cursor and Codex as AI development assistants and attributes the application icon per Assets.md.

## What This Release Is Not

- not the Cosmology Dossier Alpha (cosmology generation **completely deferred** to a later release, TBA)
- not species, history, or settlement generation
- not a compatibility-pack release
- not LOD, terrain streaming, or local planetary traversal

## Deferred to Later Releases

- **Cosmology dossier generation** (deterministic cosmology, soul models, sacred geography, dossier export): deferred to a release TBA.
- **v0.2** will focus on model infrastructure for **ASCOPE/PMESII-PT** analysis (see Roadmap).

## Release Targets

- Windows desktop portable archive
- Linux desktop portable archive
- GitHub Releases
- itch.io page with the same portable builds and docs
