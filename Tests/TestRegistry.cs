using System.Collections.Generic;
using MythicWorldGen.Tests.Framework;
using MythicWorldGen.Tests.Integration;
using MythicWorldGen.Tests.Unit;

namespace MythicWorldGen.Tests;

/// <summary>
/// Defines the authoritative C# test-suite manifest for headless and interactive runs.
/// </summary>
public static class TestRegistry
{
    /// <summary>
    /// Creates the bootstrap suite list.
    /// </summary>
    /// <returns>A read-only list of registered suites.</returns>
    public static IReadOnlyList<DotNetNativeTestSuite> CreateSuites()
    {
        return new List<DotNetNativeTestSuite>
        {
            new TestSeededRng(),
            new TestGeneratorProvenance(),
            new TestCosmologyGenerator(),
            new TestCosmologyGoldenMasters(),
            new TestWorldExporters(),
            new TestProvenanceCompleteness(),
            new TestSuiteIntegrity(),
            new TestAppBootstrap(),
            new TestWorldWorkbenchFlow(),
            new TestSurfaceValidator(),
            new TestSurfaceDebugPreview(),
            new TestNormalMapBuilder(),
            new TestSurfacePipeline(),
        };
    }
}
