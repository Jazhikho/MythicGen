using Godot;

namespace MythicWorldGen.App.Surface;

/// <summary>
/// Set of Godot textures produced from a SurfaceDataPackage.
/// </summary>
public sealed class SurfaceTextureSet
{
    /// <summary>
    /// Gets the height texture.
    /// </summary>
    public ImageTexture HeightTexture { get; }

    /// <summary>
    /// Gets the surface class texture (categorical IDs).
    /// </summary>
    public ImageTexture SurfaceClassTexture { get; }

    /// <summary>
    /// Gets the liquid mask texture.
    /// </summary>
    public ImageTexture LiquidMaskTexture { get; }

    /// <summary>
    /// Gets the river mask texture, or null if not present.
    /// </summary>
    public ImageTexture? RiverMaskTexture { get; }

    /// <summary>
    /// Gets the temperature texture, or null if not present.
    /// </summary>
    public ImageTexture? TemperatureTexture { get; }

    /// <summary>
    /// Gets the moisture texture, or null if not present.
    /// </summary>
    public ImageTexture? MoistureTexture { get; }

    /// <summary>
    /// Gets the surface class palette texture (ID to color lookup). 256x1 RGB.
    /// </summary>
    public ImageTexture PaletteTexture { get; }

    /// <summary>
    /// Gets the normal map texture (generated from height). Optional.
    /// </summary>
    public ImageTexture? NormalTexture { get; }

    /// <summary>
    /// Gets a composited RGB map texture (land/water/river like the globe). Shown by default in 2D debug.
    /// </summary>
    public ImageTexture? MapTexture { get; }

    /// <summary>
    /// Gets the width of all textures.
    /// </summary>
    public int Width { get; }

    /// <summary>
    /// Gets the height of all textures.
    /// </summary>
    public int Height { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="SurfaceTextureSet"/> class.
    /// </summary>
    internal SurfaceTextureSet(
        ImageTexture heightTexture,
        ImageTexture surfaceClassTexture,
        ImageTexture liquidMaskTexture,
        ImageTexture? riverMaskTexture,
        ImageTexture? temperatureTexture,
        ImageTexture? moistureTexture,
        ImageTexture paletteTexture,
        ImageTexture? normalTexture,
        ImageTexture? mapTexture,
        int width,
        int height)
    {
        HeightTexture = heightTexture;
        SurfaceClassTexture = surfaceClassTexture;
        LiquidMaskTexture = liquidMaskTexture;
        RiverMaskTexture = riverMaskTexture;
        TemperatureTexture = temperatureTexture;
        MoistureTexture = moistureTexture;
        PaletteTexture = paletteTexture;
        NormalTexture = normalTexture;
        MapTexture = mapTexture;
        Width = width;
        Height = height;
    }
}
