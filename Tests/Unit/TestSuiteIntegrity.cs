using System.Collections.Generic;
using System.Linq;
using MythicWorldGen.Tests.Framework;
using MythicWorldGen.Tests.Integration;

namespace MythicWorldGen.Tests.Unit;

/// <summary>
/// Guards the suite registry against accidental omissions or duplicate names.
/// </summary>
public sealed class TestSuiteIntegrity : DotNetNativeTestSuite
{
    /// <inheritdoc />
    public override string SuiteName => nameof(TestSuiteIntegrity);

    /// <inheritdoc />
    public override IReadOnlyList<TestCaseDefinition> BuildTests()
    {
        return new List<TestCaseDefinition>
        {
            Test("Registry contains expected suites without duplicates", RegistryContainsExpectedSuitesWithoutDuplicates),
        };
    }

    private static void RegistryContainsExpectedSuitesWithoutDuplicates()
    {
        IReadOnlyList<DotNetNativeTestSuite> suites = TestRegistry.CreateSuites();
        List<string> suiteNames = suites.Select(static suite => suite.SuiteName).ToList();

        AssertEx.True(suiteNames.Count >= 7, "Release slice should register the expanded suite set.");
        AssertEx.Equal(suiteNames.Count, suiteNames.Distinct().Count(), "Suite names must be unique.");
        AssertEx.True(suiteNames.Contains(nameof(TestSeededRng)), "Seeded RNG suite must remain registered.");
        AssertEx.True(suiteNames.Contains(nameof(TestGeneratorProvenance)), "Provenance suite must remain registered.");
        AssertEx.True(suiteNames.Contains(nameof(TestCosmologyGenerator)), "Cosmology generator suite must remain registered.");
        AssertEx.True(suiteNames.Contains(nameof(TestCosmologyGoldenMasters)), "Golden master suite must remain registered.");
        AssertEx.True(suiteNames.Contains(nameof(TestWorldExporters)), "Exporter suite must remain registered.");
        AssertEx.True(suiteNames.Contains(nameof(TestProvenanceCompleteness)), "Provenance completeness suite must remain registered.");
        AssertEx.True(suiteNames.Contains(nameof(TestAppBootstrap)), "App bootstrap suite must remain registered.");
        AssertEx.True(suiteNames.Contains(nameof(TestWorldWorkbenchFlow)), "Workbench flow suite must remain registered.");
        AssertEx.True(suiteNames.Contains(nameof(TestSurfaceValidator)), "Surface validator suite must remain registered.");
        AssertEx.True(suiteNames.Contains(nameof(TestSurfaceDebugPreview)), "Surface debug preview suite must remain registered.");
        AssertEx.True(suiteNames.Contains(nameof(TestNormalMapBuilder)), "Normal map builder suite must remain registered.");
        AssertEx.True(suiteNames.Contains(nameof(TestSurfacePipeline)), "Surface pipeline suite must remain registered.");
    }
}
