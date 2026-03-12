using System;
using System.Collections.Generic;
using MythicWorldGen.Domain.Rng;
using MythicWorldGen.Domain.World;

namespace MythicWorldGen.Domain.Cosmology;

/// <summary>
/// Generates a deterministic release-grade cosmology dossier from a world generation specification.
/// </summary>
public sealed class CosmologyGenerator : IWorldGenerator<WorldGenerationSpec, WorldProfile>
{
    /// <inheritdoc />
    public WorldProfile Generate(WorldGenerationSpec spec, SeededRng rng)
    {
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec));
        }

        if (rng == null)
        {
            throw new ArgumentNullException(nameof(rng));
        }

        spec.Validate();

        CosmologyArchetype archetype = CosmologyArchetypeCatalog.GetById(spec.CosmologyArchetypeId);
        CosmologyDossier dossier = BuildDossier(spec.WorldName, archetype, rng);

        WorldProfile worldProfile = new WorldProfile();
        worldProfile.WorldName = spec.WorldName;
        worldProfile.GenerationSpec = spec;
        worldProfile.Provenance = GeneratorProvenance.Create(spec.Seed, "domain.cosmology.generator", archetype.Id);
        worldProfile.CosmologyDossier = dossier;
        return worldProfile;
    }

    private static CosmologyDossier BuildDossier(string worldName, CosmologyArchetype archetype, SeededRng rng)
    {
        if (string.Equals(archetype.Id, CosmologyArchetypeCatalog.CyclicalCosmosId, StringComparison.Ordinal))
        {
            return BuildFromDefinition(worldName, archetype, rng, CreateCyclicalDefinition());
        }

        if (string.Equals(archetype.Id, CosmologyArchetypeCatalog.CovenantCosmosId, StringComparison.Ordinal))
        {
            return BuildFromDefinition(worldName, archetype, rng, CreateCovenantDefinition());
        }

        if (string.Equals(archetype.Id, CosmologyArchetypeCatalog.BrokenCosmosId, StringComparison.Ordinal))
        {
            return BuildFromDefinition(worldName, archetype, rng, CreateBrokenDefinition());
        }

        throw new InvalidOperationException($"Unsupported archetype: {archetype.Id}");
    }

    private static CosmologyDossier BuildFromDefinition(string worldName, CosmologyArchetype archetype, SeededRng rng, ArchetypeDefinition definition)
    {
        CosmologyDossier dossier = new CosmologyDossier();
        dossier.Archetype = archetype;
        dossier.CreationOriginFrame = Choose(rng, "creation", definition.CreationOrigins).Replace("{world}", worldName, StringComparison.Ordinal);
        dossier.DivineOrder = CreateDivineOrder(
            Choose(rng, "divine_arrangement", definition.DivineArrangements),
            Choose(rng, "divine_legitimacy", definition.DivineLegitimacies),
            Choose(rng, "divine_ritual", definition.DivineRituals),
            Choose(rng, "divine_failure", definition.DivineFailures));
        dossier.SoulModel = CreateSoulModel(
            Choose(rng, "soul_origin", definition.SoulOrigins),
            Choose(rng, "soul_path", definition.SoulPaths),
            Choose(rng, "soul_ancestor", definition.AncestorRelations),
            Choose(rng, "soul_risk", definition.SoulRisks));
        dossier.ResurrectionRules = CreateResurrection(
            definition.ResurrectionPossible,
            Choose(rng, "resurrection_access", definition.ResurrectionAccess),
            Choose(rng, "resurrection_cost", definition.ResurrectionCosts),
            Choose(rng, "resurrection_social", definition.ResurrectionConsequences));
        dossier.SacredGeography = CreateSacredGeography(
            Choose(rng, "geo_pattern", definition.GeographyPatterns),
            Choose(rng, "geo_sites", definition.GeographySites),
            Choose(rng, "geo_pilgrimage", definition.GeographyPilgrimages),
            Choose(rng, "geo_taboo", definition.GeographyTaboos));
        dossier.MonsterOntology = CreateMonsterOntology(
            Choose(rng, "monster_origin", definition.MonsterOrigins),
            Choose(rng, "monster_classification", definition.MonsterClassifications),
            Choose(rng, "monster_containment", definition.MonsterContainments));
        AddRange(dossier.CosmologicalTensions, ChooseMany(rng, "tensions", definition.Tensions, 2));
        AddRange(dossier.StoryHooks.Hooks, ChooseMany(rng, "hooks", definition.Hooks, 2, worldName));
        AddRange(dossier.StoryHooks.PromptQuestions, ChooseMany(rng, "prompts", definition.Prompts, 2));
        AddRange(dossier.FutureImplications, ChooseMany(rng, "future", definition.FutureImplications, 2));
        return dossier;
    }

    private static ArchetypeDefinition CreateCyclicalDefinition()
    {
        return new ArchetypeDefinition
        {
            CreationOrigins = CreateList(
                "The world renews itself whenever the old age completes its final procession and folds back into first dawn.",
                "Creation is an endless sequence of harvests, burnings, and returns, each age inheriting debts from the last."),
            DivineArrangements = CreateList(
                "The gods occupy recurring offices rather than permanent personalities.",
                "Divine powers ascend and descend in authority as the ages turn."),
            DivineLegitimacies = CreateList(
                "Rulers are legitimate only while they keep the calendar, rites, and succession of the returning age intact.",
                "Communities are judged by whether they remember the right sequence of endings and beginnings."),
            DivineRituals = CreateList(
                "Seasonal rites keep the heavens in motion and prevent cosmic drift.",
                "Public mourning and renewal festivals are treated as labor that sustains the world."),
            DivineFailures = CreateList(
                "Skipped rites cause births, harvests, and political transitions to fall out of sequence.",
                "Failed observance leaves ghosts and famines accumulating instead of cycling away."),
            SoulOrigins = CreateList(
                "Souls are fragments of previous ages carried forward into new births.",
                "Every soul is woven from ancestral memory and returned when the cycle requires it."),
            SoulPaths = CreateList(
                "The dead pass through remembrance before re-entering the cycle through kin, place, or season.",
                "Souls circulate through stations and are weighed by whether they helped the world continue turning."),
            AncestorRelations = CreateList(
                "Ancestors warn the living when ritual cadence begins to slip.",
                "The honored dead witness marriages, succession, and land claims."),
            SoulRisks = CreateList(
                "Improper burial can trap a soul outside the cycle as a hungry remnant.",
                "Those denied remembrance become hostile to the living order."),
            ResurrectionPossible = true,
            ResurrectionAccess = CreateList(
                "Resurrection is permitted only before the soul fully rejoins the cycle and only through communal rites.",
                "Priests may recall the recently dead during liminal festivals if the community accepts the burden."),
            ResurrectionCosts = CreateList(
                "Each return displaces another expected renewal, creating a deferred debt in the calendar.",
                "The revived must surrender ordinary inheritance claims because they stepped outside the sequence."),
            ResurrectionConsequences = CreateList(
                "The resurrected are revered and distrusted as living interruptions in proper timing.",
                "Returned people often become ritual mediators because ordinary kinship no longer fits them."),
            GeographyPatterns = CreateList(
                "Sacred geography follows circuits of roads, river bends, and mountain passes used in recurring rites.",
                "The holiest places are thresholds where one season visibly yields to another."),
            GeographySites = CreateList(
                "Stone rings, ancestor mounds, and time-marking shrines anchor the cycle in visible form.",
                "Temples stand where the same omen is said to recur each generation."),
            GeographyPilgrimages = CreateList(
                "Pilgrimage retraces the same route in the same order each year so memory and motion align.",
                "Communities circulate relics between shrines instead of treating one center as permanently supreme."),
            GeographyTaboos = CreateList(
                "Reversing procession order is taboo because it confuses the world's return paths.",
                "Settling permanently in liminal sites is forbidden because those places must remain available to the turning cycle."),
            MonsterOrigins = CreateList(
                "Monsters arise when debts from prior ages are not discharged and return in embodied form.",
                "Aberrations are souls or places left out of the cycle long enough to become hostile."),
            MonsterClassifications = CreateList(
                "Monsters are classified by which phase of the cycle they disrupt.",
                "The monstrous is sorted by whether it belongs to the past age, current age, or no rightful age."),
            MonsterContainments = CreateList(
                "Containment means restoring timing, burial, and ritual sequence rather than merely killing the creature.",
                "Communities use processions and seasonal expulsions to move monsters back toward their proper station."),
            Tensions = CreateList(
                "Elites argue over who has authority to declare that one age has ended and another begun.",
                "A famine-stricken region claims the cycle is broken while the priesthood insists the rites are merely incomplete.",
                "Ancestor cults compete over whose memory institutions best preserve the order of return."),
            Hooks = CreateList(
                "In {world}, a pilgrimage road has stopped producing its expected omens, and factions disagree whether to repair it or abandon the cycle entirely.",
                "A resurrected elder claims the next renewal must be prevented or the world will repeat an ancient injustice.",
                "A monster thought to be an unpaid debt of a prior age is demanding recognition rather than exile."),
            Prompts = CreateList(
                "Who benefits when society believes the cycle is still functioning?",
                "What happens to people whose grief refuses the demand to let the dead return?",
                "Which institution owns the calendar, and what does that control buy it politically?"),
            FutureImplications = CreateList(
                "Later species and polities should be evaluated by how they keep, exploit, or resist ritual repetition.",
                "Future conflict systems should track disputes over sacred timing, burial order, and succession legitimacy."),
        };
    }

    private static ArchetypeDefinition CreateCovenantDefinition()
    {
        return new ArchetypeDefinition
        {
            CreationOrigins = CreateList(
                "The world was founded through a binding pact that gave each power, people, and landscape a lawful place.",
                "Existence persists because the original vows still hold, and each generation inherits them whether it agrees or not."),
            DivineArrangements = CreateList(
                "Divine powers are arranged like witnesses, guarantors, and judges to an ancient covenant.",
                "The gods are less a family than a legal order, each authority bounded by oath and jurisdiction."),
            DivineLegitimacies = CreateList(
                "Mortal legitimacy depends on keeping sworn obligations to land, ancestors, strangers, and the divine order.",
                "Rulers remain lawful only while they can prove they uphold the first settlement between heaven and earth."),
            DivineRituals = CreateList(
                "Ritual is treated as contract maintenance: public recitation, witness, offering, and renewal of terms.",
                "Festivals function as periodic reaffirmations of the world's founding obligations."),
            DivineFailures = CreateList(
                "Broken vows bring visible disorder: failed harvests, judicial collapse, and divine silence.",
                "When obligations are neglected, formerly protected places become legally and spiritually exposed."),
            SoulOrigins = CreateList(
                "Souls are entrusted charges carrying obligations inherited from the first covenant.",
                "Every soul is a witness-bearing spark whose memory can testify after death."),
            SoulPaths = CreateList(
                "The dead enter a court of remembrance where obligations are measured before rest or reassignment.",
                "After death, souls pass to custodial houses of judgment and are returned only if a vow still binds them."),
            AncestorRelations = CreateList(
                "Ancestors serve as witnesses whose approval strengthens inheritance, marriage, and treaty claims.",
                "The honored dead are invoked to certify whether the living are keeping faith with the old terms."),
            SoulRisks = CreateList(
                "Souls that die under oath-breaking can become hostile testimony that haunts lineages and institutions.",
                "The greatest metaphysical risk is becoming forsworn: remembered, named, and cut off from rightful rest."),
            ResurrectionPossible = true,
            ResurrectionAccess = CreateList(
                "Resurrection is reserved for people whose unfinished obligations are judged too important to leave unresolved.",
                "Only sanctified mediators may petition for a return before the witnesses of the covenant."),
            ResurrectionCosts = CreateList(
                "A return requires compensating offerings and a rewritten social contract that records altered status.",
                "The revived owe service until the obligation that recalled them is publicly fulfilled."),
            ResurrectionConsequences = CreateList(
                "The resurrected are living legal anomalies whose testimony carries great weight but uncertain trust.",
                "Families fear a returned relative because it may expose generations of concealed oath-breaking."),
            GeographyPatterns = CreateList(
                "Sacred geography follows lines of jurisdiction: boundary stones, witness hills, river fords, and covenant groves.",
                "Holy places are where an original promise is believed to have been spoken, signed, or enforced."),
            GeographySites = CreateList(
                "Boundary shrines, oath halls, and witness trees are anchors of the world's legitimacy.",
                "Temple archives preserve relics of the first agreements and function as sacred law stores."),
            GeographyPilgrimages = CreateList(
                "Pilgrimage retraces lines of promise and renews obligations at each station.",
                "Whole communities travel to witness sites where broken agreements are formally mended."),
            GeographyTaboos = CreateList(
                "Moving boundary stones is treated as both treason and blasphemy.",
                "No one may build over witness sites without ritual transfer of the obligations bound there."),
            MonsterOrigins = CreateList(
                "Monsters are framed as covenant violators, oath predators, or beings never granted a lawful station.",
                "Aberrations emerge where sacred obligations have been denied long enough for the world to become hostile."),
            MonsterClassifications = CreateList(
                "Monsters are classified by what law or promise they transgress.",
                "The monstrous is defined by illegitimacy rather than shape alone."),
            MonsterContainments = CreateList(
                "Containment requires judgment, naming, and restoration of the broken obligation that fed the creature.",
                "Communities answer monsters with sworn patrols, testimony rites, and public reparations."),
            Tensions = CreateList(
                "Rival institutions preserve conflicting versions of the founding covenant and justify incompatible laws from them.",
                "A marginalized community claims the current order rests on a covenant it never consented to.",
                "Miracles have stopped at a witness site, raising questions about whether the covenant still holds."),
            Hooks = CreateList(
                "In {world}, a ruler seeks to resurrect a dead oathkeeper before a treaty expires, but the witnesses disagree about the price.",
                "A monster is attacking only settlements built on disputed boundary lines, and priests insist the attacks are lawful judgment.",
                "A newly discovered archive suggests a major people were excluded from the original settlement of the world."),
            Prompts = CreateList(
                "Who gets to interpret the founding promise, and who is forced to live under that interpretation?",
                "What happens when justice and cosmic stability point toward different decisions?",
                "Which obligations remain sacred long after they cease being humane?"),
            FutureImplications = CreateList(
                "Later settlement systems should model legal pluralism, witness institutions, and contested legitimacy.",
                "Conflict generators should track treaty memory, exclusion, and the political use of sacred records."),
        };
    }

    private static ArchetypeDefinition CreateBrokenDefinition()
    {
        return new ArchetypeDefinition
        {
            CreationOrigins = CreateList(
                "The world is what remained after an original unity was shattered by war, betrayal, or impossible sacrifice.",
                "Reality endures on repaired seams, and every culture lives in the debris of a catastrophic break."),
            DivineArrangements = CreateList(
                "The divine order is fragmented: absent gods, maimed powers, and institutions built around partial truths.",
                "Cosmic authority is divided among repairers, exploiters, and deniers of the ancient fracture."),
            DivineLegitimacies = CreateList(
                "Mortal legitimacy depends on whether a people claims to mend the wound, endure it, or profit from it.",
                "Rulers justify themselves by promising protection from the break's lingering corruption."),
            DivineRituals = CreateList(
                "Ritual focuses on sealing tears, cleansing corruption, and remembering what was lost without reopening it.",
                "Public rites alternate between mourning the rupture and harvesting surviving power from it."),
            DivineFailures = CreateList(
                "When the order fails, reality thins: ghosts linger, laws unravel, and monsters cross old fault lines.",
                "Neglect allows fracture zones to expand into politics, ecology, and kinship alike."),
            SoulOrigins = CreateList(
                "Souls are treated as shards of an original whole, each carrying damage as well as identity.",
                "Every soul is born marked by the ancient break and spends life negotiating inherited fracture."),
            SoulPaths = CreateList(
                "The dead do not travel one clean road; they are pulled toward competing remnants of the world before the fall.",
                "Death exposes souls to old fractures, so the afterlife is navigated rather than simply entered."),
            AncestorRelations = CreateList(
                "Ancestors are revered as survivors who learned how to remain themselves in a wounded cosmos.",
                "The dead are consulted for knowledge of fracture zones, lost roads, and the cost of failed repair."),
            SoulRisks = CreateList(
                "Souls can splinter into echoes or predatory remnants tied to sites of ancient ruin.",
                "Unprotected death risks dissolution into ambient catastrophe rather than orderly rest."),
            ResurrectionPossible = true,
            ResurrectionAccess = CreateList(
                "Resurrection is possible only through unstable remnants of pre-fall power or dangerous acts of repair.",
                "Only those retrieved before their souls splinter completely may be returned."),
            ResurrectionCosts = CreateList(
                "Each return risks reopening a sealed fracture or importing corruption into the living community.",
                "The revived often lose memory, identity, or bodily wholeness because death was not cleanly reversible."),
            ResurrectionConsequences = CreateList(
                "The resurrected are valued as proof that repair is possible and feared as carriers of what broke the world.",
                "Returned people become symbols in struggles over whether the world should be healed or exploited."),
            GeographyPatterns = CreateList(
                "Sacred geography follows scars: broken mountains, ash deserts, drowned sanctuaries, and repaired fault shrines.",
                "Holy maps distinguish safe ground, wounded ground, and places where the old world still bleeds through."),
            GeographySites = CreateList(
                "Seal-stones, reliquaries of the lost age, and guarded fracture mouths are the most consequential sacred sites.",
                "Ruined capitals and failed heavens function as pilgrimage destinations and warning monuments alike."),
            GeographyPilgrimages = CreateList(
                "Pilgrimage traces the edges of catastrophe and brings back witness, relics, or repair knowledge.",
                "Communities send specialists to maintain the seals that keep old damage contained."),
            GeographyTaboos = CreateList(
                "Mining or settlement at fracture sites is taboo because it can awaken buried damage.",
                "No one may claim ruins of the old world without rites that test for lingering corruption."),
            MonsterOrigins = CreateList(
                "Monsters are remnants of the break: warped survivors, escaped fragments, or wounds that learned to hunt.",
                "Aberrations form where reality never healed correctly and keeps producing hostile consequences."),
            MonsterClassifications = CreateList(
                "Monsters are classified by depth of corruption: touched, split, devouring, or ruin-born.",
                "The key distinction is whether a being can still be restored or must be sealed away."),
            MonsterContainments = CreateList(
                "Containment combines exorcism, sealing, quarantine, and political control of ruined zones.",
                "Communities treat monster-hunting as repair labor rather than heroic exception."),
            Tensions = CreateList(
                "Powerful factions disagree on whether the ancient rupture should be healed, weaponized, or accepted as the world's true condition.",
                "A religion built on repair is accused of preserving the wound because its authority depends on ongoing crisis.",
                "Communities closest to fracture zones bear the greatest danger yet hold the knowledge everyone else needs."),
            Hooks = CreateList(
                "In {world}, a sealed ruin has begun returning the dead in altered bodies, and rival orders disagree whether this is healing or renewed collapse.",
                "A frontier city prospers by harvesting power from a fracture zone that nearby pilgrims consider the last wound that must never be touched.",
                "A monster long treated as a ruin-born predator claims to remember the world before the fall and offers terms."),
            Prompts = CreateList(
                "Who decides whether the world should be repaired, and what would be lost if repair succeeded?",
                "Which institutions are morally compromised by their dependence on managed catastrophe?",
                "How much corruption is a community willing to tolerate if it buys survival or power?"),
            FutureImplications = CreateList(
                "Later species and conflict systems should track exposure to ruins, access to repair knowledge, and corruption management.",
                "Settlement generators should distinguish safe heartlands from wound economies and seal-frontier communities."),
        };
    }

    private static string Choose(SeededRng rng, string salt, IReadOnlyList<string> options)
    {
        SeededRng choiceRng = rng.Fork(salt);
        int index = choiceRng.ChooseIndex(options.Count);
        return options[index];
    }

    private static IReadOnlyList<string> ChooseMany(SeededRng rng, string salt, IReadOnlyList<string> options, int count)
    {
        List<string> available = new List<string>(options);
        List<string> chosen = new List<string>();

        for (int index = 0; index < count; index += 1)
        {
            if (available.Count == 0)
            {
                break;
            }

            int choiceIndex = rng.Fork($"{salt}_{index}").ChooseIndex(available.Count);
            chosen.Add(available[choiceIndex]);
            available.RemoveAt(choiceIndex);
        }

        return chosen;
    }

    private static IReadOnlyList<string> ChooseMany(SeededRng rng, string salt, IReadOnlyList<string> options, int count, string worldName)
    {
        IReadOnlyList<string> selected = ChooseMany(rng, salt, options, count);
        List<string> resolved = new List<string>();

        for (int index = 0; index < selected.Count; index += 1)
        {
            resolved.Add(selected[index].Replace("{world}", worldName, StringComparison.Ordinal));
        }

        return resolved;
    }

    private static DivineOrderProfile CreateDivineOrder(string arrangement, string legitimacy, string ritual, string failure)
    {
        DivineOrderProfile profile = new DivineOrderProfile();
        profile.CosmicArrangement = arrangement;
        profile.MortalLegitimacy = legitimacy;
        profile.RitualObligation = ritual;
        profile.FailureMode = failure;
        return profile;
    }

    private static SoulModel CreateSoulModel(string origin, string path, string ancestors, string risk)
    {
        SoulModel model = new SoulModel();
        model.SoulOrigin = origin;
        model.PostDeathPath = path;
        model.AncestorRelationship = ancestors;
        model.SoulRisk = risk;
        return model;
    }

    private static ResurrectionRuleSet CreateResurrection(bool possible, string access, string cost, string consequence)
    {
        ResurrectionRuleSet rules = new ResurrectionRuleSet();
        rules.IsPossible = possible;
        rules.AccessRule = access;
        rules.Cost = cost;
        rules.SocialConsequence = consequence;
        return rules;
    }

    private static SacredGeographyProfile CreateSacredGeography(string pattern, string sites, string pilgrimage, string taboo)
    {
        SacredGeographyProfile profile = new SacredGeographyProfile();
        profile.LandscapePattern = pattern;
        profile.SacredSites = sites;
        profile.PilgrimagePattern = pilgrimage;
        profile.BoundaryTaboo = taboo;
        return profile;
    }

    private static MonsterOntologyProfile CreateMonsterOntology(string origin, string classification, string containment)
    {
        MonsterOntologyProfile profile = new MonsterOntologyProfile();
        profile.OriginFrame = origin;
        profile.ClassificationLogic = classification;
        profile.ContainmentPractice = containment;
        return profile;
    }

    private static void AddRange(List<string> target, IReadOnlyList<string> values)
    {
        for (int index = 0; index < values.Count; index += 1)
        {
            target.Add(values[index]);
        }
    }

    private static List<string> CreateList(string first, string second)
    {
        return new List<string> { first, second };
    }

    private static List<string> CreateList(string first, string second, string third)
    {
        return new List<string> { first, second, third };
    }

    private sealed class ArchetypeDefinition
    {
        public List<string> CreationOrigins { get; set; } = new List<string>();
        public List<string> DivineArrangements { get; set; } = new List<string>();
        public List<string> DivineLegitimacies { get; set; } = new List<string>();
        public List<string> DivineRituals { get; set; } = new List<string>();
        public List<string> DivineFailures { get; set; } = new List<string>();
        public List<string> SoulOrigins { get; set; } = new List<string>();
        public List<string> SoulPaths { get; set; } = new List<string>();
        public List<string> AncestorRelations { get; set; } = new List<string>();
        public List<string> SoulRisks { get; set; } = new List<string>();
        public bool ResurrectionPossible { get; set; }
        public List<string> ResurrectionAccess { get; set; } = new List<string>();
        public List<string> ResurrectionCosts { get; set; } = new List<string>();
        public List<string> ResurrectionConsequences { get; set; } = new List<string>();
        public List<string> GeographyPatterns { get; set; } = new List<string>();
        public List<string> GeographySites { get; set; } = new List<string>();
        public List<string> GeographyPilgrimages { get; set; } = new List<string>();
        public List<string> GeographyTaboos { get; set; } = new List<string>();
        public List<string> MonsterOrigins { get; set; } = new List<string>();
        public List<string> MonsterClassifications { get; set; } = new List<string>();
        public List<string> MonsterContainments { get; set; } = new List<string>();
        public List<string> Tensions { get; set; } = new List<string>();
        public List<string> Hooks { get; set; } = new List<string>();
        public List<string> Prompts { get; set; } = new List<string>();
        public List<string> FutureImplications { get; set; } = new List<string>();
    }
}
