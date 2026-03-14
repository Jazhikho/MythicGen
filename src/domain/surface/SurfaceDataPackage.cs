using System;

namespace MythicWorldGen.Domain.Surface;

/// <summary>
/// Render-facing representation of a world surface. Bundles raster layers, metadata,
/// and render assumptions into one unit that can be validated and displayed.
/// Engine-agnostic; no Godot types.
/// </summary>
public sealed class SurfaceDataPackage
{
    /// <summary>
    /// Gets the metadata for this package.
    /// </summary>
    public SurfaceMetadata Metadata { get; }

    /// <summary>
    /// Gets the height layer (terrain relief, ocean depth, displacement). Required.
    /// Values: normalized 0–1 or physical units per ElevationMode.
    /// </summary>
    public float[]? HeightLayer { get; }

    /// <summary>
    /// Gets the surface class layer (categorical IDs). Required.
    /// One byte per pixel; palette lookup for coloring.
    /// </summary>
    public byte[]? SurfaceClassLayer { get; }

    /// <summary>
    /// Gets the liquid mask (oceans, seas, lakes). Required.
    /// 0 = land, 1 = liquid; values 0–1.
    /// </summary>
    public float[]? LiquidMaskLayer { get; }

    /// <summary>
    /// Gets the river/channel mask. Recommended.
    /// 0 = no river, 1 = river; values 0–1.
    /// </summary>
    public float[]? RiverMaskLayer { get; }

    /// <summary>
    /// Gets the temperature layer. Recommended.
    /// Scalar values for snowline and climate tinting.
    /// </summary>
    public float[]? TemperatureLayer { get; }

    /// <summary>
    /// Gets the moisture/precipitation layer. Recommended.
    /// Scalar values for biome blending.
    /// </summary>
    public float[]? MoistureLayer { get; }

    /// <summary>
    /// Gets the normal map layer (RGB encoded). Optional.
    /// </summary>
    public byte[]? NormalLayer { get; }

    /// <summary>
    /// Gets the roughness layer. Optional.
    /// </summary>
    public float[]? RoughnessLayer { get; }

    /// <summary>
    /// Gets the emissive layer. Optional.
    /// </summary>
    public float[]? EmissiveLayer { get; }

    /// <summary>
    /// Gets the surface class palette (ID to color mapping). Optional.
    /// If null, a default palette is used.
    /// </summary>
    public SurfacePalette? Palette { get; }

    /// <summary>
    /// Creates a minimal valid sample package for testing and preview.
    /// </summary>
    /// <param name="width">Raster width.</param>
    /// <param name="height">Raster height.</param>
    /// <returns>A valid sample package.</returns>
    public static SurfaceDataPackage CreateSample(int width = 64, int height = 32)
    {
        SurfaceMetadata metadata = new SurfaceMetadata
        {
            WorldId = "sample",
            Seed = 42,
            Width = width,
            Height = height,
            ProjectionType = ProjectionType.Equirectangular,
            WrapX = true,
            WrapY = false,
            SurfaceType = SurfaceType.Terrestrial,
            SeaLevelReference = 0.5f,
            ElevationMode = ElevationMode.Normalized,
            RenderProfile = RenderProfile.Beauty,
        };

        int count = metadata.ExpectedPixelCount;
        float[] heightLayer = new float[count];
        byte[] surfaceClassLayer = new byte[count];
        float[] liquidMaskLayer = new float[count];

        float[] riverMaskLayer = new float[count];
        for (int i = 0; i < count; i += 1)
        {
            int x = i % width;
            int y = i / width;
            float u = (float)x / width;
            float v = (float)y / height;
            heightLayer[i] = 0.2f + (0.6f * (1f - v));
            surfaceClassLayer[i] = (byte)((heightLayer[i] > 0.5f ? 1 : 0) + (u > 0.5f ? 2 : 0));
            liquidMaskLayer[i] = heightLayer[i] < 0.5f ? 1f : 0f;
            riverMaskLayer[i] = (u > 0.3f && u < 0.35f && v > 0.2f && v < 0.8f) ? 1f : 0f;
        }

        return new SurfaceDataPackage(metadata, heightLayer, surfaceClassLayer, liquidMaskLayer, riverMaskLayer);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SurfaceDataPackage"/> class.
    /// </summary>
    /// <param name="metadata">Package metadata.</param>
    /// <param name="heightLayer">Height layer (required).</param>
    /// <param name="surfaceClassLayer">Surface class layer (required).</param>
    /// <param name="liquidMaskLayer">Liquid mask layer (required).</param>
    /// <param name="riverMaskLayer">Optional river mask.</param>
    /// <param name="temperatureLayer">Optional temperature layer.</param>
    /// <param name="moistureLayer">Optional moisture layer.</param>
    /// <param name="normalLayer">Optional normal layer.</param>
    /// <param name="roughnessLayer">Optional roughness layer.</param>
    /// <param name="emissiveLayer">Optional emissive layer.</param>
    /// <param name="palette">Optional surface class palette.</param>
    public SurfaceDataPackage(
        SurfaceMetadata metadata,
        float[]? heightLayer,
        byte[]? surfaceClassLayer,
        float[]? liquidMaskLayer,
        float[]? riverMaskLayer = null,
        float[]? temperatureLayer = null,
        float[]? moistureLayer = null,
        byte[]? normalLayer = null,
        float[]? roughnessLayer = null,
        float[]? emissiveLayer = null,
        SurfacePalette? palette = null)
    {
        Metadata = metadata ?? throw new ArgumentNullException(nameof(metadata));
        HeightLayer = heightLayer;
        SurfaceClassLayer = surfaceClassLayer;
        LiquidMaskLayer = liquidMaskLayer;
        RiverMaskLayer = riverMaskLayer;
        TemperatureLayer = temperatureLayer;
        MoistureLayer = moistureLayer;
        NormalLayer = normalLayer;
        RoughnessLayer = roughnessLayer;
        EmissiveLayer = emissiveLayer;
        Palette = palette;
    }
}
