# Version

## Current

- Version: `0.0.2.0`
- Date: `2026-03-14`
- Type: `feature`
- Summary: SurfaceView overhaul with atlas review tab, real generated preview on load, richer climate and biome outputs, and improved terrain rendering.

## History

### 0.0.2.0

- Surface pipeline: Temperature, precipitation, hydrology, biome assignment, and analysis stages now track the Python reference more closely with calibrated land temperature, mm/yr precipitation, richer river tracing, percentage-based region detection, and detailed biome classes.
- SurfaceBiomeCatalog: Added centralized biome names and palette so terrain, summaries, atlas layers, and render output share the same biome vocabulary and colors.
- SurfaceTextureBuilder: Upgraded the composited terrain map with hillshade, depth tinting, shoreline brightening, highland tinting, snow blending, and stronger river integration.
- SurfacePreview: Rebuilt the UI around a globe/atlas review workflow, render-mode selector, and structured summary. The screen now generates a real world on load instead of showing the synthetic sample package.
- SurfaceAtlasPreview: Added an atlas-style 2D preview with Terrain & Rivers, Temperature, Precipitation, Biomes, Climate / Moisture, and Detected Regions panels.
- Surface analysis report: Added major-region summaries and atlas label anchors for continent and island overlays.
- Integration tests: Added atlas preview coverage and updated SurfacePreview expectations for generated globe + atlas output.

### 0.0.1.13

- SurfaceBeauty.gdshader: Stronger shading—diffuse 0.25+0.75*NdotL, normal influence 0.85, rim 0.65 so globe reads clearly.
- Single render mode: Removed Render Mode dropdown; globe always uses beauty material; 2D preview shows only composited Map (removed layer picker and extra layers).
- SurfacePreview: Summary shows Resolution (name and W×H) so resolution choice is visible after Generate; removed ModePicker and OnModeSelected.
- SurfaceDebugPreviewNode: Displays only Map texture; LayerPicker removed from scene and script.
- .gitignore: Added *.uid so generated UIDs are not tracked.
- VERSION.md: Renamed "Catch-up" to "Chore" for 0.0.1.12 history entry.
- SurfacePreview UI: Panel StyleBoxFlat (background, left/top border, corner radius); section labels 14px, summary text 13px; separation 12.

### 0.0.1.12

- SurfaceBeauty.gdshader: Equirectangular UV with fract(UV.x) to remove vertical seam; repeat_enable on samplers; pole blend (top/bottom 6%) toward uniform pole color to reduce pinching.
- SurfacePreview: Right panel content wrapped in RightPanelScroll (ScrollContainer) so parameters, summary, and controls scroll when window is short; node paths updated in scene and C#.
- Chore: committed previously uncommitted edits (AI-Assistance-Log, TestScene, program icon, SurfaceGlobePreview and SurfaceMaterialBinder).

### 0.0.1.11

- SurfacePreview: Right panel restructured under single root (MarginContainer + RightVBox). ParamsScroll, Summary, Mode, DebugPreview, Back are siblings in RightVBox so layout and hit-testing are correct. Right panel custom_minimum_size 320px. All node paths updated in scene and C#.

### 0.0.1.10

- SurfaceGlobePreview: GlobePivot node for rotation; mouse drag rotates globe (Y/X). GetMapTexture() for expand view.
- SurfacePreview: "Expand map" button opens a 900×500 window with the composited map; split_offset 720 so globe gets more space; parameters in ScrollContainer with full WorldSpec: radius km, axial tilt, max elev/depth, target continents (0=auto), mountain %, terrain roughness, polar ice (check), avg temp °C, aridity, river density. BuildSpecFromUi reads all and passes to pipeline.

### 0.0.1.9

- SurfaceGlobePreview: camera transform set to identity at (0,0,4) so the sphere is centered in view.
- SurfacePreview: World Summary expanded to match Python prototype—seed, radius, circumference, surface area, grid W×H and cell size, land/water % with target, avg land temp with target, avg land precip (rel), highest point and deepest ocean, and biome breakdown (land) with names and percentages.

### 0.0.1.8

- SurfacePreview: World Summary panel shows continent count, major/minor islands, oceans, seas, lakes, mountain ranges, major rivers, land %, and average land temperature after Generate.
- SurfaceMaterialBinder: displacement_strength set to 0 so the globe renders as a smooth sphere (no height distortion).
- SurfaceGlobePreview: camera distance 2.5 → 4.0 so the full sphere is visible.

### 0.0.1.7

- ReleaseScope: added Acceptance Criteria checklist for v0.1.
- Welcome: Credits button and AcceptDialog attributing Cursor and Codex as AI development assistants; application icon (Dragon free icon by Icongeek26, Flaticon) with link and license.
- SurfaceTextureBuilder: composited Map texture (land/water/river from palette) for 2D debug; SurfaceTextureSet.MapTexture; SurfaceDebugPreviewNode defaults to "Map" layer so 2D preview matches globe.

### 0.0.1.6

- Docs/Assets.md: asset tracking for third-party assets; Dragon free icon (Flaticon, Icongeek26) logged as program icon with license and attribution.

### 0.0.1.5

- SurfaceView Phase 6: Added NormalMapBuilder (CPU normal from height), normal/snow/rim to SurfaceBeauty shader.
- SurfacePreview.tscn and SurfacePreviewScreen: live preview with globe, 2D debug, mode selector.
- Welcome screen: SurfaceView Preview button; MainApp navigation to SurfacePreview.
- Integration test: Surface preview screen loads and displays sample.

### 0.0.1.4

- SurfaceView Phase 5: Added SurfaceDebug.gdshader, SurfaceAnalysis.gdshader, CreateMaterialForProfile.
- SurfaceGlobePreviewNode: CurrentProfile property for Beauty/Debug/Analysis mode switching.
- Integration test: Globe preview switches render modes.

### 0.0.1.3

- SurfaceView Phase 4: Added SurfaceBeauty.gdshader (land/liquid, surface class palette, river overlay, ocean depth tint, directional light, displacement).
- SurfaceTextureBuilder: palette texture generation (default + package palette).
- SurfaceMaterialBinder: binds all beauty textures and uniforms.

### 0.0.1.2

- SurfaceView Phase 3: Added SurfaceMaterialBinder, SurfaceGlobePreviewNode, SurfacePlaceholder.gdshader.
- SurfaceGlobePreview.tscn: SubViewport with sphere mesh, camera, directional light.
- Integration test: Globe preview builds and displays package.

### 0.0.1.1

- SurfaceView Phase 2: Added SurfaceTextureBuilder (converts package layers to Godot ImageTexture), SurfaceTextureSet, SurfaceDebugPreviewNode.
- SurfaceDebugPreview.tscn: 2D control with layer picker and TextureRect for debug preview.
- SurfaceDataPackage.CreateSample() for testing and preview.
- Integration test: TestSurfaceDebugPreview.

### 0.0.1.0

- SurfaceView Phase 1: Added engine-agnostic data contract under `src/domain/surface/`.
- Enums: ProjectionType, SurfaceType, ElevationMode, RenderProfile.
- Types: SurfaceMetadata, SurfaceDataPackage, SurfacePalette, SurfaceValidationIssue, SurfaceValidationResult.
- SurfaceValidator with required checks (layers, dimensions, metadata, sea level, palette bounds).
- Unit tests: TestSurfaceValidator (8 cases) covering valid package, missing layers, wrong dimensions, determinism.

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
