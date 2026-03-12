# MythicWorldGen

MythicWorldGen is a procedural fantasy worldbuilding platform built with Godot 4.6.1 and a C#-first codebase. It is structured after StarGen's repo discipline while targeting mythic cosmology, anthropological realism, interspecies dynamics, and licensing-aware export boundaries.

## Status

The Cosmology Dossier Alpha slice is in place. The repository currently provides:

- A Godot 4.6.1 + C# cosmology dossier workflow
- Deterministic dossier generation for three curated archetypes
- Neutral JSON and writer-facing Markdown export
- Bundled sample dossiers and golden-master tests
- Release docs, schema notes, and packaging scaffolding
- A structured research map for scholarship and fantasy craft inputs

This is still pre-release work. The app version has not yet been bumped to `v0.1.0.0`.

## Runtime

- Godot .NET `4.6.1`
- .NET SDK `9.0.311` installed locally
- Local Godot shim: `C:\Users\chris\scoop\shims\godot-mono.exe`

## Commands

Build the solution:

```powershell
dotnet build MythicWorldGen.sln
```

Run the app:

```powershell
godot-mono.exe --path .
```

Run the headless test harness:

```powershell
godot-mono.exe --path . --headless --script res://Tests/RunTestsHeadless.gd
```

## Structure

- `src/domain/` pure logic and neutral cosmology/world-generation contracts
- `src/services/` persistence, export, manifests, and future pack-discovery services
- `src/app/` Godot scenes, navigation, and the cosmology dossier workbench
- `Schemas/` ruleset-agnostic neutral schemas
- `Content/` first-party content packs and templates
- `Compatibility/` ruleset-specific adapters and export packs
- `Docs/` roadmap, workflow, structure, and product vision
- `Sources/` anthropology, mythology, history, and comparative religion research workflow
- `Tests/` C# suites plus GDScript launchers
- `Content/Samples/` canonical sample dossier outputs for release evaluation

## License Boundaries

- Engine code is licensed under the root [LICENSE](LICENSE).
- Neutral schemas, first-party content, and compatibility packs are intentionally separated so they can evolve under distinct licenses and attribution rules.
- Generated outputs should carry provenance and attribution metadata once export flows exist.

See [AGENTS.md](AGENTS.md), [Docs/Workflow.md](Docs/Workflow.md), and [Docs/Roadmap.md](Docs/Roadmap.md).
