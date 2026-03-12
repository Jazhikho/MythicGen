# Research Map

This document links research domains to MythicWorldGen subsystems. The goal is not to force the generator to imitate any one scholar or author. The goal is to make the design inputs explicit so future work can borrow, test, combine, or reject them deliberately.

## How to Use This

- Use scholarship for causal models, constraints, vocabulary, and failure cases.
- Use fantasy craft guidance for readability, usability, narrative leverage, and author-facing outputs.
- Treat every source as an input, not a doctrine. Some works are foundational but contested, dated, or partial.

## By Generator Layer

### Cosmology, myth, and sacred geography

- Comparative mythology: origin stories, cosmic order, divine conflict, sacred landscape, afterlife structures.
- Ritual and religion studies: taboo, purity, legitimacy, mediation, sacred time, priesthood, sacrifice.
- Use this layer to shape soul models, resurrection rules, monster ontology, sacred places, and legitimacy claims.

Starter sources:

- Mircea Eliade, *The Sacred and the Profane*.
- Catherine Bell, *Ritual Theory, Ritual Practice*.
- Mary Douglas, *Purity and Danger*.

### Species, ethnogenesis, and interspecies contact

- Anthropology and archaeology: kinship, subsistence, frontier contact, social reproduction, state avoidance, assimilation, boundary maintenance.
- Use this layer to avoid "humans with hats" and to model why groups separate, blend, or dominate.

Starter sources:

- James C. Scott, *Against the Grain*.
- James C. Scott, *The Art of Not Being Governed*.
- David Graeber and David Wengrow, *The Dawn of Everything*.

### Memory, identity, and historical layering

- Collective memory, tradition invention, canon formation, myth-history blending, identity maintenance.
- Use this layer to generate rival histories, sacred calendars, legitimacy narratives, and remembered trauma.

Starter sources:

- Jan Assmann, *Cultural Memory and Early Civilization*.
- Benedict Anderson, *Imagined Communities*.
- Eric Hobsbawm and Terence Ranger, eds., *The Invention of Tradition*.

### Settlement, polity, and conflict

- Political anthropology, agrarian history, legal pluralism, center-periphery dynamics, upland-lowland tensions, institutional coercion.
- Use this layer to model cities, frontier zones, ritual sovereignty, confederations, imperial forms, and conflict drivers.

Starter sources:

- James C. Scott, *Seeing Like a State*.
- Pierre Clastres, *Society Against the State*.
- Richard White, *The Middle Ground*.

### Ecology, lifeways, and material constraints

- Environmental history, cultural ecology, subsistence systems, seasonal labor, disease, mobility, food constraints.
- Use this layer where fantasy species biology and magical landscape must still produce material consequences.

Starter sources:

- Marshall Sahlins, *Stone Age Economics*.
- Alfred W. Crosby, *Ecological Imperialism*.
- Tim Ingold, *The Perception of the Environment*.

### Story authoring and fantasy-facing usefulness

- Fantasy theory, narratology, possible-worlds theory, and practical craft guidance.
- Use this layer to decide how the tool exposes outputs to writers and GMs: what gets surfaced, compressed, or turned into prompts.

Starter sources:

- Farah Mendlesohn, *Rhetorics of Fantasy*.
- Lubomir Dolezel, *Heterocosmica*.
- J. R. R. Tolkien, *On Fairy-Stories*.
- Brandon Sanderson, "Sanderson's First/Second/Third Law" essays and lectures.

## Design Translation Notes

- Scholarship should primarily inform `Schemas/` and `src/domain/`.
- Craft guidance should primarily inform `src/app/`, export templates, and author-facing summaries.
- Some references belong in both places. Example: Sanderson's laws are not domain truth, but they are strong heuristics for how users judge magic systems and world consistency.

## Research Priorities for the Next Efforts

1. World foundations: terminology, provenance, neutral schema vocabulary, and cross-layer invariants.
2. Cosmology engine: ritual theory, purity/taboo, sacred space, soul models, afterlife structures.
3. Species and contact: ethnogenesis, kinship, boundary formation, coexistence, and domination models.
4. History and conflict: cultural memory, tradition invention, frontier institutions, and legal pluralism.
5. Story authoring: export views that produce usable briefs, faction hooks, and contradiction-rich prompts for writers and GMs.

