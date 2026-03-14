using System;
using Godot;
using MythicWorldGen.Domain.Surface;

namespace MythicWorldGen.App.Surface;

/// <summary>
/// Builds Godot ImageTexture objects from a SurfaceDataPackage.
/// </summary>
public static class SurfaceTextureBuilder
{
    /// <summary>
    /// Builds a texture set from a validated package.
    /// </summary>
    /// <param name="package">The surface data package. Must pass validation.</param>
    /// <returns>A set of textures ready for binding.</returns>
    public static SurfaceTextureSet Build(SurfaceDataPackage package)
    {
        if (package == null)
        {
            throw new ArgumentNullException(nameof(package));
        }

        SurfaceValidationResult validation = SurfaceValidator.Validate(package);
        if (!validation.IsValid)
        {
            throw new InvalidOperationException($"Package validation failed: {validation.Issues[0].Message}");
        }

        int width = package.Metadata.Width;
        int height = package.Metadata.Height;
        int count = width * height;

        ImageTexture heightTexture = CreateFloatLayerTexture(package.HeightLayer!, width, height, count);
        ImageTexture surfaceClassTexture = CreateByteLayerTexture(package.SurfaceClassLayer!, width, height, count);
        ImageTexture liquidMaskTexture = CreateFloatLayerTexture(package.LiquidMaskLayer!, width, height, count);

        ImageTexture? riverMaskTexture = null;
        if (package.RiverMaskLayer != null && package.RiverMaskLayer.Length == count)
        {
            riverMaskTexture = CreateFloatLayerTexture(package.RiverMaskLayer, width, height, count);
        }

        ImageTexture? temperatureTexture = null;
        if (package.TemperatureLayer != null && package.TemperatureLayer.Length == count)
        {
            temperatureTexture = CreateFloatLayerTexture(package.TemperatureLayer, width, height, count);
        }

        ImageTexture? moistureTexture = null;
        if (package.MoistureLayer != null && package.MoistureLayer.Length == count)
        {
            moistureTexture = CreateFloatLayerTexture(package.MoistureLayer, width, height, count);
        }

        ImageTexture paletteTexture = CreatePaletteTexture(package);

        byte[] normalRgb = NormalMapBuilder.Build(
            package.HeightLayer!,
            width,
            height,
            package.Metadata.WrapX,
            package.Metadata.WrapY);
        Image normalImage = Image.CreateFromData(width, height, false, Image.Format.Rgb8, normalRgb);
        ImageTexture normalTexture = ImageTexture.CreateFromImage(normalImage);

        ImageTexture mapTexture = CreateMapTexture(package, width, height, count);

        return new SurfaceTextureSet(
            heightTexture,
            surfaceClassTexture,
            liquidMaskTexture,
            riverMaskTexture,
            temperatureTexture,
            moistureTexture,
            paletteTexture,
            normalTexture,
            mapTexture,
            width,
            height);
    }

    /// <summary>
    /// Builds an RGB composited map (land from palette, water, rivers) for 2D debug default view.
    /// </summary>
    private static ImageTexture CreateMapTexture(SurfaceDataPackage package, int width, int height, int count)
    {
        byte[] rgb = new byte[count * 3];
        float[] heightLayer = package.HeightLayer!;
        byte[] surfaceClassLayer = package.SurfaceClassLayer!;
        float[] liquidLayer = package.LiquidMaskLayer!;
        float[]? riverLayer = package.RiverMaskLayer;
        float seaLevel = package.Metadata.SeaLevelReference;

        for (int i = 0; i < count; i += 1)
        {
            byte surfaceId = surfaceClassLayer[i];
            float liquid = liquidLayer[i];
            float river = riverLayer != null && i < riverLayer.Length ? riverLayer[i] : 0f;

            float r;
            float g;
            float b;
            if (package.Palette != null && package.Palette.TryGetColor(surfaceId, out RgbColor c))
            {
                r = c.R;
                g = c.G;
                b = c.B;
            }
            else
            {
                GetDefaultPaletteColor(surfaceId, out r, out g, out b);
            }

            float landR = r;
            float landG = g;
            float landB = b;
            float waterR = 0.1f;
            float waterG = 0.25f;
            float waterB = 0.5f;
            float riverR = 0.2f;
            float riverG = 0.4f;
            float riverB = 0.6f;

            if (liquid > 0.5f)
            {
                float depth = (seaLevel - heightLayer[i]) * 2f;
                if (depth > 1f)
                {
                    depth = 1f;
                }

                r = waterR * (1f - depth * 0.5f) + 0.05f * depth;
                g = waterG * (1f - depth * 0.5f) + 0.15f * depth;
                b = waterB * (1f - depth * 0.3f) + 0.35f * depth;
            }
            else
            {
                r = landR;
                g = landG;
                b = landB;
                if (river > 0.2f)
                {
                    float t = Math.Clamp((river - 0.2f) / 0.8f, 0f, 1f) * 0.8f;
                    r = r * (1f - t) + riverR * t;
                    g = g * (1f - t) + riverG * t;
                    b = b * (1f - t) + riverB * t;
                }
            }

            int j = i * 3;
            rgb[j] = (byte)(Math.Clamp(r, 0f, 1f) * 255f);
            rgb[j + 1] = (byte)(Math.Clamp(g, 0f, 1f) * 255f);
            rgb[j + 2] = (byte)(Math.Clamp(b, 0f, 1f) * 255f);
        }

        Image image = Image.CreateFromData(width, height, false, Image.Format.Rgb8, rgb);
        return ImageTexture.CreateFromImage(image);
    }

    private static ImageTexture CreatePaletteTexture(SurfaceDataPackage package)
    {
        byte[] rgb = new byte[256 * 3];
        for (int id = 0; id < 256; id += 1)
        {
            float r;
            float g;
            float b;
            if (package.Palette != null && package.Palette.TryGetColor((byte)id, out RgbColor c))
            {
                r = c.R;
                g = c.G;
                b = c.B;
            }
            else
            {
                GetDefaultPaletteColor(id, out r, out g, out b);
            }

            int i = id * 3;
            rgb[i] = (byte)(Math.Clamp(r, 0f, 1f) * 255f);
            rgb[i + 1] = (byte)(Math.Clamp(g, 0f, 1f) * 255f);
            rgb[i + 2] = (byte)(Math.Clamp(b, 0f, 1f) * 255f);
        }

        Image image = Image.CreateFromData(256, 1, false, Image.Format.Rgb8, rgb);
        return ImageTexture.CreateFromImage(image);
    }

    private static void GetDefaultPaletteColor(int id, out float r, out float g, out float b)
    {
        switch (id % 8)
        {
            case 0:
                r = 0.1f;
                g = 0.2f;
                b = 0.5f;
                break;
            case 1:
                r = 0.2f;
                g = 0.4f;
                b = 0.7f;
                break;
            case 2:
                r = 0.2f;
                g = 0.5f;
                b = 0.2f;
                break;
            case 3:
                r = 0.1f;
                g = 0.35f;
                b = 0.15f;
                break;
            case 4:
                r = 0.76f;
                g = 0.6f;
                b = 0.3f;
                break;
            case 5:
                r = 0.95f;
                g = 0.95f;
                b = 1.0f;
                break;
            case 6:
                r = 0.4f;
                g = 0.4f;
                b = 0.45f;
                break;
            default:
                r = 0.5f;
                g = 0.5f;
                b = 0.5f;
                break;
        }
    }

    private static ImageTexture CreateFloatLayerTexture(float[] data, int width, int height, int count)
    {
        byte[] bytes = new byte[count];
        for (int i = 0; i < count; i += 1)
        {
            float clamped = Math.Clamp(data[i], 0f, 1f);
            bytes[i] = (byte)(clamped * 255f);
        }

        Image image = CreateImageFromBytes(width, height, bytes);
        return ImageTexture.CreateFromImage(image);
    }

    private static ImageTexture CreateByteLayerTexture(byte[] data, int width, int height, int count)
    {
        Image image = CreateImageFromBytes(width, height, data);
        return ImageTexture.CreateFromImage(image);
    }

    private static Image CreateImageFromBytes(int width, int height, byte[] data)
    {
        return Image.CreateFromData(width, height, false, Image.Format.R8, data);
    }
}
