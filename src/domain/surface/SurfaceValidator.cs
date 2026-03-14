using System;
using System.Collections.Generic;

namespace MythicWorldGen.Domain.Surface;

/// <summary>
/// Validates a SurfaceDataPackage before rendering.
/// </summary>
public static class SurfaceValidator
{
    private const string CodeMissingLayer = "MISSING_LAYER";
    private const string CodeDimensionMismatch = "DIMENSION_MISMATCH";
    private const string CodeMissingMetadata = "MISSING_METADATA";
    private const string CodeInvalidSeaLevel = "INVALID_SEA_LEVEL";
    private const string CodePaletteOutOfBounds = "PALETTE_OUT_OF_BOUNDS";
    private const string CodeScalarRangeInvalid = "SCALAR_RANGE_INVALID";
    private const string CodeRiverWithoutWater = "RIVER_WITHOUT_WATER";

    /// <summary>
    /// Validates the package and returns a structured result.
    /// </summary>
    /// <param name="package">The package to validate.</param>
    /// <returns>Validation result with success flag and any issues.</returns>
    public static SurfaceValidationResult Validate(SurfaceDataPackage package)
    {
        if (package == null)
        {
            throw new ArgumentNullException(nameof(package));
        }

        List<SurfaceValidationIssue> issues = new List<SurfaceValidationIssue>();

        ValidateMetadata(package.Metadata, issues);
        ValidateRequiredLayers(package, issues);
        ValidateLayerDimensions(package, issues);
        ValidateSeaLevel(package.Metadata, issues);
        ValidateSurfaceClassBounds(package, issues);
        ValidateRecommendedWarnings(package, issues);

        bool hasErrors = false;
        for (int i = 0; i < issues.Count; i += 1)
        {
            if (issues[i].Severity == SurfaceValidationSeverity.Error)
            {
                hasErrors = true;
                break;
            }
        }

        return new SurfaceValidationResult(!hasErrors, issues);
    }

    private static void ValidateMetadata(SurfaceMetadata metadata, List<SurfaceValidationIssue> issues)
    {
        if (string.IsNullOrWhiteSpace(metadata.WorldId))
        {
            issues.Add(new SurfaceValidationIssue(CodeMissingMetadata, "WorldId is required.", SurfaceValidationSeverity.Error));
        }

        if (metadata.Width <= 0 || metadata.Height <= 0)
        {
            issues.Add(new SurfaceValidationIssue(CodeMissingMetadata, "Width and Height must be positive.", SurfaceValidationSeverity.Error));
        }
    }

    private static void ValidateRequiredLayers(SurfaceDataPackage package, List<SurfaceValidationIssue> issues)
    {
        if (package.HeightLayer == null)
        {
            issues.Add(new SurfaceValidationIssue(CodeMissingLayer, "Height layer is required.", SurfaceValidationSeverity.Error));
        }

        if (package.SurfaceClassLayer == null)
        {
            issues.Add(new SurfaceValidationIssue(CodeMissingLayer, "Surface class layer is required.", SurfaceValidationSeverity.Error));
        }

        if (package.LiquidMaskLayer == null)
        {
            issues.Add(new SurfaceValidationIssue(CodeMissingLayer, "Liquid mask layer is required.", SurfaceValidationSeverity.Error));
        }
    }

    private static void ValidateLayerDimensions(SurfaceDataPackage package, List<SurfaceValidationIssue> issues)
    {
        int expected = package.Metadata.ExpectedPixelCount;
        if (expected <= 0)
        {
            return;
        }

        ValidateLayerLength("Height", package.HeightLayer, expected, issues);
        ValidateLayerLength("SurfaceClass", package.SurfaceClassLayer, expected, issues);
        ValidateLayerLength("LiquidMask", package.LiquidMaskLayer, expected, issues);
        ValidateLayerLength("RiverMask", package.RiverMaskLayer, expected, issues);
        ValidateLayerLength("Temperature", package.TemperatureLayer, expected, issues);
        ValidateLayerLength("Moisture", package.MoistureLayer, expected, issues);
        ValidateLayerLength("Roughness", package.RoughnessLayer, expected, issues);
        ValidateLayerLength("Emissive", package.EmissiveLayer, expected, issues);

        if (package.NormalLayer != null && package.NormalLayer.Length != expected * 3)
        {
            issues.Add(new SurfaceValidationIssue(
                CodeDimensionMismatch,
                $"Normal layer must have {expected * 3} elements (RGB per pixel), got {package.NormalLayer.Length}.",
                SurfaceValidationSeverity.Error));
        }
    }

    private static void ValidateLayerLength(string layerName, float[]? layer, int expected, List<SurfaceValidationIssue> issues)
    {
        if (layer == null)
        {
            return;
        }

        if (layer.Length != expected)
        {
            issues.Add(new SurfaceValidationIssue(
                CodeDimensionMismatch,
                $"{layerName} layer has {layer.Length} elements, expected {expected}.",
                SurfaceValidationSeverity.Error));
        }
    }

    private static void ValidateLayerLength(string layerName, byte[]? layer, int expected, List<SurfaceValidationIssue> issues)
    {
        if (layer == null)
        {
            return;
        }

        if (layer.Length != expected)
        {
            issues.Add(new SurfaceValidationIssue(
                CodeDimensionMismatch,
                $"{layerName} layer has {layer.Length} elements, expected {expected}.",
                SurfaceValidationSeverity.Error));
        }
    }

    private static void ValidateSeaLevel(SurfaceMetadata metadata, List<SurfaceValidationIssue> issues)
    {
        if (metadata.SeaLevelReference < 0f || metadata.SeaLevelReference > 1f)
        {
            issues.Add(new SurfaceValidationIssue(
                CodeInvalidSeaLevel,
                "SeaLevelReference must be between 0 and 1 for normalized elevation.",
                SurfaceValidationSeverity.Error));
        }
    }

    private static void ValidateSurfaceClassBounds(SurfaceDataPackage package, List<SurfaceValidationIssue> issues)
    {
        if (package.SurfaceClassLayer == null)
        {
            return;
        }

        byte maxId = 0;
        for (int i = 0; i < package.SurfaceClassLayer.Length; i += 1)
        {
            byte id = package.SurfaceClassLayer[i];
            if (id > maxId)
            {
                maxId = id;
            }
        }

        if (package.Palette != null && maxId > package.Palette.MaxId)
        {
            issues.Add(new SurfaceValidationIssue(
                CodePaletteOutOfBounds,
                $"Surface class ID {maxId} exceeds palette max {package.Palette.MaxId}.",
                SurfaceValidationSeverity.Error));
        }
    }

    private static void ValidateRecommendedWarnings(SurfaceDataPackage package, List<SurfaceValidationIssue> issues)
    {
        if (package.RiverMaskLayer != null && package.LiquidMaskLayer == null)
        {
            issues.Add(new SurfaceValidationIssue(
                CodeRiverWithoutWater,
                "River mask exists but liquid mask is missing.",
                SurfaceValidationSeverity.Warning));
        }
    }
}
