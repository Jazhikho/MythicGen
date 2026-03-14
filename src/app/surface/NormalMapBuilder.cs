using System;

namespace MythicWorldGen.App.Surface;

/// <summary>
/// Builds a normal map from a height layer using central differences.
/// </summary>
public static class NormalMapBuilder
{
    /// <summary>
    /// Builds RGB normal map data from a height layer.
    /// </summary>
    /// <param name="heightData">Height values (0-1), row-major, width*height elements.</param>
    /// <param name="width">Image width.</param>
    /// <param name="heightPx">Image height.</param>
    /// <param name="wrapX">Whether to wrap horizontally.</param>
    /// <param name="wrapY">Whether to wrap vertically.</param>
    /// <param name="strength">Normal strength multiplier.</param>
    /// <returns>RGB bytes, 3 per pixel, row-major.</returns>
    public static byte[] Build(
        float[] heightData,
        int width,
        int heightPx,
        bool wrapX = true,
        bool wrapY = false,
        float strength = 4.0f)
    {
        if (heightData == null)
        {
            throw new ArgumentNullException(nameof(heightData));
        }

        int count = width * heightPx;
        if (heightData.Length != count)
        {
            throw new ArgumentException($"Height array must have {count} elements.", nameof(heightData));
        }

        byte[] rgb = new byte[count * 3];
        for (int y = 0; y < heightPx; y += 1)
        {
            for (int x = 0; x < width; x += 1)
            {
                int xm1 = wrapX ? (x - 1 + width) % width : Math.Max(0, x - 1);
                int xp1 = wrapX ? (x + 1) % width : Math.Min(width - 1, x + 1);
                int ym1 = wrapY ? (y - 1 + heightPx) % heightPx : Math.Max(0, y - 1);
                int yp1 = wrapY ? (y + 1) % heightPx : Math.Min(heightPx - 1, y + 1);

                float hc = heightData[y * width + x];
                float hx0 = heightData[y * width + xm1];
                float hx1 = heightData[y * width + xp1];
                float hy0 = heightData[ym1 * width + x];
                float hy1 = heightData[yp1 * width + x];

                float dx = (hx1 - hx0) * strength;
                float dy = (hy1 - hy0) * strength;

                float nx = -dx;
                float ny = -dy;
                float nz = 1.0f;

                float len = (float)Math.Sqrt(nx * nx + ny * ny + nz * nz);
                if (len > 0.0001f)
                {
                    nx /= len;
                    ny /= len;
                    nz /= len;
                }
                else
                {
                    nx = 0f;
                    ny = 0f;
                    nz = 1f;
                }

                int i = (y * width + x) * 3;
                rgb[i] = (byte)(Math.Clamp(nx * 0.5f + 0.5f, 0f, 1f) * 255f);
                rgb[i + 1] = (byte)(Math.Clamp(ny * 0.5f + 0.5f, 0f, 1f) * 255f);
                rgb[i + 2] = (byte)(Math.Clamp(nz * 0.5f + 0.5f, 0f, 1f) * 255f);
            }
        }

        return rgb;
    }
}
