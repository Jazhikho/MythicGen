using System.Collections.Generic;
using System.Text.Json;
using MythicWorldGen.Domain.Cosmology;
using MythicWorldGen.Domain.Rng;
using MythicWorldGen.Domain.World;
using MythicWorldGen.Services.Export;
using MythicWorldGen.Tests.Framework;

namespace MythicWorldGen.Tests.Unit;

/// <summary>
/// Covers neutral JSON and Markdown export behavior.
/// </summary>
public sealed class TestWorldExporters : DotNetNativeTestSuite
{
    /// <inheritdoc />
    public override string SuiteName => nameof(TestWorldExporters);

    /// <inheritdoc />
    public override IReadOnlyList<TestCaseDefinition> BuildTests()
    {
        return new List<TestCaseDefinition>
        {
            Test("JSON export round-trips the dossier", JsonExportRoundTripsTheDossier),
            Test("Markdown export contains release sections", MarkdownExportContainsReleaseSections),
        };
    }

    private static void JsonExportRoundTripsTheDossier()
    {
        WorldProfile worldProfile = GenerateProfile(CosmologyArchetypeCatalog.CyclicalCosmosId, 1001);
        JsonWorldExporter exporter = new JsonWorldExporter();
        string json = exporter.Export(worldProfile).Content;
        WorldProfile? roundTrip = JsonSerializer.Deserialize<WorldProfile>(json);

        AssertEx.NotNull(roundTrip, "JSON export should deserialize.");
        AssertEx.Equal("json.cosmology_dossier.v1", roundTrip!.Provenance.ExportFormatId, "JSON export should stamp the export format.");
        AssertEx.Equal(worldProfile.CosmologyDossier.Archetype.DisplayName, roundTrip.CosmologyDossier.Archetype.DisplayName, "Archetype should survive JSON export.");
    }

    private static void MarkdownExportContainsReleaseSections()
    {
        WorldProfile worldProfile = GenerateProfile(CosmologyArchetypeCatalog.CovenantCosmosId, 2002);
        MarkdownWorldExporter exporter = new MarkdownWorldExporter();
        string markdown = exporter.Export(worldProfile).Content;

        AssertEx.True(markdown.Contains("## Creation and Cosmic Premise", System.StringComparison.Ordinal), "Markdown export should contain the creation section.");
        AssertEx.True(markdown.Contains("## Divine Order", System.StringComparison.Ordinal), "Markdown export should contain the divine order section.");
        AssertEx.True(markdown.Contains("## Story Hooks", System.StringComparison.Ordinal), "Markdown export should contain story hooks.");
    }

    private static WorldProfile GenerateProfile(string archetypeId, int seed)
    {
        WorldGenerationSpec spec = new WorldGenerationSpec();
        spec.WorldName = "Exporter Test";
        spec.Seed = seed;
        spec.CosmologyArchetypeId = archetypeId;
        spec.OutputProfileId = "writer_and_neutral";
        spec.SchemaId = "mythicworldgen.cosmology-dossier.v1";

        CosmologyGenerator generator = new CosmologyGenerator();
        return generator.Generate(spec, new SeededRng(seed));
    }
}

