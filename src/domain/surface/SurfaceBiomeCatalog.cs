using System.Collections.Generic;

namespace MythicWorldGen.Domain.Surface;

/// <summary>
/// Central biome metadata used by the surface pipeline, summaries, and previews.
/// </summary>
public static class SurfaceBiomeCatalog
{
    private static readonly IReadOnlyDictionary<byte, string> Names = new Dictionary<byte, string>
    {
        [0] = "Ocean",
        [1] = "Ice Sheet",
        [2] = "Tundra",
        [3] = "Boreal Forest",
        [4] = "Cold Desert",
        [5] = "Temperate Rainforest",
        [6] = "Temperate Forest",
        [7] = "Temperate Grassland",
        [8] = "Temperate Desert",
        [9] = "Mediterranean Scrub",
        [10] = "Subtropical Forest",
        [11] = "Subtropical Desert",
        [12] = "Tropical Rainforest",
        [13] = "Tropical Seasonal Forest",
        [14] = "Savanna",
        [15] = "Hot Desert",
        [16] = "Alpine / Nival",
        [17] = "Montane Forest",
        [18] = "Wetland",
    };

    private static readonly IReadOnlyDictionary<byte, RgbColor> Colors = new Dictionary<byte, RgbColor>
    {
        [0] = Hex("1a4a7a"),
        [1] = Hex("e8eef5"),
        [2] = Hex("b8d4c8"),
        [3] = Hex("2d6a4f"),
        [4] = Hex("c4b99a"),
        [5] = Hex("1b5e20"),
        [6] = Hex("4caf50"),
        [7] = Hex("aed581"),
        [8] = Hex("d4c088"),
        [9] = Hex("8bc34a"),
        [10] = Hex("33691e"),
        [11] = Hex("e8c860"),
        [12] = Hex("006400"),
        [13] = Hex("228b22"),
        [14] = Hex("bdb76b"),
        [15] = Hex("edc9a0"),
        [16] = Hex("9e9e9e"),
        [17] = Hex("5d8a5d"),
        [18] = Hex("5c8a8a"),
    };

    /// <summary>
    /// Gets the ordered land biome ids used for summary output.
    /// </summary>
    public static IReadOnlyList<byte> OrderedLandBiomeIds { get; } = new byte[]
    {
        1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18,
    };

    /// <summary>
    /// Gets the display name for a biome id.
    /// </summary>
    public static string GetName(byte id)
    {
        if (Names.TryGetValue(id, out string? name))
        {
            return name;
        }

        return "Unknown";
    }

    /// <summary>
    /// Tries to get the render color for a biome id.
    /// </summary>
    public static bool TryGetColor(byte id, out RgbColor color)
    {
        return Colors.TryGetValue(id, out color);
    }

    /// <summary>
    /// Creates the default biome palette for the surface package.
    /// </summary>
    public static SurfacePalette CreatePalette()
    {
        return new SurfacePalette(Colors);
    }

    private static RgbColor Hex(string rgb)
    {
        float r = int.Parse(rgb.Substring(0, 2), System.Globalization.NumberStyles.HexNumber) / 255f;
        float g = int.Parse(rgb.Substring(2, 2), System.Globalization.NumberStyles.HexNumber) / 255f;
        float b = int.Parse(rgb.Substring(4, 2), System.Globalization.NumberStyles.HexNumber) / 255f;
        return new RgbColor(r, g, b);
    }
}
