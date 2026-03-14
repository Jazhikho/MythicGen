using System;

namespace MythicWorldGen.Domain.Surface;

/// <summary>
/// Metadata describing how surface layers should be interpreted.
/// </summary>
public sealed class SurfaceMetadata
{
    /// <summary>
    /// Gets or sets the world identifier.
    /// </summary>
    public string WorldId { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the deterministic seed.
    /// </summary>
    public int Seed { get; set; }

    /// <summary>
    /// Gets or sets the raster width in pixels.
    /// </summary>
    public int Width { get; set; }

    /// <summary>
    /// Gets or sets the raster height in pixels.
    /// </summary>
    public int Height { get; set; }

    /// <summary>
    /// Gets or sets the projection type.
    /// </summary>
    public ProjectionType ProjectionType { get; set; }

    /// <summary>
    /// Gets or sets whether the data wraps horizontally.
    /// </summary>
    public bool WrapX { get; set; }

    /// <summary>
    /// Gets or sets whether the data wraps vertically.
    /// </summary>
    public bool WrapY { get; set; }

    /// <summary>
    /// Gets or sets the surface type classification.
    /// </summary>
    public SurfaceType SurfaceType { get; set; }

    /// <summary>
    /// Gets or sets the sea level reference (0–1 for normalized elevation).
    /// </summary>
    public float SeaLevelReference { get; set; }

    /// <summary>
    /// Gets or sets the elevation interpretation mode.
    /// </summary>
    public ElevationMode ElevationMode { get; set; }

    /// <summary>
    /// Gets or sets the default render profile.
    /// </summary>
    public RenderProfile RenderProfile { get; set; }

    /// <summary>
    /// Gets or sets the display name (recommended).
    /// </summary>
    public string? DisplayName { get; set; }

    /// <summary>
    /// Gets or sets the description (recommended).
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the version string (recommended).
    /// </summary>
    public string? Version { get; set; }

    /// <summary>
    /// Gets or sets the generation timestamp (recommended).
    /// </summary>
    public DateTimeOffset? GeneratedAt { get; set; }

    /// <summary>
    /// Gets or sets the units metadata (recommended).
    /// </summary>
    public string? UnitsMetadata { get; set; }

    /// <summary>
    /// Gets or sets optional notes (recommended).
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Gets the expected pixel count for layer dimensions.
    /// </summary>
    public int ExpectedPixelCount => Width * Height;
}
