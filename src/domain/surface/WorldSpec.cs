using System;

namespace MythicWorldGen.Domain.Surface;

/// <summary>
/// Declarative world blueprint. User-facing parameters for the constraint-driven pipeline;
/// all fields have sane defaults. Validation rejects out-of-range values.
/// </summary>
public sealed class WorldSpec
{
    /// <summary>
    /// Gets or sets the deterministic seed.
    /// </summary>
    public int Seed { get; set; } = 42;

    /// <summary>
    /// Gets or sets the planet radius in kilometres (e.g. Earth ≈ 6_371).
    /// </summary>
    public double RadiusKm { get; set; } = 6_371.0;

    /// <summary>
    /// Gets or sets the axial tilt in degrees (e.g. Earth ≈ 23.44).
    /// </summary>
    public double AxialTiltDeg { get; set; } = 23.44;

    /// <summary>
    /// Gets or sets the maximum elevation in metres (e.g. Earth ≈ 8_848).
    /// </summary>
    public double MaxElevationM { get; set; } = 8_848.0;

    /// <summary>
    /// Gets or sets the maximum ocean depth in metres (e.g. Earth ≈ 10_994).
    /// </summary>
    public double MaxDepthM { get; set; } = 10_994.0;

    /// <summary>
    /// Gets or sets the target land fraction (0–1).
    /// </summary>
    public double LandFraction { get; set; } = 0.30;

    /// <summary>
    /// Gets or sets the target number of continents, or null for emergent.
    /// </summary>
    public int? TargetContinents { get; set; }

    /// <summary>
    /// Gets or sets the fraction of land that is mountainous (e.g. 0.08).
    /// </summary>
    public double MountainPct { get; set; } = 0.08;

    /// <summary>
    /// Gets or sets terrain roughness (0 = smooth, 1 = jagged).
    /// </summary>
    public double TerrainRoughness { get; set; } = 0.50;

    /// <summary>
    /// Gets or sets whether polar ice / falloff is applied.
    /// </summary>
    public bool PolarIce { get; set; } = true;

    /// <summary>
    /// Gets or sets the target average land temperature in Celsius.
    /// </summary>
    public double AvgLandTempC { get; set; } = 14.0;

    /// <summary>
    /// Gets or sets aridity (0 = lush, 1 = bone-dry).
    /// </summary>
    public double Aridity { get; set; } = 0.50;

    /// <summary>
    /// Gets or sets river density (0 = few, 1 = many).
    /// </summary>
    public double RiverDensity { get; set; } = 0.50;

    /// <summary>
    /// Gets or sets the grid resolution (e.g. "low", "medium", "high", "ultra").
    /// </summary>
    public string Resolution { get; set; } = "medium";

    /// <summary>
    /// Validates the spec and throws if any value is out of range.
    /// </summary>
    public void Validate()
    {
        if (LandFraction < 0.02 || LandFraction > 0.98)
        {
            throw new InvalidOperationException($"LandFraction {LandFraction} must be in [0.02, 0.98].");
        }

        if (RadiusKm <= 0)
        {
            throw new InvalidOperationException("RadiusKm must be positive.");
        }

        if (TargetContinents.HasValue && TargetContinents.Value < 1)
        {
            throw new InvalidOperationException("TargetContinents must be >= 1 when set.");
        }

        if (Aridity < 0 || Aridity > 1)
        {
            throw new InvalidOperationException($"Aridity {Aridity} must be in [0, 1].");
        }

        if (RiverDensity < 0 || RiverDensity > 1)
        {
            throw new InvalidOperationException($"RiverDensity {RiverDensity} must be in [0, 1].");
        }

        if (string.IsNullOrWhiteSpace(Resolution))
        {
            throw new InvalidOperationException("Resolution is required.");
        }
    }
}
