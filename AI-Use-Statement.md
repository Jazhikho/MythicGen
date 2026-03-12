# MythicWorldGen AI Use Statement

## Purpose

This document defines how AI may be used in MythicWorldGen. The goal is disciplined, transparent, human-directed use of AI in a project that deals with mythic cosmology, species formation, religion, historical conflict, anthropological framing, and licensing-aware exports.

MythicWorldGen permits AI assistance. It does not permit AI to replace authorship, judgment, source verification, bias review, licensing review, or release approval.

## Core Standard

AI is an assistive tool inside a human-led workflow.

AI may help with:

- exploration
- drafting
- transformation
- testing support
- critique
- formatting
- structured ideation

AI may not be treated as the final authority for:

- ontology design
- culture or species modeling
- claims about anthropological realism or plausibility
- factual or scholarly claims
- legal or licensing judgments
- publication or release decisions
- final research conclusions

Human agency is mandatory at every decisive stage.

## Project-Specific Risk Areas

Because MythicWorldGen addresses culture, species, religion, history, and interspecies contact, AI use requires tighter review than in a purely technical utility project.

AI assistance is acceptable for bounded support tasks such as:

- code scaffolding
- refactoring suggestions
- unit test drafts
- documentation cleanup
- schema comparison drafts
- export formatting support
- structured critique of generator assumptions
- edge-case brainstorming
- candidate examples that will be reviewed and rewritten

AI assistance requires elevated scrutiny for:

- cosmology framing
- species origin concepts
- culture and contact systems
- religion and ritual modeling
- conflict generation
- tutorial and release copy
- example outputs intended for public distribution

In these areas, human authors must directly audit for stereotype drift, flattening, accidental essentialism, unsupported claims, and proprietary setting imitation before material is kept.

## Restricted Uses

AI-assisted material must not be shipped if it has not been substantively reviewed by a human.

AI must not be used as the primary authority for:

- source citations presented as verified scholarship
- claims of realism without human justification
- compatibility or licensing conclusions
- final public or academic claims
- final release approval
- protected-setting imitation or distinctive proprietary style mimicry

## Required Human Review Chain

All meaningful AI-assisted outputs must pass through this sequence:

**Human task definition -> AI assistance -> human review -> human revision or integration -> validation -> human approval**

This applies to shipped code, public writing, release materials, research notes used for design claims, and end-user-facing generated content.

## Substantive Transformation Rule

Minor cleanup is not enough when AI contribution is substantial.

AI-assisted output may be kept only if a human has done at least one of the following:

- substantial rewriting
- structural reorganization
- integration into a larger human-authored system
- explicit testing and correction against defined criteria
- selection among alternatives using human judgment
- adaptation into a form not determined solely by the AI output

## Research and Verification Rules

AI is not a source.

If AI suggests facts, citations, comparative claims, anthropological framing, or licensing interpretations, a human must verify them against acceptable sources before the project treats them as true. Research-derived claims should remain traceable through the `Sources/` workflow and related release documentation.

Distinguish clearly between:

- verified scholarship
- craft heuristics
- speculative design inspiration
- AI-generated suggestions

## Provenance and Recordkeeping

MythicWorldGen already records deterministic generation provenance for world outputs. AI use provenance must be tracked separately.

For each significant AI-assisted artifact, record at minimum:

- date
- tool or model used
- task purpose
- input materials used
- what AI produced
- what the user accepted
- what the user rejected
- what the user changed
- validation method used
- final approver

Repository location for this log: `Docs/AI-Assistance-Log.md`

## Disclosure Standard

Meaningful AI assistance should be disclosed when relevant in:

- repository policy and contributor guidance
- public-facing product or release materials
- research or academic methods notes
- collaborative contribution contexts

Minimum disclosure position for this repository:

> AI-assisted development note: AI tools may be used for bounded support tasks such as scaffolding, refactoring suggestions, test drafting, documentation support, and structured ideation. Core design decisions, source verification, validation, integration, final edits, and release approval remain human-led. No AI-assisted output should be shipped without human review and substantive revision, testing, or rejection.

## Bias, Licensing, and Release Review

Before release, AI-assisted material must be checked for:

- hallucinated facts or unverifiable citations
- shallow or generic prose
- cultural flattening or stereotype drift
- biological determinism disguised as realism
- contradictions with project goals or system rules
- protected-setting imitation
- unsupported licensing claims
- polished but unusable output

Any output that fails these checks must be revised or discarded.

## Contributor Responsibilities

Contributors who use AI must:

- disclose meaningful AI assistance when relevant
- verify behavior, claims, and citations
- avoid unverifiable sources and licensing assertions
- avoid protected-setting imitation
- ensure submissions meet project standards without relying on AI authority
- record significant AI-assisted artifacts in `Docs/AI-Assistance-Log.md`

## Internal Summary

MythicWorldGen uses AI as a bounded tool within a human-led workflow. AI may accelerate drafting, coding, testing support, formatting, and critique, but it may not replace authorship, validation, source review, bias review, licensing judgment, or release approval. For a project making claims about mythic causality, culture, species, religion, and historical conflict, human review and accountability remain mandatory.
