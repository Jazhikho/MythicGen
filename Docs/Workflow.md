# Workflow

## Branching

- Default branch: `main`
- Post-bootstrap implementation branches: `codex/<effort-slug>`
- Keep each branch focused on one effort or one tightly related change set

## Versioning

- Feature work increments `0.0.1`
- Bug fixes increment `0.0.0.1`
- Refactors increment `0.1` and reset lower fields
- Record every change in `VERSION.md`

## Build and Test

Build:

```powershell
dotnet build MythicWorldGen.sln
```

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

## Documentation Rules

- Update docs before commit.
- Keep public contracts described in docs when they change.
- Keep roadmap effort alignment explicit for non-trivial changes.

## Testing Rules

- Non-trivial logic requires tests.
- Generator work requires determinism coverage.
- Scene-level flows require integration coverage.
- Keep `Tests/TestRegistry.cs` current.
- Keep sample dossiers in `Content/Samples/` aligned with their golden-master tests.

## Licensing Rules

- Core engine code is MIT-licensed unless explicitly noted otherwise.
- Schema, content, and compatibility licensing must remain separable.
- Do not merge proprietary compatibility assumptions into neutral world data.
