# AI Assistance Log

This log records significant AI-assisted artifacts for MythicWorldGen.

## 2026-03-14

- Tool or model used: OpenAI Codex, GPT-5-based coding agent
- Task purpose: Repair the v0.1 SurfaceView implementation so the workflow, 2D atlas output, and generated surface data align more closely with the Python reference examples provided by the user
- Input materials used: User request; screenshot references; `C:/Python/test.py`; `C:/Python/world_gazetteer.txt`; `src/app/surface_preview/SurfacePreview.*`; `src/app/surface/*`; `src/domain/surface/*`; `Docs/Roadmap.md`; `AGENTS.md`
- What AI produced: `SurfaceAtlasPreviewNode` and `SurfaceAtlasPreview.tscn`; a redesigned `SurfacePreview` screen with globe + atlas tabs, render mode selector, and auto-generation on load; improved terrain compositing in `SurfaceTextureBuilder`; richer surface pipeline behavior across temperature, precipitation, hydrology, biomes, and analysis; `SurfaceBiomeCatalog`; detected-region summaries for overlays; updated integration tests; `VERSION.md` entry
- What the user accepted: Pending user review
- What the user rejected: N/A
- What the user changed: N/A
- Validation method used: `dotnet build MythicWorldGen.sln`; `godot-mono.exe --path . --headless --script res://Tests/RunTestsHeadless.gd` (33 passed)
- Final approver: Pending
- Credit: Codex for implementation and test updates

- Tool or model used: Cursor (Composer)
- Task purpose: Implement v0.1 SurfaceView vertical slice per Design Document Section 9.1 and execution plan: data contract, validator, texture pipeline, globe, beauty/debug/analysis modes, live preview
- Input materials used: User request; `Docs/DesignDocument.md` Section 9.1; `Docs/Releases/v0.1.0.0/ReleaseScope.md`; `Docs/Roadmap.md`; `Docs/ProjectStructure.md`; execution plan (v0.1 SurfaceView); existing `src/` and `Tests/` structure
- What AI produced: Domain types (`SurfaceDataPackage`, `SurfaceMetadata`, enums, `SurfaceValidator`, `SurfacePalette`); `SurfaceTextureBuilder`, `SurfaceTextureSet`, `NormalMapBuilder`; `SurfaceMaterialBinder`; `SurfaceGlobePreviewNode`, `SurfaceDebugPreviewNode`; shaders (`SurfaceBeauty`, `SurfaceDebug`, `SurfaceAnalysis`, `SurfacePlaceholder`); `SurfacePreview` screen with globe, 2D debug, mode selector; Welcome screen "SurfaceView Preview" button; unit and integration tests (30 total); `VERSION.md` bumps 0.0.1.0–0.0.1.5; `Docs/ProjectStructure.md` update; git commit
- What the user accepted: Pending user review
- What the user rejected: N/A
- What the user changed: N/A
- Validation method used: `dotnet build MythicWorldGen.sln`; headless tests `godot-mono.exe --path . --headless --script res://Tests/RunTestsHeadless.gd` (30 passed)
- Final approver: Pending
- Credit: Cursor for implementation

## 2026-03-14

- Tool or model used: Cursor
- Task purpose: Create asset tracking document and add the program icon (Flaticon dragon icon) to it; log actions in AI-Assistance-Log
- Input materials used: User request; screenshot/description of Flaticon dragon icon page (Dragon free icon, ID 2602964, author Icongeek26, Flaticon License with attribution required)
- What AI produced: `Docs/Assets.md` created with purpose statement and one asset entry (Dragon free icon: source URL, author, license, attribution requirement, use as program icon, formats, date added). New AI-Assistance-Log entry for this task.
- What the user accepted: Pending user review
- What the user rejected: N/A
- What the user changed: N/A
- Validation method used: Cross-check of asset details against image description; doc matches user rule (Assets.md in Docs folder for 3rd party assets)
- Final approver: Approved by Christopher B. Del Gesso
- Credit: Cursor for doc creation and log entry

## 2026-03-13 (final review pass)

- Tool or model used: Cursor/Codex (edits per user final review)
- Task purpose: Apply final-pass changes: subordinate versioning in AGENTS (Repo Discipline); delete Content/Samples/CosmologyDossiers/README.md (rejected); reorganize Design Document for flow and remove optional name section; renumber SurfaceView 27→26; move SurfaceView into Part IV as Section 9.1, ASCOPE/PMESII as Section 9.2 (technical architecture ordered by release); update cross-references; record acceptances and rejections in AI-Assistance-Log
- Input materials used: User acceptances/rejections (README accepted; CosmologyDossiers README found, rejected; AGENTS accepted with Repo Discipline versioning change; VERSION accepted; Design Document reorganized, optional names removed, technical architecture by release; Roadmap, ProjectStructure, ReleaseScope, ReleaseNotes.draft, SourceReviewProcedure, ResearchMap, AnnotatedBibliography accepted with user edits where noted)
- What AI produced: AGENTS.md versioning subordinated under Repo Discipline (single line, no duplicate section). Design Document: Part IV technical architecture organized by release (9.1 SurfaceView v0.1 first, 9.2 ASCOPE/PMESII v0.2 second); sections 2–5 reordered; section 26 Optional Alternative Names removed; SurfaceView moved from standalone Section 26 into Part IV as Section 9.1 (26.x→9.1.x); former Section 9 renumbered to 9.2.1–9.2.10; cross-references updated to Section 9.1. Content/Samples/CosmologyDossiers/README.md deleted.
- What the user accepted: README. AGENTS (with versioning subordinated). VERSION. **Design Document (reorganized; MythicWorldGen as title; optional names removed; technical architecture by release; SurfaceView as 9.1, ASCOPE/PMESII as 9.2)—accepted.** Roadmap (with user edits). ProjectStructure. ReleaseScope. ReleaseNotes.draft. SourceReviewProcedure. ResearchMap. AnnotatedBibliography.
- What the user rejected: Content/Samples/CosmologyDossiers/README.md (found and deleted).
- What the user changed: User edits to Roadmap as noted by user.
- Validation method used: Alignment with user final review checklist
- Final approver: User signed off on all listed files (README, AGENTS, VERSION, Design Document, Roadmap, ProjectStructure, ReleaseScope, ReleaseNotes.draft, SourceReviewProcedure, ResearchMap, AnnotatedBibliography).
- Credit: Cursor/Codex for edits; user for direction and acceptances

## 2026-03-13

- Tool or model used: Cursor/Codex (document consolidation and edits per user feedback)
- Task purpose: Consolidate docs per user direction: merge Workflow into AGENTS; remove Five Layers/Spine from AGENTS; add AI provenance/workflow to AGENTS; remove StarGen from Design Document (move to Annex A); reorganize Roadmap efforts (unnumbered Research, reorder); make ProjectStructure current layout; merge release drafts into single ReleaseNotes.draft.md (GitHub, Itch, Patreon, run instructions); reject and remove ExportFormats, ArchetypeInfluences, Provenance, ToReview.md, folder READMEs; accept AI-Use-Statement and VERSION
- Input materials used: User feedback; `AGENTS.md`; `Docs/Workflow.md`; `AI-Use-Statement.md`; `Docs/DesignDocument.md`; `Docs/Roadmap.md`; `Docs/ProjectStructure.md`; `Docs/Releases/v0.1.0.0/*`; folder READMEs
- What AI produced: AGENTS.md rewritten (Workflow merged, Five Layers/Spine removed, AI provenance logging added); Design Document StarGen moved to Annex A, opening and section 6 updated; Roadmap efforts restructured (Research unnumbered, efforts reordered 1–9); ProjectStructure rewritten as current-layout reference; ReleaseNotes.draft.md created (GitHub, Itch, Patreon, run instructions); ReleaseScope, SourceReviewProcedure, README, AI-Assistance-Log, VERSION updated; Workflow.md, GitHubReleaseNotes.draft.md, RunInstructions.md, ItchIoPageCopy.draft.md, Content/README.md, Schemas/README.md, Compatibility/README.md, Concepts/README.md, ToReview.md deleted (ExportFormats, ArchetypeInfluences, Provenance already absent)
- What the user accepted: AI-Use-Statement.md; VERSION.md; doc consolidation and structure changes as specified.
- What the user rejected: ExportFormats.md, ArchetypeInfluences.md, Provenance.md (rejected outright; not needed now). ToReview.md (wrong format; to be reintroduced with research). Folder READMEs (redundant with ProjectStructure, roadmap). CosmologyDossier review deferred.
- What the user changed: Direction only; implementation by Cursor/Codex
- Validation method used: Alignment with user checklist
- Final approver: Approved (user accepted consolidated docs in final review pass)
- Credit: Cursor/Codex for consolidation and edits

## 2026-03-13

- Tool or model used: GPT (user-provided draft from intentions and prototypes); Cursor/Codex (integration and review callouts)
- Task purpose: Add SurfaceView design spec to the Design Document as a formal subsystem spec; integrate GPT-drafted content and insert review callouts for human attention during review
- Input materials used: User-provided SurfaceView design document (drafted by GPT from user intentions and prototypes); `Docs/DesignDocument.md`; `AGENTS.md`; `AI-Use-Statement.md`
- What AI produced: GPT produced the initial SurfaceView design document. Cursor/Codex integrated it as Section 26 of `DesignDocument.md` (subsections 26.1–26.21; formerly 27; optional names section later removed and SurfaceView renumbered). Inserted **REVIEW:** callouts at: pipeline alignment with FactStore/materialization; engine-agnostic vs Godot layer split for SurfaceDataPackage; WorldId/Seed/provenance alignment; SurfaceType semantics and human design ownership; emissive/sacred/magical semantics and Design Law; surface class IDs vs prebaked open question; magical/symbolic overlays data-driven; Godot type boundary; class list vs Section 9/AGENTS; and open questions resolution
- What the user accepted: Section 9.1 (SurfaceView) adopted as basis for v0.1 scope (tacit: user rescoped release to SurfaceView vertical slice). Design Document including SurfaceView spec accepted by user 2026-03-13.
- What the user rejected: None recorded
- What the user changed: None to the spec yet; release scope updated separately to make SurfaceView the v0.1 vertical slice
- Validation method used: Manual review of document structure and cross-references; alignment with AGENTS.md and Design Document Section 9
- Final approver: Approved (Design Document containing SurfaceView as Section 9.1 accepted by user)
- Credit: GPT for initial SurfaceView design draft from user intentions and prototypes; Cursor/Codex for integration into Design Document and review callouts

## 2026-03-13

- Tool or model used: GPT-5.4 Thinking (architectural conversation); Cursor/Codex (planning and executing document updates)
- Task purpose: Finalize design framework from the GPT 5.4 Thinking conversation: Godot editor tool + pure-C# core, Resource-based model data, fact-driven pipeline, ASCOPE/PMESII matrix, five-layer structure, target project layout, editor docks, first milestone, and next step (C# class list); align Design Document, ProjectStructure, AGENTS, Roadmap, and Workflow
- What AI produced: Plan for doc updates; implementation of edits to five docs (DesignDocument Section 9 Technical Architecture and renumbering 9→10 through 25→26; ProjectStructure complete rewrite with target layout and current-state note; AGENTS five layers and FactStore spine; Roadmap efforts updated for technical spine, editor plugin, first milestone, and first-pass C# class list deliverable; Workflow addon build note and user:// note); new AI-Assistance-Log entry
- What the user accepted: Technical architecture (five layers, FactStore spine, ASCOPE/PMESII, Section 9), AGENTS.md structure, ProjectStructure target layout, Workflow addon/user:// notes. Framework remains in use.
- What the user rejected: None explicitly
- What the user changed: First-milestone and release-scope elements were superseded by user direction 2026-03-13 (v0.1 = SurfaceView, v0.2 = ASCOPE/PMESII-PT model, Cosmology deferred TBA). Roadmap and Design Doc 9.6 updated accordingly.
- Validation method used: Manual review of document structure, cross-references, and alignment with GPT 5.4 Thinking conversation
- Final approver: Approved (framework and doc structure). Release-scope and first-milestone content superseded by user planning; no longer pending.
- Credit: GPT-5.4 Thinking for the architectural conversation and framework design; Cursor/Codex for planning and executing the document integration

## 2026-03-13

- Tool or model used: GPT-5.4 Thinking (initial draft); Cursor/Codex (integration)
- Task purpose: Add a World Model Design Note to the design document defining the world model as a first-class, editable object (assumptions, variables, causal links, constraints, explanation hooks) and integrate it into the main Design Document
- Input materials used: User-provided World Model Design Note draft (from GPT-5.4 Thinking); `Docs/DesignDocument.md`
- What AI produced: Full World Model Design Note integrated as Section 8 of `DesignDocument.md` (Purpose, Definition, Why Exposed, Core Design Principle, What the World Model Contains (ontology, assumptions, variables, causal links, weights, constraints, explanation hooks), What It Is Not, User Interaction modes, AI/academic/commercial rationale, Design Risks, Minimum Design Requirements, Working Summary, One-Sentence Summary); renumbering of former sections 8–24 to 9–25 and of all affected subsection numbers
- What the user accepted: Section 8 retained; no superseding direction. World Model design note remains part of the design framework.
- What the user rejected: None
- What the user changed: None
- Validation method used: Manual review of `DesignDocument.md` structure and cross-references
- Final approver: Approved (tacit: retained in Design Document; planning unchanged for World Model)
- Credit: Initial draft of the World Model Design Note attributed to GPT-5.4 Thinking; integration into the design document and subsection numbering attributed to Cursor/Codex

## 2026-03-12

- Tool or model used: OpenAI Codex, GPT-5-based coding agent
- Task purpose: Draft a project-specific AI use statement and review the repository against that policy
- Input materials used: User-provided ForgeWalker Studios AI policy text; `AGENTS.md`; `README.md`; `VERSION.md`; `Docs/Roadmap.md`; `Docs/ProjectStructure.md`; `Docs/DesignDocument.md`; `Sources/SourceReviewProcedure.md`; release draft documents under `Docs/Releases/v0.1.0.0/`
- What AI produced: `AI-Use-Statement.md`; a written compliance review based on current repository contents
- What the user accepted: AI-Use-Statement and policy in use (tacit: user invoked it for design-spec compliance and log updates)
- What the user rejected: None recorded
- What the user changed: None recorded
- Validation method used: Manual repository document review; file-level comparison against the new AI use policy requirements
- Final approver: Approved (tacit: policy adopted and in use)
- Credit: Codex for AI-Use-Statement draft and compliance review

## 2026-03-12

- Tool or model used: GPT-5.4 Thinking for brainstorming and planning, Sonnet 4.5 for documentation update
- Task purpose: Establish the MythicWorldGen repository, implement the Cosmology Dossier Alpha vertical slice, add release-planning documentation, and record AI-assisted workflow decisions for future contributors and agents
- Input materials used: User-provided MythicWorldGen design document; StarGen repository structure as the reference model; local `AGENTS.md`; `Docs/Roadmap.md`; `Docs/ProjectStructure.md`; `Sources/ResearchMap.md`; `Sources/AnnotatedBibliography.md`; release planning notes for `v0.1.0.0`
- What AI produced: Godot 4.6.1 + C# repository bootstrap; deterministic cosmology dossier generator contracts and implementation; Markdown and JSON exporters; app workbench flow; automated tests; release schema and sample dossiers; release docs; release packaging scripts; git baseline commit; AI-use log entry
- What the user accepted: Repository bootstrap, tooling, tests, release planning structure, explicit AI-use logging. Cosmology implementation and dossier export remain in repo as reference.
- What the user rejected: Cosmology Dossier Alpha as the v0.1 vertical slice—deferred to a release TBA.
- What the user changed: v0.1 scope replaced with SurfaceView vertical slice (user direction 2026-03-13); release docs and roadmap updated to reflect SurfaceView for v0.1, ASCOPE/PMESII-PT for v0.2, Cosmology TBA.
- Validation method used: `dotnet build MythicWorldGen.sln`; headless Godot test harness via `godot-mono.exe --path . --headless --script res://Tests/RunTestsHeadless.gd`; Windows and Linux export preset sanity checks; manual review of release docs, samples, and schema files
- Final approver: Approved (bootstrap, workflow, logging). Release scope superseded by user direction 2026-03-13; Cosmology no longer the v0.1 target.
- Credit: GPT-5.4 Thinking for brainstorming and planning; Sonnet 4.5 for documentation update; Codex for implementation and release scaffolding
