# MythicWorldGen

MythicWorldGen is a procedural fantasy worldbuilding platform built with Godot 4.6.1 and a C#-first codebase. It targets mythic cosmology, anthropological realism, interspecies dynamics, and licensing-aware export boundaries. The current delivery is a **Godot editor tool and standalone app**; the core generation logic is kept engine-agnostic with a view to a **future Unity plugin**.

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

See [AGENTS.md](AGENTS.md) and [Docs/Roadmap.md](Docs/Roadmap.md).
