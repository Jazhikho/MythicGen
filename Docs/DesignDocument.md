# MythicWorldGen

## Design Document

### Working Positioning

**MythicWorldGen** is a procedural worldbuilding program for fantasy settings built around **anthropological realism, cosmological causality, and cross-system adaptability**.

Where **StarGen** begins from astronomy, physics, ecology, and the material constraints of a scientific universe, MythicWorldGen begins from **mythic cosmology, social formation, interspecies coexistence, historical memory, and metaphysical constraints**.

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

# 2. Core Design Pillars

## 2.1 Anthropological Realism

Cultures should not be defined by a single trait or aesthetic. Generated peoples should have:

- subsistence strategies
- kinship structures
- religious explanations of the world
- law, taboo, ritual, and inheritance patterns
- historical trauma and collective memory
- relationships to place, labor, death, and outsiders

Different species should not merely be "humans with hats." Their biology, metaphysical origin, lifespan, reproduction, cognition, bodily needs, and vulnerability to magic should alter social outcomes.

## 2.2 Cosmological Causality

Fantasy worlds assume a cosmological order. MythicWorldGen treats that order as generative rather than decorative.

Questions the system should answer include:

- Are species the result of evolution, divine craft, magical divergence, curses, or fragmented primal ancestors?
- Do souls reincarnate, pass to afterlives, become ghosts, feed gods, or dissolve into ambient magic?
- Is death reversible, and for whom?
- Are monsters separate species, fallen peoples, spirit manifestations, or ecological consequences of magical imbalance?
- Is geography natural, sacred, cursed, or recently reshaped by supernatural events?

Cosmology should meaningfully affect culture, politics, economics, and conflict.

## 2.3 Interspecies Friction as a Feature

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

## 2.4 Setting-Agnostic Compatibility

MythicWorldGen should produce world content that can be adapted to different fantasy rulesets without reproducing proprietary settings.

It should support outputs suitable for:

- Pathfinder-compatible products
- 5e-compatible products
- system-neutral campaign guides
- CRPG setting bibles
- strategy game faction packs
- novel planning documents

Compatibility should emerge from **translation layers and neutral schemas**, not from embedding another publisher's lore.

## 2.5 License-Aware Openness

The project should be intentionally structured so that its code, neutral schemas, and first-party content can be licensed clearly, while third-party compatibility material remains modular and separate.

---

# 3. Problem Statement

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

# 4. Product Identity

## 4.1 What MythicWorldGen Is

A procedural worldbuilding platform for fantasy settings that prioritizes:

- mythic structure
- anthropological plausibility
- interspecies dynamics
- historical generation
- ruleset portability

## 4.2 What MythicWorldGen Is Not

It is not:

- a clone of Pathfinder, D&D, or any one fantasy game line
- a generator for one publisher's official setting
- a simple random-table tool for names and taverns only
- a universal simulation of every metaphysical possibility at once
- a replacement for creative authorship

---

# 5. Design Goals

1. **Generate fantasy settings with deep internal logic**.
2. **Represent species as materially and culturally consequential**.
3. **Model cultural contact, mistrust, assimilation, segregation, and syncretism**.
4. **Allow multiple origin models for species and monsters**.
5. **Support adaptation to open and semi-open rules ecosystems without importing setting IP**.
6. **Keep licensing boundaries visible and enforceable**.
7. **Produce outputs usable by designers, writers, and GMs with minimal cleanup**.

---

# 6. Differentiation from StarGen

## 6.1 StarGen's Domain

StarGen is grounded in:

- astrophysics
- stellar and planetary formation
- climate and ecology at scientific scale
- deterministic scientific plausibility
- sci-fi support and speculative realism

## 6.2 MythicWorldGen's Domain

MythicWorldGen is grounded in:

- comparative mythology
- anthropology and ethnogenesis
- sacred geography
- historical memory
- symbolic and theological order
- fantasy ecology shaped by metaphysics

## 6.3 Shared Philosophy

Both projects share:

- a preference for causal systems over decorative randomness
- support for modular adaptation
- openness to external data and content packs
- an emphasis on user-configurable realism profiles

## 6.4 Key Distinction

StarGen asks:

- what would realistically arise in a scientific universe?

MythicWorldGen asks:

- what would realistically arise in a fantasy universe if its metaphysical assumptions were treated seriously?

---

# 7. High-Level World Model

MythicWorldGen should treat fantasy worlds as the product of layered interaction among:

1. **Cosmology**
2. **Geography and magical landscape**
3. **Species origins and constraints**
4. **Ecology**
5. **Culture and social organization**
6. **Religion and cosmological interpretation**
7. **Political formation**
8. **Historical events and memory**
9. **Current pressures and conflict zones**
10. **Adventure opportunities**

Each layer should influence the next, and later layers should be able to feed back into earlier ones where appropriate.

---

# 8. Species Design Philosophy

## 8.1 Species Must Matter

Sapient species should differ in ways that generate consequences.

Examples:

- A species with very long lifespan may value precedent, memory, and territorial continuity differently from a short-lived species.
- A subterranean species with low birth rates may be militarily conservative but intensely protective of ancestral sites.
- A species created for ritual service may interpret rebellion and self-governance through religious categories others do not share.
- A photosensitive nocturnal species may generate parallel economies and urban forms to a diurnal agrarian majority.

## 8.2 Axes of Species Differentiation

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

## 8.3 Origin Models

Different worlds should support different species origins, such as:

- common ancestry with magical divergence
- separate evolutionary histories
- divine creation by different deities or powers
- crafted servitor peoples who gained autonomy
- cursed or transformed lineages
- planar migrants or incarnated spirits

These origin models should alter social consequences. A species believed to be divinely made as custodians will not occupy the same symbolic role as one widely believed to be descendants of a conquered underworld empire.

---

# 9. Interspecies Contact Model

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

# 10. Conflict Model

Conflict should emerge from understandable tensions rather than default alignment logic.

## 10.1 Structural Sources of Conflict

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

## 10.2 Why This Matters

A fantasy setting becomes more credible when conflict is rooted in:

- institutions
- ecology
- theology
- material needs
- historical memory

rather than simply "these species hate each other because fantasy."

---

# 11. Religion and Cosmology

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

# 12. Historical Generation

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

# 13. Settlement and Political Design

Political formations should arise from species needs, environment, and belief.

Examples:

- A long-lived species with low fertility may favor confederated continuity institutions over rapid dynastic turnover.
- A species dependent on sacred groves may build political legitimacy around ecological stewardship rather than military territory.
- A frontier mixed city might require layered courts because species disagree on marriage, debt, blood-price, or inheritance.
- A magically vulnerable population may rely on temple sovereignty as civil protection.

The point is not novelty for novelty's sake. It is meaningful divergence.

---

# 14. Output Types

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

# 15. Adaptation to Existing Systems

## 15.1 Core Principle

MythicWorldGen should produce **setting content first** and **system-specific expressions second**.

The world should not be written as "Pathfinder with the serial numbers filed off." Instead, it should generate neutral content that can later be mapped into different systems.

## 15.2 What Adaptation Means

Adaptation means:

- converting neutral ancestry/species concepts into a system's playable options
- mapping creatures into system-appropriate stat conventions
- translating magic traditions into compatible schools, traditions, spheres, domains, or tags
- expressing hazards, relics, classes, or cultures in terms a given system can use

## 15.3 What Adaptation Does Not Mean

It does not mean:

- reproducing Golarion, Forgotten Realms, or another proprietary setting
- using trademarked names as default world components
- embedding non-open lore in the core generator
- copying rules text, flavor text, deity writeups, or branded factions

## 15.4 Compatibility Strategy

The generator should support multiple output modes, for example:

- **system-neutral setting mode**
- **Pathfinder-compatible mode**
- **5e-compatible mode**
- **custom studio rules mode**

Each mode should rest on a neutral world model. The compatible modes should be treated as translation or formatting layers rather than core content identity.

## 15.5 Example

A generated species may have neutral world traits such as:

- nocturnal cliff-dwelling omnivores
- low fertility, high ritual ancestor veneration
- taboo against open-water burial
- innate sensitivity to iron-rich environments
- strong oral memory institutions

A Pathfinder-compatible export might then express that through ancestry traits, heritages, feat hooks, and cultural sidebars without making the species a Pathfinder canon people.

---

# 16. License and IP Constraints

## 16.1 Foundational Principle

MythicWorldGen must distinguish between:

- the software
- neutral data structures
- first-party content
- third-party compatibility material
- user-created content
- generated outputs

These should not all be treated as one legal object.

## 16.2 Safe Open Design Direction

The project should be designed so that:

- core code can be open-source under a software license
- neutral schemas can be published openly
- first-party setting packs can use clear content licenses
- compatibility packs can be modular and separately licensed
- generated outputs can carry provenance and attribution metadata

## 16.3 Key Limitations

The project should avoid assuming that open game rules grant permission to use:

- trademarks
- proper nouns tied to proprietary settings
- publisher logos or compatibility marks without compliance
- closed lore text
- distinctive character identities or setting-specific expressions

## 16.4 Practical Licensing Boundary

A compatibility pack should reference only what is actually open under its relevant license and should not import protected setting identity.

This is especially important when building support for games whose mechanics are open in part, but whose world, named deities, iconic factions, or house style remain proprietary.

## 16.5 Design Requirement

The system should make it easy to keep these boundaries visible. Users should be able to tell:

- what content came from MythicWorldGen core
- what content came from a licensed compatibility pack
- what content is original user material
- what attribution is required on export

---

# 17. Openness Strategy

## 17.1 Recommended Separation

The project should separate:

1. **Engine license** for code
2. **Schema/spec license** for neutral definitions
3. **Content licenses** for generated templates, lore seeds, and species packs
4. **Compatibility pack licenses** for ruleset-specific mappings

## 17.2 Why This Matters

This separation allows MythicWorldGen to remain:

- broadly reusable
- legally legible
- easier to extend by contributors
- safer for commercial users

## 17.3 Desired Outcome

A user should be able to:

- build their own world with only first-party open content
- add community packs under their own licenses
- install compatibility packs for rules systems they use
- export a setting packet with the correct notices attached

---

# 18. User Value Proposition

MythicWorldGen offers users:

- fantasy worlds with deeper logic than surface randomizers
- better support for believable cultural difference
- more useful factional and religious tensions
- more serious treatment of species coexistence and conflict
- portable outputs for multiple fantasy game frameworks
- a project structure that respects licensing reality

---

# 19. Example Design Questions the Tool Should Answer

- Why do these two species live apart even though they share a border?
- Why are mixed cities common in one region but absent in another?
- Why does one religion see another species as legally suspect?
- Why do mountain peoples and river peoples tell mutually incompatible origin stories?
- What historical wound still shapes diplomatic behavior?
- How does resurrection, reincarnation, or soul-binding alter social hierarchy?
- What happens when a short-lived expansionist culture borders a long-lived conservative one?
- What kinds of empires emerge when some species can survive magical wastelands and others cannot?

---

# 20. Tone and Thematic Direction

The ideal tone is:

- serious without being joyless
- mythic without being vague
- fantastical without being arbitrary
- conflict-rich without collapsing into edge for its own sake
- scholarly in structure but creatively useful

This is a worldbuilding generator for people who want fantasy settings to feel inhabited by history, belief, and consequence.

---

# 21. Risks

## 21.1 Creative Risk

If species differences are overemphasized, generated settings may become reductive or biologically deterministic.

**Mitigation:** Ensure culture, history, institutions, and local variation remain as important as species-level traits.

## 21.2 Design Risk

If the model becomes too broad, the generator may lose usability.

**Mitigation:** Focus early versions on causal clarity and a limited but powerful range of world profiles.

## 21.3 Licensing Risk

If compatibility support is handled casually, the project may blur the line between open mechanics and protected setting expression.

**Mitigation:** Keep compatibility layers modular, documented, and legally distinct.

## 21.4 Tone Risk

If conflict generation lacks nuance, results may default to cliches or accidental essentialism.

**Mitigation:** Build models for syncretism, coexistence, diplomacy, hybrid identities, and regional variance alongside conflict.

---

# 22. Success Criteria

MythicWorldGen succeeds if users can generate settings where:

- species difference has believable consequences
- cultures feel distinct for structural reasons, not just aesthetics
- religion and cosmology influence politics and daily life
- history explains current tensions
- worlds can be adapted to multiple fantasy systems without inheriting proprietary lore
- licensing boundaries remain clear enough for publication-minded users

---

# 23. One-Sentence Summary

**MythicWorldGen is a procedural fantasy worldbuilding system that treats cosmology, species difference, culture, religion, and history as causally linked forces, producing setting-rich worlds that are adaptable across fantasy rulesets without depending on proprietary setting IP.**

---

# 24. Optional Alternative Names

If a stronger name than MythicWorldGen is desired, possibilities include:

- MythForge
- WorldMyth Engine
- ElderWeave
- Realmsmith
- Mythos Weave
- SagaRoot
- DeepRealm Generator
- Hearth and Ruin
- Theopoeia Engine

The final name should emphasize that the project is not merely "fantasy StarGen" but a separate line of simulation grounded in mythic and anthropological realism.
