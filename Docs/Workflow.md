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
- Keep `AI-Use-Statement.md` and `Docs/AI-Assistance-Log.md` current when work includes meaningful AI assistance.

## AI-Assisted Work Rules

- AI may assist with bounded support tasks, but human contributors remain responsible for design judgment, source verification, integration, testing, and final approval.
- Significant AI-assisted artifacts must be recorded in `Docs/AI-Assistance-Log.md`.
- AI-assisted work must pass through a human review chain: task definition, AI assistance, human review, human revision or integration, validation, and human approval.
- Do not treat AI output as authority for ontology design, culture or species modeling, anthropological realism claims, licensing judgments, or release approval.
- Do not merge AI-assisted code, docs, release copy, or generated content that has not been substantively reviewed and revised, integrated, or tested by a human.

## Research and Verification Rules

- AI is not a source.
- Any AI-suggested fact, citation, anthropological claim, or licensing interpretation must be verified against acceptable sources before it is relied on in code, docs, research notes, or release materials.
- Keep scholarship, craft heuristics, speculative design inspiration, and AI-generated suggestions clearly distinguished in the research workflow.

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

## Release Review Rules

- Final release approval is human-only.
- Before release, review AI-assisted materials for hallucinated facts, unverifiable citations, stereotype drift, biological determinism disguised as realism, protected-setting imitation, unsupported licensing claims, and contradictions with project goals.
- If an AI-assisted artifact fails that review, revise it further or remove it from the release.
