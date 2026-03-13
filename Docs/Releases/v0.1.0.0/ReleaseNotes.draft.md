# v0.1.0.0 Release Notes (draft)

Unified draft for GitHub, itch.io, and Patreon. Adjust tone and length per channel.

---

## Summary

MythicWorldGen `v0.1.0.0` is the first alpha release. This build focuses on a single usable slice: **SurfaceView**—rendering world-surface data onto a 3D globe for preview, inspection, and debugging.

**Included**

- SurfaceView subsystem: accept structured surface data, validate it, and render on a 3D sphere
- `SurfaceDataPackage` data contract and validation
- Godot texture pipeline (layer arrays → Image → ImageTexture → ShaderMaterial)
- Beauty and debug render modes
- 2D debug preview and globe preview
- Equirectangular support; land, liquid, surface class, and river treatment

**Not yet included**

- Cosmology dossier generation (deferred to a later release, TBA)
- Species/contact generation, historical simulation, settlement and conflict generation
- Compatibility packs, localization beyond English, web builds

---

## Run instructions

**Windows**

1. Extract the portable archive.
2. Run `MythicWorldGen.exe`.
3. Generated exports are written to the app user directory.

**Linux**

1. Extract the portable archive.
2. Mark the executable as runnable if required.
3. Run the packaged binary from the extracted folder.

**Included in the download**

- Application build
- README and short release notes
- License notices

---

## GitHub release (short)

MythicWorldGen v0.1.0.0 – SurfaceView Alpha. First alpha: render world-surface data on a 3D globe with beauty and debug modes. Portable Windows and Linux builds. Cosmology and other generators deferred to later releases.

---

## itch.io (store / page copy)

MythicWorldGen is a procedural fantasy worldbuilding tool focused on causally coherent mythic settings rather than surface randomization.

This alpha ships one polished slice: **SurfaceView**—load or generate world-surface data, validate it, and render it on a 3D globe with beauty and debug modes for preview and inspection.

Included: Windows and Linux portable builds, SurfaceView globe and 2D debug preview, release notes and usage docs.

---

## Patreon (announcement draft)

MythicWorldGen alpha v0.1.0.0 is here. This build delivers **SurfaceView**: you can feed it structured world-surface data and see it rendered on a 3D globe with both beauty and debug views. It’s the first vertical slice on the way to the full worldbuilding pipeline—cosmology, species, history, and the rest are coming in later releases. Windows and Linux portable builds are in the release; if you’re supporting the project, thank you. Feedback and bug reports welcome.
