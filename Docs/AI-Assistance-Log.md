# AI Assistance Log

This log records significant AI-assisted artifacts for MythicWorldGen.

## 2026-03-12

- Tool or model used: OpenAI Codex, GPT-5-based coding agent
- Task purpose: Draft a project-specific AI use statement and review the repository against that policy
- Input materials used: User-provided ForgeWalker Studios AI policy text; `AGENTS.md`; `README.md`; `VERSION.md`; `Docs/Roadmap.md`; `Docs/Workflow.md`; `Docs/ProjectStructure.md`; `Docs/DesignDocument.md`; `Sources/SourceReviewProcedure.md`; release draft documents under `Docs/Releases/v0.1.0.0/`
- What AI produced: `AI-Use-Statement.md`; a written compliance review based on current repository contents
- What the user accepted: Pending user review
- What the user rejected: None recorded yet
- What the user changed: None recorded yet
- Validation method used: Manual repository document review; file-level comparison against the new AI use policy requirements
- Final approver: Pending user approval

- Tool or model used: OpenAI Codex, GPT-5-based coding agent; GPT-5.4 Thinking for brainstorming and planning credit
- Task purpose: Establish the MythicWorldGen repository, implement the Cosmology Dossier Alpha vertical slice, add release-planning documentation, and record AI-assisted workflow decisions for future contributors and agents
- Input materials used: User-provided MythicWorldGen design document; StarGen repository structure as the reference model; local `AGENTS.md`; `Docs/Roadmap.md`; `Docs/Workflow.md`; `Docs/ProjectStructure.md`; `Sources/ResearchMap.md`; `Sources/AnnotatedBibliography.md`; release planning notes for `v0.1.0.0`
- What AI produced: Godot 4.6.1 + C# repository bootstrap; deterministic cosmology dossier generator contracts and implementation; Markdown and JSON exporters; app workbench flow; automated tests; release schema and sample dossiers; release docs; release packaging scripts; git baseline commit; AI-use log entry
- What the user accepted: Repository bootstrap, cosmology dossier alpha implementation, release planning structure, and explicit AI-use logging
- What the user rejected: No separate web release target; no immediate bump to `v0.1.0.0`
- What the user changed: Directed that scholarship and fantasy craft guidance should inform the tool, required release planning before the actual release version change, and requested explicit GPT-5.4 brainstorming credit in the AI-use log
- Validation method used: `dotnet build MythicWorldGen.sln`; headless Godot test harness via `godot-mono.exe --path . --headless --script res://Tests/RunTestsHeadless.gd`; Windows and Linux export preset sanity checks; manual review of release docs, samples, and schema files
- Final approver: User-directed; final release approval remains pending
