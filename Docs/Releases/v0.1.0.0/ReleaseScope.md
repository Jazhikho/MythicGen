# v0.1.0.0 Release Scope

## What This Release Is

`v0.1.0.0` is the **SurfaceView vertical slice**. It is a single vertical slice for early adopters:

- SurfaceView subsystem: render world-surface data onto a 3D globe
- Stable data contract (`SurfaceDataPackage`) and validation
- Godot texture pipeline and shader-based rendering
- Beauty and debug render modes
- 2D debug preview and globe preview
- Equirectangular surface support, land/liquid/surface class/river treatment

See Design Document Section 26 (SurfaceView Design Document) for full spec.

## What This Release Is Not

- not a full world simulator or generator
- not the Cosmology Dossier Alpha (cosmology generation deferred to a later release, TBA)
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
