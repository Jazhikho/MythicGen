using System;
using System.Collections.Generic;

namespace MythicWorldGen.Domain.Surface;

/// <summary>
/// Maps surface class IDs to colors for rendering.
/// </summary>
public sealed class SurfacePalette
{
    private readonly IReadOnlyDictionary<byte, RgbColor> _entries;

    /// <summary>
    /// Initializes a new instance of the <see cref="SurfacePalette"/> class.
    /// </summary>
    /// <param name="entries">ID to color mapping.</param>
    public SurfacePalette(IReadOnlyDictionary<byte, RgbColor> entries)
    {
        _entries = entries ?? throw new ArgumentNullException(nameof(entries));
    }

    /// <summary>
    /// Tries to get the color for a surface class ID.
    /// </summary>
    /// <param name="id">Surface class ID.</param>
    /// <param name="color">Output color if found.</param>
    /// <returns>True if the ID is in the palette.</returns>
    public bool TryGetColor(byte id, out RgbColor color)
    {
        return _entries.TryGetValue(id, out color);
    }

    /// <summary>
    /// Gets the color for a surface class ID, or a default if not found.
    /// </summary>
    /// <param name="id">Surface class ID.</param>
    /// <param name="defaultColor">Default when ID is not in palette.</param>
    /// <returns>The palette color or default.</returns>
    public RgbColor GetColorOrDefault(byte id, RgbColor defaultColor)
    {
        if (_entries.TryGetValue(id, out RgbColor color))
        {
            return color;
        }

        return defaultColor;
    }

    /// <summary>
    /// Gets the maximum surface class ID present in the palette.
    /// </summary>
    public byte MaxId
    {
        get
        {
            byte max = 0;
            foreach (byte key in _entries.Keys)
            {
                if (key > max)
                {
                    max = key;
                }
            }

            return max;
        }
    }
}

/// <summary>
/// RGB color value (0–1 per channel).
/// </summary>
public struct RgbColor
{
    /// <summary>
    /// Red channel.
    /// </summary>
    public float R { get; set; }

    /// <summary>
    /// Green channel.
    /// </summary>
    public float G { get; set; }

    /// <summary>
    /// Blue channel.
    /// </summary>
    public float B { get; set; }

    /// <summary>
    /// Creates an RGB color.
    /// </summary>
    public RgbColor(float r, float g, float b)
    {
        R = r;
        G = g;
        B = b;
    }
}
