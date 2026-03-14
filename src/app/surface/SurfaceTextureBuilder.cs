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
        float[]? tempLayer = package.TemperatureLayer;
        float seaLevel = package.Metadata.SeaLevelReference;

        for (int i = 0; i < count; i += 1)
        {
            int x = i % width;
            int y = i / width;
            byte surfaceId = surfaceClassLayer[i];
            float liquid = liquidLayer[i];
            float river = riverLayer != null && i < riverLayer.Length ? riverLayer[i] : 0f;
            float temp = tempLayer != null && i < tempLayer.Length ? tempLayer[i] : 0.5f;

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
            float riverR = 0.2f;
            float riverG = 0.4f;
            float riverB = 0.6f;
            float shade = ComputeHillshade(heightLayer, width, height, x, y);

            if (liquid > 0.5f)
            {
                float depth = Math.Clamp((seaLevel - heightLayer[i]) / Math.Max(seaLevel, 0.001f), 0f, 1f);
                r = Lerp(0.19f, 0.03f, depth);
                g = Lerp(0.53f, 0.13f, depth);
                b = Lerp(0.78f, 0.32f, depth);
                float waterShade = 0.82f + (depth * 0.12f);
                r *= waterShade;
                g *= waterShade;
                b *= waterShade;
            }
            else
            {
                float elev = Math.Clamp((heightLayer[i] - seaLevel) / Math.Max(1f - seaLevel, 0.001f), 0f, 1f);
                float highlandBlend = Math.Clamp((elev - 0.35f) / 0.45f, 0f, 1f);
                float snowBlend = Math.Clamp(((elev - 0.55f) * 1.2f) + ((0.45f - temp) * 0.9f), 0f, 1f);
                r = Lerp(landR, 0.68f, highlandBlend * 0.45f);
                g = Lerp(landG, 0.62f, highlandBlend * 0.45f);
                b = Lerp(landB, 0.55f, highlandBlend * 0.35f);
                r = Lerp(r, 0.95f, snowBlend);
                g = Lerp(g, 0.96f, snowBlend);
                b = Lerp(b, 0.99f, snowBlend);
                float coastBlend = 1f - Math.Clamp(elev / 0.08f, 0f, 1f);
                r = Lerp(r, 0.86f, coastBlend * 0.15f);
                g = Lerp(g, 0.84f, coastBlend * 0.15f);
                b = Lerp(b, 0.68f, coastBlend * 0.12f);
                if (river > 0.2f)
                {
                    float t = Math.Clamp((river - 0.2f) / 0.8f, 0f, 1f) * 0.8f;
                    r = r * (1f - t) + riverR * t;
                    g = g * (1f - t) + riverG * t;
                    b = b * (1f - t) + riverB * t;
                }

                r *= shade;
                g *= shade;
                b *= shade;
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
        if (SurfaceBiomeCatalog.TryGetColor((byte)id, out RgbColor biomeColor))
        {
            r = biomeColor.R;
            g = biomeColor.G;
            b = biomeColor.B;
            return;
        }

        r = 0.5f;
        g = 0.5f;
        b = 0.5f;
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

    private static float ComputeHillshade(float[] heightLayer, int width, int height, int x, int y)
    {
        int xLeft = (x - 1 + width) % width;
        int xRight = (x + 1) % width;
        int yUp = Math.Max(0, y - 1);
        int yDown = Math.Min(height - 1, y + 1);
        float dx = heightLayer[(y * width) + xRight] - heightLayer[(y * width) + xLeft];
        float dy = heightLayer[(yDown * width) + x] - heightLayer[(yUp * width) + x];
        float nx = -dx * 14f;
        float ny = -dy * 14f;
        float nz = 1f;
        float invLength = 1f / MathF.Sqrt((nx * nx) + (ny * ny) + (nz * nz));
        nx *= invLength;
        ny *= invLength;
        nz *= invLength;
        const float lightX = -0.45f;
        const float lightY = -0.35f;
        const float lightZ = 0.82f;
        float diffuse = Math.Max(0f, (nx * lightX) + (ny * lightY) + (nz * lightZ));
        return 0.72f + (diffuse * 0.38f);
    }

    private static float Lerp(float start, float end, float t)
    {
        return start + ((end - start) * Math.Clamp(t, 0f, 1f));
    }
}
