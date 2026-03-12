using System.Collections.Generic;
using MythicWorldGen.Domain.Cosmology;
using MythicWorldGen.Domain.Rng;
using MythicWorldGen.Domain.World;
using MythicWorldGen.Services.Export;
using MythicWorldGen.Tests.Framework;

namespace MythicWorldGen.Tests.Unit;

/// <summary>
/// Covers provenance completeness for generated and exported dossiers.
/// </summary>
public sealed class TestProvenanceCompleteness : DotNetNativeTestSuite
{
    /// <inheritdoc />
    public override string SuiteName => nameof(TestProvenanceCompleteness);

    /// <inheritdoc />
    public override IReadOnlyList<TestCaseDefinition> BuildTests()
    {
        return new List<TestCaseDefinition>
        {
            Test("Generated dossier includes release provenance fields", GeneratedDossierIncludesReleaseProvenanceFields),
        };
    }

    private static void GeneratedDossierIncludesReleaseProvenanceFields()
    {
        WorldGenerationSpec spec = new WorldGenerationSpec();
        spec.WorldName = "Provenance Test";
        spec.Seed = 4242;
        spec.CosmologyArchetypeId = CosmologyArchetypeCatalog.BrokenCosmosId;
        spec.OutputProfileId = "writer_and_neutral";
        spec.SchemaId = "mythicworldgen.cosmology-dossier.v1";

        CosmologyGenerator generator = new CosmologyGenerator();
        WorldProfile worldProfile = generator.Generate(spec, new SeededRng(spec.Seed));
        JsonWorldExporter exporter = new JsonWorldExporter();
        worldProfile.Provenance.Validate();
        AssertEx.Equal(CosmologyArchetypeCatalog.BrokenCosmosId, worldProfile.Provenance.ArchetypeId, "Archetype id should be recorded in provenance.");
        AssertEx.Equal("preview.in_app", worldProfile.Provenance.ExportFormatId, "Generated profiles should start with the in-app preview format.");

        Domain.Export.WorldExportDocument document = exporter.Export(worldProfile);
        AssertEx.Equal("json.cosmology_dossier.v1", document.Provenance.ExportFormatId, "Export should stamp the JSON format identifier.");
        document.Provenance.Validate();
    }
}
