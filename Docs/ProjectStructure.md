# Project Structure

## Top Level

- `src/app/` Godot scenes, navigation, and UI
- `src/services/` persistence and future pack-loading services
- `src/domain/` deterministic logic and neutral contracts
- `Tests/` C# suites and harness launchers
- `Docs/` product and workflow documentation
- `Sources/` research workflow and bibliography
- `Concepts/` prototypes not yet folded into main
- `Schemas/` neutral schema definitions
- `Content/` first-party content packs
- `Compatibility/` modular ruleset-specific packs

## Current App Slice

- `src/app/MainApp.tscn` root scene
- `src/app/WelcomeScreen.tscn` initial navigation screen
- `src/app/world_workbench/WorldWorkbench.tscn` cosmology dossier generate/review/export workflow

## Current Domain Contracts and Generation

- `rng/` deterministic random source wrapper
- `constants/` version identifiers
- `world/` world spec, profile, provenance, and generator interfaces
- `cosmology/` dossier types, archetype catalog, and deterministic generator
- `species/`, `culture/`, `contact/`, `history/`, `settlement/`, `conflict/` deferred or skeletal profiles
- `export/` neutral export contracts

## Current Services

- `persistence/` JSON-friendly provenance manifest scaffolding
- `export/` Markdown/JSON export services and file writing

## Research Notes

- `Sources/ResearchMap.md` links research domains to generator layers and author-facing outputs.
- `Sources/AnnotatedBibliography.md` stores starter references and future annotations.

## Release Assets

- `Content/Samples/CosmologyDossiers/` contains bundled sample outputs and golden-master references.
- `Docs/Releases/v0.1.0.0/` contains scope, export, provenance, influence, and release-copy drafts.
- `Scripts/BuildRelease.ps1` and `export_presets.cfg` provide release packaging scaffolding.

## Tests

- `Tests/Framework/` lightweight C# test framework for headless and interactive runs
- `Tests/Unit/` deterministic and serialization tests
- `Tests/Integration/` app boot and scene-loading tests
- `Tests/TestRegistry.cs` suite manifest used by both launch paths
