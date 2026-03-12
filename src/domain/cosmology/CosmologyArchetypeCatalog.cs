using System;
using System.Collections.Generic;

namespace MythicWorldGen.Domain.Cosmology;

/// <summary>
/// Provides the curated release archetypes for the cosmology dossier slice.
/// </summary>
public static class CosmologyArchetypeCatalog
{
    /// <summary>
    /// Gets the stable identifier for the cyclical cosmos archetype.
    /// </summary>
    public const string CyclicalCosmosId = "cyclical_cosmos";

    /// <summary>
    /// Gets the stable identifier for the covenant cosmos archetype.
    /// </summary>
    public const string CovenantCosmosId = "covenant_cosmos";

    /// <summary>
    /// Gets the stable identifier for the broken cosmos archetype.
    /// </summary>
    public const string BrokenCosmosId = "broken_fallen_cosmos";

    /// <summary>
    /// Returns the release archetypes in stable UI order.
    /// </summary>
    /// <returns>A read-only list of archetypes.</returns>
    public static IReadOnlyList<CosmologyArchetype> GetAll()
    {
        return new List<CosmologyArchetype>
        {
            CreateCyclical(),
            CreateCovenant(),
            CreateBroken(),
        };
    }

    /// <summary>
    /// Returns a single archetype by identifier.
    /// </summary>
    /// <param name="archetypeId">Stable archetype identifier.</param>
    /// <returns>The matching archetype.</returns>
    public static CosmologyArchetype GetById(string archetypeId)
    {
        if (string.Equals(archetypeId, CyclicalCosmosId, StringComparison.Ordinal))
        {
            return CreateCyclical();
        }

        if (string.Equals(archetypeId, CovenantCosmosId, StringComparison.Ordinal))
        {
            return CreateCovenant();
        }

        if (string.Equals(archetypeId, BrokenCosmosId, StringComparison.Ordinal))
        {
            return CreateBroken();
        }

        throw new InvalidOperationException($"Unknown cosmology archetype: {archetypeId}");
    }

    private static CosmologyArchetype CreateCyclical()
    {
        CosmologyArchetype archetype = new CosmologyArchetype();
        archetype.Id = CyclicalCosmosId;
        archetype.DisplayName = "Cyclical Cosmos";
        archetype.Summary = "Reality renews through repeating ages, debts, and returns.";
        archetype.TensionPattern = "The world fears interruption of the cycle more than ending itself.";
        return archetype;
    }

    private static CosmologyArchetype CreateCovenant()
    {
        CosmologyArchetype archetype = new CosmologyArchetype();
        archetype.Id = CovenantCosmosId;
        archetype.DisplayName = "Covenant Cosmos";
        archetype.Summary = "Reality is maintained through vows, obligations, and ritual fidelity.";
        archetype.TensionPattern = "Order is stable but brittle because legitimacy depends on observance.";
        return archetype;
    }

    private static CosmologyArchetype CreateBroken()
    {
        CosmologyArchetype archetype = new CosmologyArchetype();
        archetype.Id = BrokenCosmosId;
        archetype.DisplayName = "Broken/Fallen Cosmos";
        archetype.Summary = "Reality bears the scars of an ancient rupture that still shapes every institution.";
        archetype.TensionPattern = "The world is organized around repair, denial, exploitation, or survival after the break.";
        return archetype;
    }
}
