using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using MythicWorldGen.App.Surface;
using MythicWorldGen.App.Views;
using MythicWorldGen.Domain.Surface;
using MythicWorldGen.Tests.Framework;

namespace MythicWorldGen.Tests.Integration;

/// <summary>
/// Covers SurfaceDebugPreviewNode, SurfaceTextureBuilder, and SurfaceGlobePreviewNode integration.
/// </summary>
public sealed class TestSurfaceDebugPreview : DotNetNativeTestSuite
{
    /// <inheritdoc />
    public override string SuiteName => nameof(TestSurfaceDebugPreview);

    /// <inheritdoc />
    public override IReadOnlyList<TestCaseDefinition> BuildTests()
    {
        return new List<TestCaseDefinition>
        {
            Test("Debug preview builds and displays package", DebugPreviewBuildsAndDisplaysPackageAsync),
            Test("Globe preview builds and displays package", GlobePreviewBuildsAndDisplaysPackageAsync),
            Test("Globe preview switches render modes", GlobePreviewSwitchesRenderModesAsync),
            Test("Surface preview screen loads and displays sample", SurfacePreviewScreenLoadsAsync),
        };
    }

    private static async Task DebugPreviewBuildsAndDisplaysPackageAsync()
    {
        SurfaceDebugPreviewNode preview = await IntegrationTestUtils.AddSceneToRootAsync<SurfaceDebugPreviewNode>("res://src/app/surface/SurfaceDebugPreview.tscn");

        SurfaceDataPackage package = SurfaceDataPackage.CreateSample(8, 4);
        preview.SetPackage(package);

        AssertEx.True(preview.HasTextureSet, "SetPackage should build textures and set HasTextureSet.");

        await IntegrationTestUtils.RemoveNodeAsync(preview);
    }

    private static async Task GlobePreviewBuildsAndDisplaysPackageAsync()
    {
        SurfaceGlobePreviewNode globe = await IntegrationTestUtils.AddSceneToRootAsync<SurfaceGlobePreviewNode>("res://src/app/surface/SurfaceGlobePreview.tscn");

        SurfaceDataPackage package = SurfaceDataPackage.CreateSample(16, 8);
        globe.SetPackage(package);

        AssertEx.True(globe.HasTextureSet, "SetPackage should apply material and set HasTextureSet.");

        MeshInstance3D? meshInstance = globe.GetNodeOrNull<MeshInstance3D>("SubViewport/Globe");
        AssertEx.NotNull(meshInstance, "Globe must have MeshInstance3D.");
        AssertEx.NotNull(meshInstance!.MaterialOverride, "Material must be applied to mesh.");

        await IntegrationTestUtils.RemoveNodeAsync(globe);
    }

    private static async Task GlobePreviewSwitchesRenderModesAsync()
    {
        SurfaceGlobePreviewNode globe = await IntegrationTestUtils.AddSceneToRootAsync<SurfaceGlobePreviewNode>("res://src/app/surface/SurfaceGlobePreview.tscn");

        SurfaceDataPackage package = SurfaceDataPackage.CreateSample(16, 8);
        globe.SetPackage(package);

        globe.CurrentProfile = RenderProfile.Debug;
        AssertEx.Equal(RenderProfile.Debug, globe.CurrentProfile, "Profile should switch to Debug.");

        globe.CurrentProfile = RenderProfile.Analysis;
        AssertEx.Equal(RenderProfile.Analysis, globe.CurrentProfile, "Profile should switch to Analysis.");

        globe.CurrentProfile = RenderProfile.Beauty;
        AssertEx.Equal(RenderProfile.Beauty, globe.CurrentProfile, "Profile should switch back to Beauty.");

        await IntegrationTestUtils.RemoveNodeAsync(globe);
    }

    private static async Task SurfacePreviewScreenLoadsAsync()
    {
        SurfacePreview preview = await IntegrationTestUtils.AddSceneToRootAsync<SurfacePreview>("res://src/app/surface_preview/SurfacePreview.tscn");

        SurfaceGlobePreviewNode? globe = preview.GetNodeOrNull<SurfaceGlobePreviewNode>("Main/GlobePanel/Globe");
        AssertEx.NotNull(globe, "Surface preview must have globe.");
        AssertEx.True(globe!.HasTextureSet, "Globe must display sample package.");

        await IntegrationTestUtils.RemoveNodeAsync(preview);
    }
}
