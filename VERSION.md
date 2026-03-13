# Version

## Current

- Version: `0.0.0.7`
- Date: `2026-03-13`
- Type: `docs`
- Summary: Document consolidation—Workflow merged into AGENTS; Design Doc StarGen → Annex A; Roadmap/ProjectStructure/release drafts updated; rejected and redundant docs removed.

## History

### 0.0.0.7

- Merged `Docs/Workflow.md` into `AGENTS.md`; deleted `Docs/Workflow.md`. AGENTS.md is the single source for how AI and contributors operate in the repo (workflow, build/test, AI provenance logging, doc ownership, release review).
- Removed Five Layers and Spine from AGENTS.md (v0.2 architecture; detailed in Design Document Section 9). Added AI use and provenance-logging discipline to AGENTS (workflow-focused summary of AI-Use-Statement).
- Design Document: removed StarGen from opening and Section 6; added Annex A (Differentiation from StarGen). Section 6 now points to Annex A.
- Roadmap: Research as unnumbered repo-wide effort; numbered efforts 1–9 reordered (Bootstrap, World foundations, SurfaceView, ASCOPE/PMESII-PT, Cosmology TBA, Species, History, Translation, Editor); removed redundancies.
- ProjectStructure: rewritten to reflect **current** layout (reference); target layout summarized with pointer to Design Doc.
- Release: merged GitHub, Itch, RunInstructions into single `Docs/Releases/v0.1.0.0/ReleaseNotes.draft.md` (GitHub, Itch, Patreon, run instructions); deleted separate draft files.
- Rejected/removed: ExportFormats.md, ArchetypeInfluences.md, Provenance.md (rejected; not needed now). ToReview.md (wrong format; to be reintroduced with research). Content/README.md, Schemas/README.md, Compatibility/README.md, Concepts/README.md (redundant with ProjectStructure, roadmap).
- Updated ReleaseScope (deferred Cosmology note), SourceReviewProcedure (ToReview reference), README (Workflow ref removed, StarGen ref removed), AI-Assistance-Log (Workflow refs, new log entry). AI-Use-Statement and VERSION accepted by user; CosmologyDossier review deferred.

### 0.0.0.6

- Re scoped v0.1.0.0 to **SurfaceView** as the first vertical slice (data contract, validation, texture pipeline, globe + debug preview, beauty/debug modes). Cosmology Dossier Alpha deferred to a release TBA.
- Set **v0.2** focus to **ASCOPE/PMESII-PT** model infrastructure (matrix types, fact-driven pipeline, materialization).
- Updated `Docs/Releases/v0.1.0.0/ReleaseScope.md`, release drafts for SurfaceView.
- Updated `Docs/Roadmap.md` with version focus table (v0.1 SurfaceView, v0.2 ASCOPE/PMESII-PT, Cosmology TBA) and efforts.
- Updated Design Document Section 9.6 (First Milestone) to align with SurfaceView for v0.1 and subsequent milestones.

### 0.0.0.5

- Expanded `Docs/AI-Assistance-Log.md` to record the repository bootstrap, cosmology dossier alpha implementation, release planning, and validation steps.
- Added explicit GPT-5.4 Thinking brainstorming and planning credit alongside Codex implementation attribution.

### 0.0.0.4

- Added a project-specific AI use statement at the repository root.
- Added `Docs/AI-Assistance-Log.md` for significant AI-assisted artifacts.
- Updated contributor workflow and source review rules to require human review, AI provenance logging, and verification of AI-suggested claims.

### 0.0.0.3

- Added a deterministic cosmology dossier generator with cyclical, covenant, and broken/fallen archetypes.
- Replaced the placeholder workbench with a generate/review/export flow.
- Added Markdown and JSON exporters, bundled sample dossiers, and golden-master coverage.
- Added release engineering scaffolding, schema documentation, and release-note drafts for `v0.1.0.0`.

### 0.0.0.2

- Added a structured research map linking scholarship and fantasy craft sources to specific MythicWorldGen subsystems.
- Seeded the bibliography with initial anthropology, religion, memory, polity, and fantasy-theory references.
- Added a roadmap effort for research corpus and design references.

### 0.0.0.1

- Initialized MythicWorldGen as a Godot 4.6.1 + C# project.
- Established `domain/services/app` architecture and license-visible content boundaries.
- Added bootstrap docs, roadmap, workflow, provenance scaffolding, and tests.
