# MythicWorldGen

## Design Document

### Working Positioning

**MythicWorldGen** is a procedural worldbuilding program for fantasy settings built around **anthropological realism, cosmological causality, and cross-system adaptability**. It is grounded in **mythic cosmology, social formation, interspecies coexistence, historical memory, and metaphysical constraints**.

It is not intended to generate a generic "elves, dwarves, humans, and orcs somehow all live nearby" fantasy map. Its purpose is to generate **fantasy worlds that feel internally coherent**, especially when multiple sapient species evolved, were created, uplifted, cursed, or otherwise came into existence under different metaphysical and environmental conditions.

The core design promise is:

> Generate fantasy worlds where species difference, cultural divergence, religion, ecology, power, and conflict emerge from understandable causes rather than convenience.

---

# 1. Vision

MythicWorldGen is a support tool for:

- fantasy writers
- tabletop worldbuilders
- game developers
- procedural narrative designers
- RPG GMs and supplement creators
- researchers interested in mythic systems and culture simulation

The program should help users generate worlds that feel:

- ancient rather than arbitrary
- culturally differentiated rather than cosmetically varied
- conflict-rich without becoming parody grimdark
- adaptable to many game systems without inheriting any single publisher's IP

This tool stands apart from many fantasy generators by focusing on **why societies differ**, **why species mistrust one another**, and **how cosmology changes culture**.

---

# 2. Product Identity

## 2.1 What MythicWorldGen Is

A procedural worldbuilding platform for fantasy settings that prioritizes:

- mythic structure
- anthropological plausibility
- interspecies dynamics
- historical generation
- ruleset portability

## 2.2 What MythicWorldGen Is Not

It is not:

- a clone of Pathfinder, D&D, or any one fantasy game line
- a generator for one publisher's official setting
- a simple random-table tool for names and taverns only
- a universal simulation of every metaphysical possibility at once
- a replacement for creative authorship

---

# 3. Design Goals

1. **Generate fantasy settings with deep internal logic**.
2. **Represent species as materially and culturally consequential**.
3. **Model cultural contact, mistrust, assimilation, segregation, and syncretism**.
4. **Allow multiple origin models for species and monsters**.
5. **Support adaptation to open and semi-open rules ecosystems without importing setting IP**.
6. **Keep licensing boundaries visible and enforceable**.
7. **Produce outputs usable by designers, writers, and GMs with minimal cleanup**.

---

# 4. Problem Statement

Fantasy generators often fail in one or more of the following ways:

- they generate surface flavor without causal structure
- they treat all species as politically interchangeable
- they flatten religion into a list of gods
- they separate ecology from mythology and society
- they assume species coexistence without modeling resource or ideological conflict
- they bake in proprietary assumptions from a specific RPG setting
- they use open mechanics carelessly and drift into trademarked or copyrighted identity

MythicWorldGen is designed to address these failures.

---

# 5. Core Design Pillars

## 5.1 Anthropological Realism

Cultures should not be defined by a single trait or aesthetic. Generated peoples should have:

- subsistence strategies
- kinship structures
- religious explanations of the world
- law, taboo, ritual, and inheritance patterns
- historical trauma and collective memory
- relationships to place, labor, death, and outsiders

Different species should not merely be "humans with hats." Their biology, metaphysical origin, lifespan, reproduction, cognition, bodily needs, and vulnerability to magic should alter social outcomes.

## 5.2 Cosmological Causality

Fantasy worlds assume a cosmological order. MythicWorldGen treats that order as generative rather than decorative.

Questions the system should answer include:

- Are species the result of evolution, divine craft, magical divergence, curses, or fragmented primal ancestors?
- Do souls reincarnate, pass to afterlives, become ghosts, feed gods, or dissolve into ambient magic?
- Is death reversible, and for whom?
- Are monsters separate species, fallen peoples, spirit manifestations, or ecological consequences of magical imbalance?
- Is geography natural, sacred, cursed, or recently reshaped by supernatural events?

Cosmology should meaningfully affect culture, politics, economics, and conflict.

## 5.3 Interspecies Friction as a Feature

The world should not assume seamless coexistence among sapient species.

Instead, the generator should model likely tensions arising from:

- lifespan differences
- reproduction rates
- habitat competition
- incompatible diets or ecological needs
- different relationships to land ownership
- divine favoritism or perceived favoritism
- magical asymmetry
- historical conquest or enslavement
- contrasting concepts of law, kinship, purity, inheritance, or personhood

The goal is not forced pessimism. It is coherence. Worlds may still generate alliances, syncretic cultures, mixed cities, trade systems, and lasting peace, but those should feel **earned**.

## 5.4 Setting-Agnostic Compatibility

MythicWorldGen should produce world content that can be adapted to different fantasy rulesets without reproducing proprietary settings.

It should support outputs suitable for:

- Pathfinder-compatible products
- 5e-compatible products
- system-neutral campaign guides
- CRPG setting bibles
- strategy game faction packs
- novel planning documents

Compatibility should emerge from **translation layers and neutral schemas**, not from embedding another publisher's lore.

## 5.5 License-Aware Openness

The project should be intentionally structured so that its code, neutral schemas, and first-party content can be licensed clearly, while third-party compatibility material remains modular and separate.

---

# 6. Related Projects

For comparison with related projects (e.g. StarGen), see **Annex A. Differentiation from StarGen**.

---

# 7. High-Level World Model

MythicWorldGen should treat fantasy worlds as the product of layered interaction among:

1. **Geography and magical landscape**
2. **Ecology**
3. **Species origins and constraints**
4. **Culture and social organization**
5. **Political formation**
6. **Cosmology**
7. **Religion and cosmological interpretation**
8. **Historical events and memory**
9.  **Current pressures and conflict zones**
10. **Adventure opportunities**

Each layer should influence the next, and later layers should be able to feed back into earlier ones where appropriate.

---

# 8. World Model Design Note

## 8.1 Purpose

This section defines what a **world model** is in MythicWorldGen and why it should exist as a first-class, editable object rather than as hidden internal logic.

The world model is the layer that sits between:

* the neutral generation engine
* the content/data used by the generator
* the outputs users receive

Its job is to make the generator's assumptions **explicit, inspectable, revisable, and portable**.

## 8.2 Definition

A **world model** is an editable framework of assumptions, variables, causal relationships, weights, constraints, and explanatory rules that determines how MythicWorldGen interprets fantasy worldbuilding inputs and produces outputs.

In simpler terms:

> The world model is the set of rules that tells the generator what matters, why it matters, and how one thing influences another.

It is not just a preset.
It is not just a random seed.
It is not just a lore pack.

It is the underlying logic by which a fantasy world becomes intelligible.

## 8.3 Why the World Model Should Be Exposed

MythicWorldGen is intended to generate fantasy settings that treat species difference, religion, cosmology, history, and conflict as causally linked.

If these assumptions remain hidden, several problems arise:

* users cannot tell what worldview the system is imposing
* outputs may appear more neutral or authoritative than they really are
* disagreement with the default assumptions becomes difficult to address
* AI assistance becomes more likely to act as an opaque substitute for human judgment
* the system becomes harder to critique, extend, compare, or study

By exposing the world model, MythicWorldGen becomes:

* more transparent
* more customizable
* more defensible academically
* more useful for serious creators
* less dependent on hidden designer assumptions

## 8.4 Core Design Principle

The world model should make it possible for users to ask not only:

* "What did the generator make?"

but also:

* "Why did it make that?"
* "What assumptions produced this result?"
* "What changes if I alter those assumptions?"

This is crucial to the identity of MythicWorldGen as a **model-driven worldbuilding engine** rather than a black-box content generator.

## 8.5 What the World Model Contains

A world model should contain several major categories of information.

### 8.5.1 Ontology

The ontology defines what kinds of things exist in the model.

Examples:

* species
* cultures
* polities
* religions
* cosmological forces
* magic traditions
* ecologies
* historical events
* legal systems
* resource zones
* sacred sites
* monsters or non-sapient threats

The ontology answers:

* what entities the system recognizes
* what properties they may have
* what types of relations can exist between them

### 8.5.2 Assumptions

Assumptions are the guiding claims the model makes about how fantasy worlds work.

Examples:

* lifespan differences strongly affect institutions
* religion influences law and social hierarchy
* cosmology directly shapes ideas of personhood and death
* ecological competition increases interspecies conflict likelihood
* mixed societies tend toward legal pluralism rather than instant assimilation
* long historical memory increases conservatism in territorial disputes

These assumptions may be defaults, but they should not be invisible.

### 8.5.3 Variables

Variables are the dimensions that can vary across a world, region, species, culture, or polity.

Examples:

* lifespan
* fertility rate
* maturation age
* habitat dependence
* magical affinity
* degree of ancestor veneration
* divine intervention frequency
* inheritance model
* mobility pattern
* resource scarcity
* frontier pressure
* legal rigidity
* tolerance for outsiders
* cosmological certainty

Variables may be numeric, categorical, ranked, or descriptive.

### 8.5.4 Causal Links

Causal links define how changes in one variable affect others.

Examples:

* high lifespan plus low fertility may increase lineage preservation pressure
* frequent divine intervention may strengthen priestly legitimacy
* strong ancestor cults may intensify burial conflict over land
* ecological overlap between species may increase territorial competition
* ritual pollution beliefs may reduce intermarriage and shared settlement
* repeated magical catastrophe may strengthen taboo systems and isolationism

These links are central. They turn the model from a list into a system.

### 8.5.5 Weights and Priorities

Not every variable should matter equally.

Weights determine:

* how strongly one variable influences another
* whether biology, theology, ecology, or history dominates in a given model
* how likely a factor is to become socially decisive
* what kinds of conflicts or institutions are prioritized in output generation

For example:

* one model might privilege ecology and subsistence
* another might privilege divine mandate and sacred legitimacy
* another might privilege demographic pressure and migration

### 8.5.6 Constraints

Constraints define what combinations are impossible, rare, unstable, or contradictory.

Examples:

* a species that requires nocturnal habitat should not dominate sun-exposed agrarian kingdoms without adaptation rules
* a resurrection-rich cosmology may constrain the meaning of dynastic death crisis
* cultures with strict corpse purity rules may not easily adopt shared urban burial infrastructure
* a legal system built on clan restitution may conflict with centralized imperial bureaucracy

Constraints are important because they stop outputs from becoming arbitrary.

### 8.5.7 Explanation Hooks

Explanation hooks are human-readable summaries of why an output was produced.

Examples:

* "This frontier city developed layered courts because three coexisting peoples use incompatible inheritance and marriage rules."
* "This mountain confederation resists annexation because low fertility, ancestral tombs, and long memory combine to make territorial surrender culturally catastrophic."
* "This river religion spread across species lines because its doctrine treats souls as transferable regardless of body form."

These hooks are critical for usability. Without them, the world model remains technically rich but opaque.

## 8.6 What the World Model Is Not

To keep the concept clear, the world model should not be confused with adjacent components.

### 8.6.1 Not the Engine

The engine is the mechanism that processes inputs and produces outputs.
The world model is the logic framework the engine uses.

### 8.6.2 Not the Content Pack

A content pack supplies examples, terms, entities, templates, or setting material.
The world model defines how those things behave and interact.

### 8.6.3 Not the Seed

A seed controls reproducible variation.
The world model controls the rules under which variation is interpreted.

### 8.6.4 Not a Hidden Authorial Bias Layer

The point of the world model is to externalize assumptions, not bury them.

## 8.7 User Interaction with the World Model

Users should be able to engage the world model at multiple levels.

### 8.7.1 Preset Mode

The user selects a prebuilt model and generates outputs immediately.

Examples:

* Sacred Geography Model
* Species Ecology Conflict Model
* Divine Legitimacy Model
* Syncretic Frontier Model

This mode is best for speed and accessibility.

### 8.7.2 Guided Mode

The user answers structured questions that modify a model without needing to edit it directly.

Examples:

* Does religion or ecology matter more in shaping law?
* Are species differences mostly biological, historical, or cosmological?
* Is mixed settlement common, rare, or taboo?
* How reliable are miracles, prophecies, and divine signs?

This mode is best for creators who want agency without full technical complexity.

### 8.7.3 Advanced Mode

The user edits assumptions, weights, causal links, and constraints directly.

This mode supports:

* researchers
* advanced worldbuilders
* custom setting designers
* comparative experimentation

### 8.7.4 Import / Export Mode

Users should eventually be able to save, load, and share world models.

This allows:

* user-authored frameworks
* classroom use
* community model packs
* comparative studies
* project-specific house models

Note: project export is out of scope prior to v.1.0 release; Export marks divergence from the free, development version to the offical, paid  version.

## 8.8 Why This Matters for AI Use

The world model supports responsible AI-assisted development by shifting creative authority back toward the human user.

If the user can inspect and modify the assumptions that drive generation, then AI is less likely to function as a hidden author of the setting's worldview.

This does not eliminate AI-related risks, but it helps by making the generator:

* more transparent
* more attributable
* easier to critique
* less dependent on opaque prompt behavior

In practical terms, it lets the user say:

* "These are my assumptions"
* "These are the relationships I changed"
* "This output comes from my chosen model, not from unexamined AI improvisation"

That is a meaningful shift in agency.

## 8.9 Why This Matters Academically

An exposed world model creates a stronger research foundation for MythicWorldGen.

Instead of claiming to generate fantasy worlds from hidden internal logic, the project can be framed as:

> a model-driven procedural worldbuilding system in which users can inspect, compare, and modify the assumptions that shape generated worlds.

This opens up research questions such as:

* Do users trust transparent models more than opaque generators?
* How do different model assumptions affect perceived coherence?
* How often do users modify default assumptions?
* Do editable models improve creative agency?
* Can comparative model testing improve worldbuilding quality?

The world model therefore supports both design utility and research value.

## 8.10 Why This Matters Commercially

Commercially, the world model helps MythicWorldGen stand apart from tools that only:

* store notes
* generate prompts
* produce maps
* deliver black-box AI lore

It enables a stronger value proposition:

> Users are not just generating fantasy content. They are building and testing the assumptions that make their worlds coherent.

That is especially attractive to:

* serious GMs
* writers
* indie game developers
* educators
* research-oriented creators

It also supports product differentiation through:

* default model packs
* model editing features
* shareable community frameworks
* classroom or studio workflows

## 8.11 Design Risks

The world model concept introduces real risks.

### 8.11.1 Complexity Risk

If the model is too exposed too early, new users may be overwhelmed.

**Mitigation:** support layered interaction modes such as preset, guided, and advanced.

### 8.11.2 False Authority Risk

If the model looks formal, users may treat it as objectively correct rather than as a designed framework.

**Mitigation:** clearly label models as configurable assumptions rather than universal truth.

### 8.11.3 Poor Model Risk

A weak or biased model can still produce weak or biased outputs.

**Mitigation:** document assumptions, support critique, and encourage comparison among models.

### 8.11.4 Usability Risk

If explanation hooks are weak, advanced modeling may feel academic but not practical.

**Mitigation:** ensure outputs always include understandable reasons and consequences.

## 8.12 Minimum Design Requirements

A MythicWorldGen world model should, at minimum:

* define what entities exist
* expose its main assumptions
* allow variable adjustment
* define causal links among variables
* enforce constraints against incoherent outputs
* generate explanation hooks for users
* support comparison between models or model states

If these are absent, the world model is not yet functioning as a meaningful first-class system.

## 8.13 Working Summary

A world model in MythicWorldGen is an editable causal framework that defines what the generator believes matters, how those elements interact, and why specific worldbuilding outputs emerge.

It should be exposed because transparency, critique, customization, and human agency are part of the project's value.

The world model is therefore not an optional technical feature. It is a core expression of what makes MythicWorldGen distinct from black-box generators, shallow random tools, and AI-driven lore sludge.

## 8.14 One-Sentence Summary

**The MythicWorldGen world model is a user-visible, editable framework of assumptions, variables, causal links, constraints, and explanation rules that allows fantasy worlds to be generated from explicit logic rather than hidden defaults.**

---

# Part IV. Technical architecture and implementation

Technical architecture is organized by **release plan**. **v0.1** delivers the **SurfaceView vertical slice** end-to-end: user sets seed and world parameters (e.g. hydrology); a deterministic world generator produces a high-detail fantasy world map; one pipeline detects planet features from that map; another pipeline builds the GLSL (or shading) for the globe from that data; the result is displayed to the user. **v0.2** delivers the **ASCOPE/PMESII foundation** (five layers, FactStore spine, matrix model, materialization). SurfaceView is specified first (9.1), then the ASCOPE/PMESII foundation (9.2).

---

# 9.1 SurfaceView (v0.1)

## Status

Draft 2

## Working Name

**SurfaceView**

## Purpose

SurfaceView is the MythicWorldGen subsystem for the **v0.1 vertical slice**. It delivers an end-to-end flow: the user sets a **seed** and **world parameters** (e.g. hydrology, climate, landmass character) to **deterministically generate** a high-detail fantasy world map; one **pipeline** detects planet features (continents, coastlines, rivers, etc.) from that map; another **pipeline** builds the **GLSL** (or shading configuration) for the globe from that feature and world data; the result is **displayed** to the user on a 3D globe with beauty and debug modes.

Within that slice, SurfaceView is responsible for:

* **World generation**: deterministic production of a high-detail world map from seed and parameters (e.g. hydrology)
* **Feature-detection pipeline**: analyzing the generated map to detect planet features (continents, water bodies, rivers, etc.)
* **Shader/GLSL-building pipeline**: producing the shading (GLSL or equivalent) for the globe from feature and world data
* **Display**: accepting the resulting surface data (and/or shader output), validating and preparing it, binding textures and materials, and rendering on a 3D globe with beauty and debug/analysis views

## Design Law

> The shader consumes world meaning as data. It does not invent world meaning (e.g. continent detection, semantic rules) inside the shader; that is produced by the feature-detection and world-generation pipelines.

---

## 9.1.1 Scope

### In Scope (v0.1)

SurfaceView will:

* let the **user set seed and world parameters** (e.g. hydrology, climate, landmass) to drive deterministic world generation
* **generate a high-detail fantasy world map** deterministically from that seed and those parameters
* run a **feature-detection pipeline** that analyzes the generated map and detects planet features (continents, coastlines, rivers, etc.)
* run a **shader/GLSL-building pipeline** that produces the shading for the globe from feature and world data
* **render** the world surface on a sphere (or equivalent) with texture-driven shading, elevation-driven displacement, and visual treatment for land, water, rivers, climate, and surface classes
* support **multiple render modes** (beauty, debug, analysis) and a stable **data contract** (`SurfaceDataPackage`) between generation, feature detection, and rendering
* be implemented in C# inside Godot from the beginning

### Out of Scope (v0.1)

SurfaceView will not:

* perform continent detection or semantic analysis **on the GPU** (feature detection is a CPU pipeline)
* be responsible for editor-side world authoring workflows beyond preview and inspection
* solve local terrain streaming, planetary LOD, or first-person traversal in version 1

---

## 9.1.2 Goals

### Functional Goals

* Render a generated or authored world onto a 3D globe
* Support both runtime-generated textures and prebuilt textures
* Support a consistent data handoff from world model to material/shader
* Support debug inspection of raw layers and derived layers
* Keep the rendering pipeline portable inside the MythicWorldGen architecture

### Non-Functional Goals

* Clean separation of CPU responsibilities and GPU responsibilities
* Engine-friendly implementation in Godot C#
* Easy to extend without breaking the data contract
* Good enough visual quality for previews, showcases, and editor inspection
* Stable enough to become a foundation subsystem rather than a one-off experiment

---

## 9.1.3 Architectural Principle

SurfaceView follows a strict CPU/GPU split.

### CPU Responsibilities

The CPU side must:

* accept **user seed and world parameters** (e.g. hydrology) and run **deterministic world generation** to produce a high-detail map
* run the **feature-detection pipeline** over the generated map (continents, coastlines, rivers, etc.)
* run the **shader/GLSL-building pipeline** that produces shading configuration from feature and world data
* receive or construct surface data layers and validate dimensions, projection assumptions, and ranges
* convert generator and pipeline output into GPU-ready textures
* optionally derive normal maps and packed textures
* configure materials, textures, uniforms, and mesh bindings
* expose debug metadata for editor inspection

### GPU Responsibilities

The shader side must:

* sample provided textures
* color and shade the surface
* apply lighting, atmospheric edge effects, snow, rivers, and water response
* optionally apply displacement or pseudo-relief

### Explicit Non-Responsibility of the Shader

The shader must not:

* classify continents
* detect landmasses
* infer world rules
* compute semantic world structure
* replace the generator or analyzer

---

## 9.1.4 High-Level System Overview

**v0.1 vertical slice (end-to-end):**

```text
User (seed, world parameters e.g. hydrology)
                |
                v
            WorldSpec
                |
                v
     Pipeline (DAG of stages)
     physical → grid → seeds → heightmap → calibrate_ocean
     → temperature → wind → precipitation → hydrology
     → biomes → analyse → build_surface_package
                |
                v
           WorldState
                |
                v
   BuildSurfacePackage stage
                |
                v
        SurfaceDataPackage
                |
                v
          SurfaceValidator
                |
                v
      SurfaceTextureBuilder
                |
                v
      SurfaceMaterialBinder
                |
                v
       Godot Mesh + Shader
                |
                v
     Beauty / Debug / Analysis View
```

---

## 9.1.4a Constraint-driven, dependency-ordered pipeline

v0.1 implements world generation and display using a **constraint-driven, dependency-ordered pipeline** (see prototype process).

### WorldSpec

**WorldSpec** is the user-facing, declarative parameter set. All fields have sane defaults; validation rejects out-of-range values.

- **Identity**: `seed` (int).
- **Physical**: `radius_km`, `axial_tilt_deg`, `max_elevation_m`, `max_depth_m`.
- **Composition**: `land_fraction` (0–1), `target_continents` (optional).
- **Terrain**: `mountain_pct`, `terrain_roughness`, `polar_ice`.
- **Climate**: `avg_land_temp_c`, `aridity` (0–1).
- **Hydrology**: `river_density` (0–1).
- **Grid**: `resolution` (e.g. low / medium / high / ultra).

No Godot types; engine-agnostic.

### WorldState

**WorldState** is the mutable accumulator filled by the pipeline. It holds:

- **Physical derived**: circumference_km, surface_area_km2.
- **Grid**: W, H, cell_km_x, cell_km_y, cell_area.
- **Seeds**: sub-seed dictionary (one per stage or named stream).
- **Arrays** (float[]/byte[]/int[] as appropriate): latitude, raw_heightmap, sea_level, heightmap, land_mask, elevation_m, temperature, wind_u, wind_v, ocean_dist, precipitation, moisture, flow_dir, flow_acc, river_mask, rivers (list of paths), biomes.
- **Analysis** (optional): structured report (continent/island counts, oceans/seas/lakes, mountain ranges, rivers).

Engine-agnostic; no Godot types.

### Pipeline engine

- **Stages** register with `depends_on` (list of product names) and `provides` (list of product names). The pipeline builds a DAG from these edges and **topologically sorts** (e.g. Kahn’s algorithm).
- **Execution**: single entry point `Run(WorldSpec spec, ISeededRng rng) -> WorldState`. For each stage in order, the pipeline invokes the stage with `(spec, state, rng)`. Stages mutate `state`.
- **Determinism**: the pipeline receives a seeded RNG; stages that need an independent stream use a named sub-seed (e.g. spawned from the main seed) so the same spec + seed yields identical WorldState.

### Stage sequence (conceptual)

1. **physical** → circumference, surface_area  
2. **grid** → cell_dims, latitude_array  
3. **seeds** → sub_seeds  
4. **heightmap** → raw_terrain (noise, warp, polar falloff, vignette)  
5. **calibrate_ocean** → land_mask, elevation (binary search sea level to hit land_fraction)  
6. **temperature** → temperature_field (calibrate to avg_land_temp_c)  
7. **wind** → wind_field  
8. **precipitation** → precip_field, moisture_field  
9. **hydrology** → rivers (flow dir, flow acc, river_density → threshold, river_mask, traced paths)  
10. **biomes** → biome_map  
11. **analyse** → feature report (continents, islands, oceans/seas/lakes, mountains, rivers)  
12. **build_surface_package** → SurfaceDataPackage (from WorldState) for the existing validator → texture → material → globe path  

### Calibration

Some stages **calibrate** to hit spec targets: e.g. **calibrate_ocean** binary-searches sea level so land fraction matches `land_fraction`; **temperature** applies an offset so mean land temperature matches `avg_land_temp_c`. This keeps the world responsive to user parameters.

### Mapping to existing spec

- **Feature-detection pipeline** = the **analyse** stage(s) (CPU-only; labels continents, islands, water bodies, rivers, mountains).
- **Shader/GLSL-building pipeline** = the **build_surface_package** stage (and any later stages that produce shader config): they turn WorldState into SurfaceDataPackage so the existing SurfaceValidator → SurfaceTextureBuilder → SurfaceMaterialBinder → globe path can display it.

> **REVIEW:** Confirm this pipeline aligns with the existing FactStore → materialization flow in Section 9.2 and that SurfaceDataPackage is the handoff from “world meaning” to “view” rather than duplicating core domain types.

---

## 9.1.5 Core Data Contract

The central contract for this subsystem is the `SurfaceDataPackage`.

### Purpose

`SurfaceDataPackage` is the render-facing representation of a world surface.
It bundles raster layers, metadata, palette information, and render assumptions into one unit that can be validated and displayed.

### Design Requirements

* must be engine-agnostic in structure, even if currently implemented in Godot C#
* must not depend on Godot node types for its internal meaning
* must support optional layers
* must support future extension without breaking old packages

> **REVIEW:** Ensure SurfaceDataPackage lives in core/data (engine-agnostic) and that any Godot types (e.g. Image, ImageTexture) are only used in the Godot render layer, per AGENTS.md and Section 9.2.

---

## 9.1.6 SurfaceDataPackage Specification

### 9.1.6.1 Metadata

The package must include metadata describing how the layers should be interpreted.

#### Required Metadata Fields

* `WorldId`
* `Seed`
* `Width`
* `Height`
* `ProjectionType`
* `WrapX`
* `WrapY`
* `SurfaceType`
* `SeaLevelReference`
* `ElevationMode`
* `RenderProfile`

#### Recommended Metadata Fields

* `DisplayName`
* `Description`
* `Version`
* `GeneratedAt`
* `UnitsMetadata`
* `Notes`

> **REVIEW:** Align WorldId, Seed, and provenance fields with existing FactStore / generation provenance and VERSION.md conventions so rendering can trace back to a specific run.

### 9.1.6.2 ProjectionType

Version 1 will support:

* `Equirectangular`
* `FlatPreview`

Future extensions may include:

* `CubeMap`
* `CubeSphere`
* `Icosahedral`

### 9.1.6.3 SurfaceType

SurfaceType is a high-level classification describing the general rendering assumptions of the world surface.

Examples:

* `Terrestrial`
* `Oceanic`
* `Desert`
* `Glacial`
* `Volcanic`
* `Barren`
* `Other`

> **REVIEW:** SurfaceType is semantic/categorical. Confirm this list is sufficient for your worlds and that you are not relying on AI to define or extend it; add/remove based on human design decisions.

### 9.1.6.4 ElevationMode

* `Normalized`
* `PhysicalUnits`

### 9.1.6.5 RenderProfile

* `Beauty`
* `Analysis`
* `Debug`
* `Material`

---

## 9.1.7 Raster Layer Specification

SurfaceView consumes raster layers. These may be stored as arrays in memory, converted to Godot `Image` objects, and then uploaded to the GPU as textures.

### 9.1.7.1 Required Layers

#### Height Layer

**Purpose:** terrain relief, ocean depth, snowline logic, displacement, normal generation

* type: scalar
* value range: normalized or physical units
* required: yes

#### Surface Class Layer

**Purpose:** broad surface/material classification

Two valid representations:

* categorical IDs with palette lookup

* prebaked color map

* required: yes

#### Liquid Mask

**Purpose:** identifies oceans, seas, lakes, or other liquid coverage

* type: binary or scalar mask
* required: yes

### 9.1.7.2 Recommended Layers

#### River/Channel Mask

**Purpose:** surface channels for rivers or equivalent visible flow features

* type: binary or scalar mask
* required: recommended

#### Temperature Layer

**Purpose:** snowline, climate tinting, analysis overlays

* type: scalar
* required: recommended

#### Moisture or Precipitation Layer

**Purpose:** biome blending, wetness, debug overlays

* type: scalar
* required: recommended

#### Normal Layer

**Purpose:** improved lighting on relief

* type: vector encoded to RGB
* required: optional but strongly recommended

#### Roughness Layer

**Purpose:** specular and material response

* type: scalar
* required: optional

#### Emissive Layer

**Purpose:** optional glowing regions such as lava, sacred sites, magical zones, or other special effects

* type: scalar or color
* required: optional

> **REVIEW:** “Sacred sites, magical zones” are semantic; ensure these are driven by generator/authored data only and that the shader does not invent meaning (Design Law). Confirm emissive use fits project tone and licensing.

---

## 9.1.8 Surface Class Representation

SurfaceView must support two strategies.

### Strategy A: Surface Class IDs

Advantages:

* compact
* palette-swappable
* better for debug and analysis
* easier to retheme visually

Requirements:

* nearest filtering
* palette lookup in shader or CPU-side mapping

### Strategy B: Prebaked Surface Colors

Advantages:

* simpler first pass
* easy to inspect visually
* fewer shader-side palette rules

Requirements:

* less semantic flexibility
* harder to retheme globally

### Version 1 Recommendation

Support both, but start with:

* surface class IDs internally
* optional CPU-generated preview color texture for convenience

> **REVIEW:** This is one of the “Initial Open Questions” (Section 9.1.20). Decide for v1: IDs only, prebaked only, or both, and document the choice.

---

## 9.1.9 Mesh Requirements

### Version 1 Mesh Target

Use a UV sphere or equivalent sphere mesh with valid equirectangular UVs.

### Requirements

* stable equirectangular UV mapping
* known seam behavior
* sufficient vertex density for mild displacement
* predictable normal behavior

### Known Limitations

* polar distortion is inherent in equirectangular projection
* visible seam risk exists at the dateline
* high displacement exaggerates pole and seam artifacts

### Version 1 Recommendation

* use a UV sphere
* keep displacement modest
* accept projection limitations
* focus on reliable preview rendering first

---

## 9.1.10 Shader Responsibilities

### Required Shader Features

* heightmap sampling
* land/liquid distinction
* surface class coloring
* directional lighting
* river overlay
* ocean/liquid depth tinting
* optional snow or frost response

### Recommended Shader Features

* normal map lighting
* rim light or atmosphere edge glow
* roughness-driven highlights
* configurable sea level reference
* configurable displacement strength
* debug toggles

### Optional Later Features

* cloud layer
* animated water
* day/night effects
* seasonal overlays
* magical or symbolic overlays

> **REVIEW:** “Magical or symbolic overlays” should be data-driven (e.g. from world model / authored layers), not hard-coded in the shader, to stay within Design Law and avoid AI/authorial drift in visuals.

---

## 9.1.11 Render Modes

SurfaceView must support multiple modes rather than one hard-coded look.

### Beauty Mode

Intended for user-facing presentation.

Features:

* attractive surface coloring
* water treatment
* snow/frost treatment
* lighting and atmosphere accenting
* optional displacement

### Analysis Mode

Intended for semantic inspection.

Possible overlays:

* surface class IDs
* temperature bands
* moisture bands
* river masks
* height/elevation bands

### Debug Mode

Intended for technical verification.

Possible outputs:

* raw heightmap
* raw masks
* normal map
* seam inspection mode
* packed channel visualization

### Material Mode

Intended for shader/material inspection.

Possible outputs:

* roughness
* emissive
* snow mask
* normal strength
* displacement preview

---

## 9.1.12 Godot Implementation Strategy

### Host Language

C#

### Engine

Godot

### Recommended High-Level Structure

#### Core/Data Layer

Pure C# classes for:

* `SurfaceDataPackage`
* descriptors and metadata
* validation logic
* texture preparation logic

#### Godot Render Layer

Godot-facing classes for:

* `Image` creation
* `ImageTexture` creation
* material binding
* mesh binding
* editor/world preview node integration

### Godot-Specific Responsibilities

* construct `ImageTexture` objects from CPU-side arrays
* bind texture uniforms to `ShaderMaterial`
* manage mesh instance and preview scene setup
* expose inspector-friendly settings for preview and debugging

> **REVIEW:** This split matches AGENTS.md (core domain pure C#, no Node; Godot types only in Resources and editor/render layer). Confirm no Godot types leak into SurfaceDataPackage or validator.

---

## 9.1.13 Texture Build Policy

### Prototype Mode

Each layer is uploaded as its own texture.

Advantages:

* easiest to inspect
* easiest to debug
* easiest to iterate on

Recommended prototype texture set:

* `HeightTexture`
* `SurfaceClassTexture`
* `WaterMaskTexture`
* `RiverMaskTexture`
* `TemperatureTexture`
* `MoistureTexture`
* `NormalTexture`

### Packed Mode

Multiple scalar layers may be packed into RGBA channels.

Example pack:

* Texture A

  * R = height
  * G = temperature
  * B = moisture
  * A = water mask
* Texture B

  * R = river mask
  * G = roughness
  * B = emissive
  * A = reserved

### Version 1 Recommendation

Use separate textures first.
Only introduce packing after the visual pipeline is working.

---

## 9.1.14 Validation Rules

The validator must check the data package before it reaches rendering.

### Required Checks

* all required layers are present
* all required layers have matching dimensions
* projection assumptions are declared
* wrap assumptions are declared
* sea level reference exists if liquid shading is enabled
* categorical values stay within palette bounds
* scalar ranges are sane or explicitly marked as unbounded
* surface class representation type is declared

### Recommended Warnings

* river mask exists but water mask does not
* normal map dimensions do not match heightmap dimensions
* packed texture metadata is missing channel meaning
* projection is equirectangular but mesh is not flagged as compatible

---

## 9.1.15 Risks and Known Challenges

### 9.1.15.1 UV Seam

The seam at ±180° longitude may become visible if:

* wrap settings are wrong
* texture sampling is inconsistent
* seam vertices are not handled correctly

### 9.1.15.2 Pole Distortion

Equirectangular data compresses toward the poles.
This affects:

* texture readability
* displacement appearance
* feature density perception

### 9.1.15.3 Filtering of Categorical Data

If surface classes use IDs, linear filtering produces nonsense transitions.
These textures must use nearest filtering or palette-lookup-safe techniques.

### 9.1.15.4 Displacement and Normal Mismatch

If the mesh is displaced but normals remain spherical, lighting may look false.
Version 1 may tolerate approximation, but better normal handling should be planned.

### 9.1.15.5 Overengineering the Shader

The shader should not be turned into a generator, analyzer, or rule system.
If that starts happening, the architecture is drifting in the wrong direction.

> **REVIEW:** This restates the Design Law. Use it as a gate during implementation: any feature that pushes semantic or generative logic into the shader should be rejected or moved to CPU/generator.

---

## 9.1.16 Version 1 Feature Set

### Required

* equirectangular surface support
* height-driven globe rendering
* surface class coloring
* water/liquid shading
* river overlay
* directional light response
* basic displacement or pseudo-relief
* debug 2D preview
* debug render mode

### Nice to Have

* normal map generation
* atmosphere rim glow
* snow/frost response driven by temperature or elevation
* roughness/specular controls
* click-to-inspect surface metadata in preview

### Explicitly Deferred

* clouds
* LOD
* terrain streaming
* local planetary traversal
* sophisticated atmosphere simulation
* dynamic weather systems

---

## 9.1.17 Acceptance Criteria

SurfaceView version 1 is successful if it can:

* accept a valid `SurfaceDataPackage`
* validate it and report meaningful errors
* generate Godot textures from the package
* render the package on a 3D globe
* clearly show land, liquid, surface classes, and rivers
* support at least one beauty mode and one debug mode
* avoid catastrophic seam failure under normal use
* support mild relief displacement

---

## 9.1.18 Recommended Build Order

### Phase 1: Data Contract and Preview

* define `SurfaceDataPackage`
* define metadata and layer descriptors
* implement validator
* implement 2D debug preview

### Phase 2: Godot Texture Pipeline

* convert layer arrays to `Image`
* convert `Image` to `ImageTexture`
* bind textures to a `ShaderMaterial`
* apply material to a sphere mesh

### Phase 3: First Beauty Pass

* land/liquid shading
* basic surface class coloring
* river overlay
* directional lighting
* mild displacement

### Phase 4: Debug and Analysis Modes

* raw height mode
* raw mask mode
* temperature/moisture overlay modes
* seam/debug visualization

### Phase 5: Polish

* normal maps
* snow/frost logic
* roughness/specular tuning
* atmosphere edge effect

---

## 9.1.19 Suggested C# Class Breakdown

### Data Contracts

* `SurfaceDataPackage`
* `SurfaceLayerDescriptor`
* `SurfaceMetadata`
* `SurfacePalette`
* `RenderSettings`

### Validation

* `SurfaceValidator`
* `SurfaceValidationResult`
* `SurfaceValidationIssue`

### Texture Preparation

* `SurfaceTextureBuilder`
* `SurfaceTextureSet`
* `NormalMapBuilder`
* `PackedTextureBuilder`

### Godot Integration

* `SurfaceMaterialBinder`
* `SurfaceMeshProvider`
* `SurfaceGlobePreviewNode`
* `SurfaceDebugPreviewNode`

### Optional Utilities

* `SurfaceColorizer`
* `SurfaceClassLookup`
* `SurfaceRenderModeController`

> **REVIEW:** Cross-check with Section 9.2 and AGENTS.md so these class names and layers align with existing FactStore, materialization, and Resource types. Add to Roadmap as an effort when you lock the spec.

---

## 9.1.20 Initial Open Questions

These questions should be resolved during implementation:

* Will version 1 use surface class IDs, prebaked color, or both?
* Will displacement be true vertex displacement or pseudo-relief only?
* Will normal maps be generated CPU-side in version 1?
* How much editor interactivity is required at first pass?
* Should temperature and moisture be treated as standard layers or optional overlays?

> **REVIEW:** Answer these before or at the start of implementation and document decisions in this section or in AGENTS/Roadmap so they are not left to AI or future drift.

---

## 9.1.21 Summary

SurfaceView is the MythicWorldGen surface rendering subsystem.
It exists to make structured world data visible, readable, and attractive on a 3D world surface.

Its success depends on:

* a stable data contract
* a clean CPU/GPU split
* shader simplicity where possible
* validation before rendering
* good debug visibility during development

The first implementation should optimize for clarity, correctness, and portability inside the project architecture, not visual overreach.

---

## 9.2 ASCOPE/PMESII foundation (v0.2)

## 9.2.1 Overview

MythicWorldGen is implemented as a **Godot editor tool with a pure-C# core**. The architecture separates concerns into five layers: a pure domain layer for generation logic, Godot Resources for authored model data, editor tooling for authoring workflows, generated world data as output Resources, and interop layers for external pack exchange.

This structure supports the World Model design (Section 8) by making assumptions explicit, keeping generation logic testable and portable, and providing editor-native authoring surfaces for model packs, rules, and content.

**Documentation roles**: This section (9) describes the conceptual architecture. The single source of truth for folder layout, asset paths, and target file names is [`Docs/ProjectStructure.md`](ProjectStructure.md). Keep Section 9 and ProjectStructure aligned when changing architecture or layout; avoid duplicating long lists in both places.

## 9.2.2 Five-Layer Architecture

### 9.2.2.1 Core Domain

Pure C# classes with no `Node` inheritance unless absolutely necessary. This layer contains:

- **Matrix model**: ASCOPE/PMESII operational matrix (CellKey, WorldElement, NoteEntry)
- **Facts**: FactStore, FactKey, FactValue, FactLockSet, FactPath
- **Generation pipeline**: DeterministicRng, GeneratorPipeline, GeneratorStep, RunLog
- **Choice resolution**: WeightedChoiceResolver, ChoiceTrace, OptionCandidate
- **Rules**: IConstraintRule, VetoRule, ScaleRule, AffinityMatrixRule, DerivedFactRule, RuleRegistry
- **Materialization**: MatrixMaterializer, ElementFactory, NoteFactory
- **Models**: WorldModel, ModelValidator, ModelExplainer, TagCatalog
- **Services**: GenerationService, ModelLoader, WorldExportService

The domain layer is testable, deterministic, and Godot-light. It does not depend on Nodes, SceneTree, or file I/O.

### 9.2.2.2 Model Resources

Godot `Resource` classes for authored model data. Resources serialize automatically, support recursive subresources, save as text-friendly `.tres` files, and are editable in the Inspector. C# Resource types can be exposed in the editor with `[GlobalClass]`.

Key resource types:

- **Schema resources**: GeneratorSchemaResource, GeneratorDefinitionResource, FactDefinitionResource, MaterializationMapResource
- **Content resources**: OptionPoolResource, OptionEntryResource, TagCatalogResource, DomainCatalogResource
- **Rule resources**: RuleSetResource, RuleEntryResource, AffinityMatrixResource
- **Model pack resources**: WorldModelPackResource, RegionTemplateResource, SpeciesFrameworkResource
- **Generated output resources**: GeneratedWorldResource, GeneratedRegionResource, GenerationReportResource

Resources are the primary authoring format for first-party content under `res://MythicGen/Data/Models/`.

### 9.2.2.3 Editor Tooling

A Godot `EditorPlugin` under `addons/mythic_gen/` provides authoring workflows. The plugin adds:

- **Docks**: MainDock, ModelEditorDock, GeneratorDock, MatrixViewerDock
- **Inspector plugins**: ModelPackInspectorPlugin, RuleSetInspectorPlugin, OptionPoolInspectorPlugin
- **Import plugins**: JsonModelImportPlugin, ExternalPackImportPlugin

Editor tooling makes model authoring accessible without hand-editing configuration files. C# editor plugins must be built before enabling in the editor.

### 9.2.2.4 Generated World Data

Output resources representing generated facts, regions, notes, elements, and saved world snapshots. These resources store provenance (seed, generator version, schema version) and can be saved, loaded, and exported.

### 9.2.2.5 Interop and Import/Export

Optional JSON or external pack support for user-created models, modding, and batch import/export. Uses `FileAccess` and `DirAccess` for `user://` data and user-managed packs. Lean on `ResourceLoader`/Resources for project-authored content under `res://`.

User data lives under `user://mythic_gen/` (saves, imported_model_packs, exports, logs) and is distinct from `res://` project content.

## 9.2.3 Architectural Stance

### 9.2.3.1 World State is Explicit

World state is managed through a **FactStore** as the shared truth substrate. Generators do not call each other directly; they read and write facts.

- **FactKey**: Typed wrapper around paths (e.g., `terrain.coastal`)
- **FactValue**: Discriminated value wrapper with strict validators
- **FactStore**: Provides `Get<T>()`, `Set<T>()`, `Lock()`, `IsLocked()`, `Has()`

This structure keeps flexibility while avoiding string typo bugs and making dependencies explicit.

### 9.2.3.2 Generators are Steps

A generator step is a pure object with:

- **Requires**: List of fact keys this step reads
- **Provides**: List of fact keys this step writes
- **Resolve**: Execution method
- **Kind**: Pooled choice / derived computation / materialization pass

The pipeline computes execution order from dependencies, not hand-maintained phase lists.

### 9.2.3.3 Content is Authored as Model Assets

The authoring model is:

- **Schema assets** define which facts exist and which generators populate them
- **Option pool assets** define choices, weights, and tags
- **Rule set assets** define conditional weighting/veto/affinity behavior
- **Model pack assets** bundle a coherent worldview together

This separation means:

- Adding a new economy type is content authoring
- Changing how drought affects settlement is rule authoring
- Adding a new domain like divine legitimacy is schema + content authoring
- Changing engine behavior is rare framework work

### 9.2.3.4 Materialization is a Separate Pass

Generation produces facts. Materialization turns facts into:

- `WorldElement` (placed in matrix cells)
- `NoteEntry` (explanatory text)
- Matrix placement (ASCOPE/PMESII cell assignment)

This separation keeps generation logic clean and allows multiple materialization strategies for the same fact set.

## 9.2.4 ASCOPE/PMESII Matrix

The **ASCOPE/PMESII matrix** is the operational model for organizing generated world elements:

- **ASCOPE** (columns): Areas, Structures, Capabilities, Organizations, People, Events
- **PMESII** (rows): Political, Military, Economic, Social, Information, Infrastructure

Each cell can contain `WorldElement` instances and `NoteEntry` instances. The matrix view is a first-class editor surface that shows:

- Elements placed in cells
- Notes explaining causal relationships
- Coverage and gaps
- Traces back to facts and materialization rules

## 9.2.5 Runtime Flow

The generation flow is:

1. **WorldModelPackResource** loaded
2. **ModelValidator** checks schema, rules, and content consistency
3. **GeneratorPipeline.Build()** orders steps by dependencies
4. **FactStore** initialized (with optional locked facts from user)
5. **Deterministic generator steps** execute in dependency order
6. **Derived facts pass** computes secondary facts
7. **Materialization pass** produces WorldElement, NoteEntry, matrix placement
8. **GeneratedRegionResource** / **GeneratedWorldResource** created
9. **Matrix view** + **export** available

## 9.2.6 First Milestone

The first shipped milestone (**v0.1**) is the **SurfaceView vertical slice** end-to-end: user sets seed and world parameters (e.g. hydrology); deterministic world generator produces a high-detail fantasy world map; feature-detection pipeline detects planet features; shader/GLSL-building pipeline produces shading from that data; result is displayed on a 3D globe with beauty and debug modes. See 9.1 (SurfaceView) above.

Subsequent milestones target:

- **v0.2**: ASCOPE/PMESII-PT model infrastructure (matrix types, fact-driven pipeline, materialization)
- **TBA**: Cosmology (dossier generation) and other generators
- One clean default model pack, one region generator, one matrix viewer, one trace view (rule hits, vetoes, weight changes), one content authoring loop

That broader scope proves the full architecture and provides the foundation for expansion.

## 9.2.7 Design Constraints

### 9.2.7.1 Do Not

- Make generators as `Node` subclasses
- Hardcode option pools in C#
- Use raw string keys only (use typed FactKey with validation)
- Support every possible fantasy ontology in v1
- Expose full advanced model editing before a good default pack exists

### 9.2.7.2 Do

- Keep generation logic pure and testable
- Author content as Resources for first-party packs
- Use JSON for external pack interchange
- Store provenance with all generated outputs
- Make explanation hooks (traces, rule hits) visible in editor UI

## 9.2.8 Next Concrete Step

The next deliverable is a **first-pass C# class list** (approximately 12–15 core classes) defining:

- Class name
- Ownership (which layer/subsystem)
- Primary responsibilities
- Key dependencies

This class list will guide implementation of the fact-driven pipeline, matrix model, and Resource types.

## 9.2.9 Relationship to Project Structure

The detailed folder layout and target structure are documented in [`Docs/ProjectStructure.md`](ProjectStructure.md). This section provides the conceptual architecture; ProjectStructure provides the concrete file organization.

## 9.2.10 Platform and Delivery Strategy

**Current focus**: MythicWorldGen is built and shipped first as a **Godot editor tool and standalone app**. All implementation details in this document and in ProjectStructure describe the Godot-based delivery (Resources, `res://`/`user://`, addons, EditorPlugin).

**Future: Unity plugin**. A Unity editor plugin is intended as a later delivery target. To keep that option viable:

- **Core domain** (Section 9.2.2.1) must remain **engine-agnostic**: no Godot or Unity APIs, no `Node`/`MonoBehaviour`, no engine-specific file paths. The fact-driven pipeline, matrix model, rules, and materialization logic live in pure C# and can be reused by a Unity build.
- **Model data** is currently authored as Godot Resources (`.tres`). A Unity build would use an equivalent authoring format (e.g. ScriptableObjects or JSON-backed assets) and the same neutral schemas; content packs can be shared via the existing JSON interop layer.
- **Editor tooling** (docks, inspectors, importers) is engine-specific. The Godot plugin under `addons/mythic_gen/` is the first implementation; a Unity equivalent would implement the same workflows (model pack editor, rule trace, region generator, matrix viewer) using Unity’s editor APIs.

New work should not hard-code engine-only assumptions in the core domain. Keep engine-specific code in the Resource/asset layer and in the editor UI layer so that a future Unity plugin can swap those layers without rewriting the generation spine.

---

# 10. Species Design Philosophy

## 10.1 Species Must Matter

Sapient species should differ in ways that generate consequences.

Examples:

- A species with very long lifespan may value precedent, memory, and territorial continuity differently from a short-lived species.
- A subterranean species with low birth rates may be militarily conservative but intensely protective of ancestral sites.
- A species created for ritual service may interpret rebellion and self-governance through religious categories others do not share.
- A photosensitive nocturnal species may generate parallel economies and urban forms to a diurnal agrarian majority.

## 10.2 Axes of Species Differentiation

The system should account for differences in:

- lifespan
- maturation age
- fertility and family size
- diet and metabolism
- habitat preference
- disease profile
- mobility and body plan
- magical affinity or resistance
- cognition and memory style
- sleep pattern and activity cycle
- reproduction model
- death and afterlife expectations
- symbolic status in cosmology

## 10.3 Origin Models

Different worlds should support different species origins, such as:

- common ancestry with magical divergence
- separate evolutionary histories
- divine creation by different deities or powers
- crafted servitor peoples who gained autonomy
- cursed or transformed lineages
- planar migrants or incarnated spirits

These origin models should alter social consequences. A species believed to be divinely made as custodians will not occupy the same symbolic role as one widely believed to be descendants of a conquered underworld empire.

---

# 11. Interspecies Contact Model

The generator should model multiple long-term outcomes of interspecies contact, including:

- conquest
- settler colonial expansion
- tribute relationships
- trade interdependence
- ritual segregation
- caste stratification
- military alliance
- legal pluralism
- religious syncretism
- forced assimilation
- parallel societies in shared territory
- genocidal or expulsion events
- mixed frontier identities

The system should not assume the same outcome everywhere. One world region may have deeply syncretic river cities, while another maintains ritual no-contact boundaries enforced by law and sacred taboo.

---

# 12. Conflict Model

Conflict should emerge from understandable tensions rather than default alignment logic.

## 12.1 Structural Sources of Conflict

Possible drivers include:

- competition over arable land, mines, forests, sacred mountains, or mana-rich zones
- incompatible burial or ancestor practices
- differing legal definitions of personhood or property
- memory of enslavement or extermination attempts
- sacred calendars that produce labor or warfare asymmetries
- demographic imbalance between long-lived elites and fast-reproducing populations
- divine mandates or prophecies
- scarcity of magical resources
- monster pressure displacing frontier groups
- climate or magical catastrophe

## 12.2 Why This Matters

A fantasy setting becomes more credible when conflict is rooted in:

- institutions
- ecology
- theology
- material needs
- historical memory

rather than simply "these species hate each other because fantasy."

---

# 13. Religion and Cosmology

Religion should not be a cosmetic list of gods.

The generator should treat religion as a system that explains:

- where life came from
- what death means
- what moral order exists
- which peoples are sacred, profane, chosen, fallen, or dangerous
- why rulers are legitimate or illegitimate
- why monsters exist
- why suffering is interpreted one way rather than another

Different species may:

- worship the same gods differently
- deny each other's spiritual legitimacy
- hold incompatible beliefs about souls, ancestors, and resurrection
- interpret the same cosmic event as either revelation, curse, or fraud

Religious structures should influence law, war, kinship, and diplomacy.

---

# 14. Historical Generation

Fantasy worlds should feel old.

The system should generate usable historical layers such as:

- first settlements
- migrations
- creation-era conflicts
- sacred covenants
- magical disasters
- dynastic unions and fractures
- religious schisms
- monster incursions
- imperial expansion
- colonization waves
- language divergence
- lost cities and broken roads
- collapse and recovery cycles

Current factions should remember history differently. Competing historical memory is a major part of anthropological realism.

---

# 15. Settlement and Political Design

Political formations should arise from species needs, environment, and belief.

Examples:

- A long-lived species with low fertility may favor confederated continuity institutions over rapid dynastic turnover.
- A species dependent on sacred groves may build political legitimacy around ecological stewardship rather than military territory.
- A frontier mixed city might require layered courts because species disagree on marriage, debt, blood-price, or inheritance.
- A magically vulnerable population may rely on temple sovereignty as civil protection.

The point is not novelty for novelty's sake. It is meaningful divergence.

---

# 16. Output Types

MythicWorldGen should eventually support outputs such as:

- world summaries
- regional gazetteers
- faction profiles
- species dossiers
- religious profiles
- conflict maps
- cultural contact reports
- historical timelines
- settlement briefs
- adventure seeds
- ruleset export stubs
- fiction writer packets

---

# 17. Adaptation to Existing Systems

## 17.1 Core Principle

MythicWorldGen should produce **setting content first** and **system-specific expressions second**.

The world should not be written as "Pathfinder with the serial numbers filed off." Instead, it should generate neutral content that can later be mapped into different systems.

## 17.2 What Adaptation Means

Adaptation means:

- converting neutral ancestry/species concepts into a system's playable options
- mapping creatures into system-appropriate stat conventions
- translating magic traditions into compatible schools, traditions, spheres, domains, or tags
- expressing hazards, relics, classes, or cultures in terms a given system can use

## 17.3 What Adaptation Does Not Mean

It does not mean:

- reproducing Golarion, Forgotten Realms, or another proprietary setting
- using trademarked names as default world components
- embedding non-open lore in the core generator
- copying rules text, flavor text, deity writeups, or branded factions

## 17.4 Compatibility Strategy

The generator should support multiple output modes, for example:

- **system-neutral setting mode**
- **Pathfinder-compatible mode**
- **5e-compatible mode**
- **custom studio rules mode**

Each mode should rest on a neutral world model. The compatible modes should be treated as translation or formatting layers rather than core content identity.

## 17.5 Example

A generated species may have neutral world traits such as:

- nocturnal cliff-dwelling omnivores
- low fertility, high ritual ancestor veneration
- taboo against open-water burial
- innate sensitivity to iron-rich environments
- strong oral memory institutions

A Pathfinder-compatible export might then express that through ancestry traits, heritages, feat hooks, and cultural sidebars without making the species a Pathfinder canon people.

---

# 18. License and IP Constraints

## 18.1 Foundational Principle

MythicWorldGen must distinguish between:

- the software
- neutral data structures
- first-party content
- third-party compatibility material
- user-created content
- generated outputs

These should not all be treated as one legal object.

## 18.2 Safe Open Design Direction

The project should be designed so that:

- core code can be open-source under a software license
- neutral schemas can be published openly
- first-party setting packs can use clear content licenses
- compatibility packs can be modular and separately licensed
- generated outputs can carry provenance and attribution metadata

## 18.3 Key Limitations

The project should avoid assuming that open game rules grant permission to use:

- trademarks
- proper nouns tied to proprietary settings
- publisher logos or compatibility marks without compliance
- closed lore text
- distinctive character identities or setting-specific expressions

## 18.4 Practical Licensing Boundary

A compatibility pack should reference only what is actually open under its relevant license and should not import protected setting identity.

This is especially important when building support for games whose mechanics are open in part, but whose world, named deities, iconic factions, or house style remain proprietary.

## 18.5 Design Requirement

The system should make it easy to keep these boundaries visible. Users should be able to tell:

- what content came from MythicWorldGen core
- what content came from a licensed compatibility pack
- what content is original user material
- what attribution is required on export

---

# 19. Openness Strategy

## 19.1 Recommended Separation

The project should separate:

1. **Engine license** for code
2. **Schema/spec license** for neutral definitions
3. **Content licenses** for generated templates, lore seeds, and species packs
4. **Compatibility pack licenses** for ruleset-specific mappings

## 19.2 Why This Matters

This separation allows MythicWorldGen to remain:

- broadly reusable
- legally legible
- easier to extend by contributors
- safer for commercial users

## 19.3 Desired Outcome

A user should be able to:

- build their own world with only first-party open content
- add community packs under their own licenses
- install compatibility packs for rules systems they use
- export a setting packet with the correct notices attached

---

# 20. User Value Proposition

MythicWorldGen offers users:

- fantasy worlds with deeper logic than surface randomizers
- better support for believable cultural difference
- more useful factional and religious tensions
- more serious treatment of species coexistence and conflict
- portable outputs for multiple fantasy game frameworks
- a project structure that respects licensing reality

---

# 21. Example Design Questions the Tool Should Answer

- Why do these two species live apart even though they share a border?
- Why are mixed cities common in one region but absent in another?
- Why does one religion see another species as legally suspect?
- Why do mountain peoples and river peoples tell mutually incompatible origin stories?
- What historical wound still shapes diplomatic behavior?
- How does resurrection, reincarnation, or soul-binding alter social hierarchy?
- What happens when a short-lived expansionist culture borders a long-lived conservative one?
- What kinds of empires emerge when some species can survive magical wastelands and others cannot?

---

# 22. Tone and Thematic Direction

The ideal tone is:

- serious without being joyless
- mythic without being vague
- fantastical without being arbitrary
- conflict-rich without collapsing into edge for its own sake
- scholarly in structure but creatively useful

This is a worldbuilding generator for people who want fantasy settings to feel inhabited by history, belief, and consequence.

---

# 23. Risks

## 23.1 Creative Risk

If species differences are overemphasized, generated settings may become reductive or biologically deterministic.

**Mitigation:** Ensure culture, history, institutions, and local variation remain as important as species-level traits.

## 23.2 Design Risk

If the model becomes too broad, the generator may lose usability.

**Mitigation:** Focus early versions on causal clarity and a limited but powerful range of world profiles.

## 23.3 Licensing Risk

If compatibility support is handled casually, the project may blur the line between open mechanics and protected setting expression.

**Mitigation:** Keep compatibility layers modular, documented, and legally distinct.

## 23.4 Tone Risk

If conflict generation lacks nuance, results may default to cliches or accidental essentialism.

**Mitigation:** Build models for syncretism, coexistence, diplomacy, hybrid identities, and regional variance alongside conflict.

---

# 24. Success Criteria

MythicWorldGen succeeds if users can generate settings where:

- species difference has believable consequences
- cultures feel distinct for structural reasons, not just aesthetics
- religion and cosmology influence politics and daily life
- history explains current tensions
- worlds can be adapted to multiple fantasy systems without inheriting proprietary lore
- licensing boundaries remain clear enough for publication-minded users

---

# 25. One-Sentence Summary

**MythicWorldGen is a procedural fantasy worldbuilding system that treats cosmology, species difference, culture, religion, and history as causally linked forces, producing setting-rich worlds that are adaptable across fantasy rulesets without depending on proprietary setting IP.**

---


# Annex A. Differentiation from StarGen

This annex compares MythicWorldGen to the related project StarGen. It is reference only; the main design document focuses on MythicWorldGen.

## A.1 StarGen's Domain

StarGen is grounded in:

- astrophysics
- stellar and planetary formation
- climate and ecology at scientific scale
- deterministic scientific plausibility
- sci-fi support and speculative realism

## A.2 MythicWorldGen's Domain

MythicWorldGen is grounded in:

- comparative mythology
- anthropology and ethnogenesis
- sacred geography
- historical memory
- symbolic and theological order
- fantasy ecology shaped by metaphysics

## A.3 Shared Philosophy

Both projects share:

- a preference for causal systems over decorative randomness
- support for modular adaptation
- openness to external data and content packs
- an emphasis on user-configurable realism profiles

## A.4 Key Distinction

StarGen asks: what would realistically arise in a scientific universe?

MythicWorldGen asks: what would realistically arise in a fantasy universe if its metaphysical assumptions were treated seriously?
