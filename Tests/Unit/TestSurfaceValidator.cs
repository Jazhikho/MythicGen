using System.Collections.Generic;
using MythicWorldGen.Domain.Surface;
using MythicWorldGen.Tests.Framework;

namespace MythicWorldGen.Tests.Unit;

/// <summary>
/// Covers SurfaceDataPackage validation and determinism.
/// </summary>
public sealed class TestSurfaceValidator : DotNetNativeTestSuite
{
    /// <inheritdoc />
    public override string SuiteName => nameof(TestSurfaceValidator);

    /// <inheritdoc />
    public override IReadOnlyList<TestCaseDefinition> BuildTests()
    {
        return new List<TestCaseDefinition>
        {
            Test("Valid package passes validation", ValidPackagePassesValidation),
            Test("Missing height layer fails validation", MissingHeightLayerFailsValidation),
            Test("Missing surface class layer fails validation", MissingSurfaceClassLayerFailsValidation),
            Test("Missing liquid mask fails validation", MissingLiquidMaskFailsValidation),
            Test("Wrong dimensions fail validation", WrongDimensionsFailValidation),
            Test("Missing WorldId fails validation", MissingWorldIdFailsValidation),
            Test("Invalid dimensions in metadata fail validation", InvalidMetadataDimensionsFailValidation),
            Test("Same package yields same validation result", SamePackageYieldsSameResult),
        };
    }

    private static SurfaceDataPackage CreateValidPackage()
    {
        SurfaceMetadata metadata = new SurfaceMetadata
        {
            WorldId = "test-world",
            Seed = 42,
            Width = 4,
            Height = 2,
            ProjectionType = ProjectionType.Equirectangular,
            WrapX = true,
            WrapY = false,
            SurfaceType = SurfaceType.Terrestrial,
            SeaLevelReference = 0.5f,
            ElevationMode = ElevationMode.Normalized,
            RenderProfile = RenderProfile.Beauty,
        };

        int count = metadata.ExpectedPixelCount;
        float[] height = new float[count];
        byte[] surfaceClass = new byte[count];
        float[] liquidMask = new float[count];

        for (int i = 0; i < count; i += 1)
        {
            height[i] = 0.3f + (i * 0.1f);
            surfaceClass[i] = (byte)(i % 4);
            liquidMask[i] = i % 2 == 0 ? 0f : 1f;
        }

        return new SurfaceDataPackage(metadata, height, surfaceClass, liquidMask);
    }

    private static void ValidPackagePassesValidation()
    {
        SurfaceDataPackage package = CreateValidPackage();
        SurfaceValidationResult result = SurfaceValidator.Validate(package);

        AssertEx.True(result.IsValid, "Valid package must pass validation.");
        AssertEx.Equal(0, result.Issues.Count, "Valid package must have no issues.");
    }

    private static void MissingHeightLayerFailsValidation()
    {
        SurfaceMetadata metadata = new SurfaceMetadata
        {
            WorldId = "test",
            Seed = 1,
            Width = 2,
            Height = 2,
            ProjectionType = ProjectionType.Equirectangular,
            WrapX = true,
            WrapY = false,
            SurfaceType = SurfaceType.Terrestrial,
            SeaLevelReference = 0.5f,
            ElevationMode = ElevationMode.Normalized,
            RenderProfile = RenderProfile.Beauty,
        };

        byte[] surfaceClass = new byte[4];
        float[] liquidMask = new float[4];
        SurfaceDataPackage package = new SurfaceDataPackage(metadata, null, surfaceClass, liquidMask);

        SurfaceValidationResult result = SurfaceValidator.Validate(package);

        AssertEx.True(!result.IsValid, "Missing height layer must fail validation.");
        AssertEx.True(result.Issues.Count >= 1, "Must report at least one issue.");
        bool found = false;
        for (int i = 0; i < result.Issues.Count; i += 1)
        {
            if (result.Issues[i].Code == "MISSING_LAYER" && result.Issues[i].Message.Contains("Height"))
            {
                found = true;
                break;
            }
        }

        AssertEx.True(found, "Must report missing height layer.");
    }

    private static void MissingSurfaceClassLayerFailsValidation()
    {
        SurfaceMetadata metadata = new SurfaceMetadata
        {
            WorldId = "test",
            Seed = 1,
            Width = 2,
            Height = 2,
            ProjectionType = ProjectionType.Equirectangular,
            WrapX = true,
            WrapY = false,
            SurfaceType = SurfaceType.Terrestrial,
            SeaLevelReference = 0.5f,
            ElevationMode = ElevationMode.Normalized,
            RenderProfile = RenderProfile.Beauty,
        };

        float[] height = new float[4];
        float[] liquidMask = new float[4];
        SurfaceDataPackage package = new SurfaceDataPackage(metadata, height, null, liquidMask);

        SurfaceValidationResult result = SurfaceValidator.Validate(package);

        AssertEx.True(!result.IsValid, "Missing surface class layer must fail validation.");
    }

    private static void MissingLiquidMaskFailsValidation()
    {
        SurfaceMetadata metadata = new SurfaceMetadata
        {
            WorldId = "test",
            Seed = 1,
            Width = 2,
            Height = 2,
            ProjectionType = ProjectionType.Equirectangular,
            WrapX = true,
            WrapY = false,
            SurfaceType = SurfaceType.Terrestrial,
            SeaLevelReference = 0.5f,
            ElevationMode = ElevationMode.Normalized,
            RenderProfile = RenderProfile.Beauty,
        };

        float[] height = new float[4];
        byte[] surfaceClass = new byte[4];
        SurfaceDataPackage package = new SurfaceDataPackage(metadata, height, surfaceClass, null);

        SurfaceValidationResult result = SurfaceValidator.Validate(package);

        AssertEx.True(!result.IsValid, "Missing liquid mask must fail validation.");
    }

    private static void WrongDimensionsFailValidation()
    {
        SurfaceMetadata metadata = new SurfaceMetadata
        {
            WorldId = "test",
            Seed = 1,
            Width = 4,
            Height = 2,
            ProjectionType = ProjectionType.Equirectangular,
            WrapX = true,
            WrapY = false,
            SurfaceType = SurfaceType.Terrestrial,
            SeaLevelReference = 0.5f,
            ElevationMode = ElevationMode.Normalized,
            RenderProfile = RenderProfile.Beauty,
        };

        float[] height = new float[3];
        byte[] surfaceClass = new byte[8];
        float[] liquidMask = new float[8];
        SurfaceDataPackage package = new SurfaceDataPackage(metadata, height, surfaceClass, liquidMask);

        SurfaceValidationResult result = SurfaceValidator.Validate(package);

        AssertEx.True(!result.IsValid, "Wrong dimensions must fail validation.");
    }

    private static void MissingWorldIdFailsValidation()
    {
        SurfaceMetadata metadata = new SurfaceMetadata
        {
            WorldId = "",
            Seed = 1,
            Width = 2,
            Height = 2,
            ProjectionType = ProjectionType.Equirectangular,
            WrapX = true,
            WrapY = false,
            SurfaceType = SurfaceType.Terrestrial,
            SeaLevelReference = 0.5f,
            ElevationMode = ElevationMode.Normalized,
            RenderProfile = RenderProfile.Beauty,
        };

        float[] height = new float[4];
        byte[] surfaceClass = new byte[4];
        float[] liquidMask = new float[4];
        SurfaceDataPackage package = new SurfaceDataPackage(metadata, height, surfaceClass, liquidMask);

        SurfaceValidationResult result = SurfaceValidator.Validate(package);

        AssertEx.True(!result.IsValid, "Missing WorldId must fail validation.");
    }

    private static void InvalidMetadataDimensionsFailValidation()
    {
        SurfaceMetadata metadata = new SurfaceMetadata
        {
            WorldId = "test",
            Seed = 1,
            Width = 0,
            Height = 2,
            ProjectionType = ProjectionType.Equirectangular,
            WrapX = true,
            WrapY = false,
            SurfaceType = SurfaceType.Terrestrial,
            SeaLevelReference = 0.5f,
            ElevationMode = ElevationMode.Normalized,
            RenderProfile = RenderProfile.Beauty,
        };

        float[] height = new float[4];
        byte[] surfaceClass = new byte[4];
        float[] liquidMask = new float[4];
        SurfaceDataPackage package = new SurfaceDataPackage(metadata, height, surfaceClass, liquidMask);

        SurfaceValidationResult result = SurfaceValidator.Validate(package);

        AssertEx.True(!result.IsValid, "Invalid metadata dimensions must fail validation.");
    }

    private static void SamePackageYieldsSameResult()
    {
        SurfaceDataPackage package = CreateValidPackage();
        SurfaceValidationResult first = SurfaceValidator.Validate(package);
        SurfaceValidationResult second = SurfaceValidator.Validate(package);

        AssertEx.Equal(first.IsValid, second.IsValid, "Same package must yield same validity.");
        AssertEx.Equal(first.Issues.Count, second.Issues.Count, "Same package must yield same issue count.");
    }
}
