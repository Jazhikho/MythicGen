using System;
using MythicWorldGen.Domain.Rng;

namespace MythicWorldGen.Domain.Surface.Stages;

/// <summary>
/// Generates raw heightmap from noise (multi-octave, domain warp, polar falloff, vignette).
/// </summary>
public static class HeightmapStage
{
    /// <summary>
    /// Runs the heightmap stage: fills state.RawHeightmap (0–1).
    /// </summary>
    public static void Run(WorldSpec spec, WorldState state, SeededRng rng)
    {
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec));
        }

        if (state == null)
        {
            throw new ArgumentNullException(nameof(state));
        }

        int w = state.W;
        int h = state.H;
        int count = state.CellCount;

        double baseF = spec.TargetContinents.HasValue
            ? 1.5 + spec.TargetContinents.Value * 0.5
            : 3.0;

        Random terrainRng = new Random(state.SubSeeds["terrain"]);
        Random warpARng = new Random(state.SubSeeds["warp_a"]);
        Random warpBRng = new Random(state.SubSeeds["warp_b"]);
        Random detailRng = new Random(state.SubSeeds["detail"]);
        Random ridgesRng = new Random(state.SubSeeds["ridges"]);

        float[] cont = Fbm(terrainRng, h, w, 4, 0.55f, 2.0f, (float)baseF);
        float[] wx = Fbm(warpARng, h, w, 3, 0.5f, 2.0f, 2.5f);
        float[] wy = Fbm(warpBRng, h, w, 3, 0.5f, 2.0f, 2.5f);

        float[] warped = new float[count];
        for (int y = 0; y < h; y += 1)
        {
            for (int x = 0; x < w; x += 1)
            {
                float sy = Math.Clamp(y + 35 * (wx[y * w + x] - 0.5f), 0, h - 1.001f);
                float sx = Math.Clamp(x + 35 * (wy[y * w + x] - 0.5f), 0, w - 1.001f);
                warped[y * w + x] = SampleBilinear(cont, w, h, sx, sy);
            }
        }

        NormalizeInPlace(warped);

        int detailOct = 4 + (int)(spec.TerrainRoughness * 4);
        float detailPer = 0.40f + (float)(spec.TerrainRoughness * 0.20);
        float[] detail = Fbm(detailRng, h, w, detailOct, detailPer, 2.0f, 6.0f);

        float ridgeAmp = Math.Clamp(0.1f + (float)(0.25 * spec.MountainPct / 0.15), 0.05f, 0.40f);
        float[] ridges = Ridged(ridgesRng, h, w, 5, 0.50f, 2.0f, 5.0f);

        float[] hm = new float[count];
        float cw = (float)(0.55 - ridgeAmp * 0.3);
        for (int i = 0; i < count; i += 1)
        {
            hm[i] = cw * warped[i] + 0.25f * detail[i] + ridgeAmp * ridges[i];
        }

        if (spec.PolarIce)
        {
            double tiltFactor = spec.AxialTiltDeg / 23.44;
            for (int y = 0; y < h; y += 1)
            {
                float latF = (float)((2.0 * y / (h - 1)) - 1.0);
                latF *= latF;
                float factor = (float)(1.0 - 0.28 * tiltFactor * latF);
                for (int x = 0; x < w; x += 1)
                {
                    hm[y * w + x] *= factor;
                }
            }
        }

        float xfStep = 1f / (w - 1);
        for (int y = 0; y < h; y += 1)
        {
            for (int x = 0; x < w; x += 1)
            {
                float xf = x * xfStep;
                float edge = Math.Min(xf, 1 - xf) / 0.08f;
                hm[y * w + x] *= Math.Clamp(edge, 0, 1);
            }
        }

        NormalizeInPlace(hm);
        state.RawHeightmap = hm;
    }

    private static float[] Fbm(Random rng, int h, int w, int octaves, float persistence, float lacunarity, float baseScale)
    {
        int count = h * w;
        float[] outArr = new float[count];
        float amp = 1f;
        float freq = 1f;
        for (int o = 0; o < octaves; o += 1)
        {
            int gh = Math.Max(2, (int)(baseScale * freq) + 1);
            int gw = Math.Max(2, (int)(baseScale * freq * 2) + 1);
            float[] layer = new float[gh * gw];
            for (int i = 0; i < layer.Length; i += 1)
            {
                layer[i] = (float)rng.NextDouble();
            }

            for (int y = 0; y < h; y += 1)
            {
                for (int x = 0; x < w; x += 1)
                {
                    float sy = (y * (gh - 1)) / (float)(h - 1);
                    float sx = (x * (gw - 1)) / (float)(w - 1);
                    outArr[y * w + x] += amp * SampleBilinear(layer, gw, gh, sx, sy);
                }
            }

            amp *= persistence;
            freq *= lacunarity;
        }

        NormalizeInPlace(outArr);
        return outArr;
    }

    private static float[] Ridged(Random rng, int h, int w, int octaves, float persistence, float lacunarity, float baseScale)
    {
        int count = h * w;
        float[] outArr = new float[count];
        float amp = 1f;
        float freq = 1f;
        for (int o = 0; o < octaves; o += 1)
        {
            int gh = Math.Max(2, (int)(baseScale * freq) + 1);
            int gw = Math.Max(2, (int)(baseScale * freq * 2) + 1);
            float[] layer = new float[gh * gw];
            for (int i = 0; i < layer.Length; i += 1)
            {
                layer[i] = (float)rng.NextDouble();
            }

            NormalizeInPlace(layer);
            for (int i = 0; i < layer.Length; i += 1)
            {
                layer[i] = 1f - Math.Abs(2f * layer[i] - 1f);
            }

            for (int y = 0; y < h; y += 1)
            {
                for (int x = 0; x < w; x += 1)
                {
                    float sy = (y * (gh - 1)) / (float)(h - 1);
                    float sx = (x * (gw - 1)) / (float)(w - 1);
                    outArr[y * w + x] += amp * SampleBilinear(layer, gw, gh, sx, sy);
                }
            }

            amp *= persistence;
            freq *= lacunarity;
        }

        NormalizeInPlace(outArr);
        return outArr;
    }

    private static float SampleBilinear(float[] data, int w, int h, float x, float y)
    {
        int x0 = Math.Clamp((int)x, 0, w - 1);
        int y0 = Math.Clamp((int)y, 0, h - 1);
        int x1 = Math.Clamp(x0 + 1, 0, w - 1);
        int y1 = Math.Clamp(y0 + 1, 0, h - 1);
        float fx = x - x0;
        float fy = y - y0;
        float a = data[y0 * w + x0];
        float b = data[y0 * w + x1];
        float c = data[y1 * w + x0];
        float d = data[y1 * w + x1];
        return a * (1 - fx) * (1 - fy) + b * fx * (1 - fy) + c * (1 - fx) * fy + d * fx * fy;
    }

    private static void NormalizeInPlace(float[] arr)
    {
        float min = float.MaxValue;
        float max = float.MinValue;
        for (int i = 0; i < arr.Length; i += 1)
        {
            if (arr[i] < min)
            {
                min = arr[i];
            }

            if (arr[i] > max)
            {
                max = arr[i];
            }
        }

        float range = max - min;
        if (range < 1e-12f)
        {
            range = 1f;
        }

        for (int i = 0; i < arr.Length; i += 1)
        {
            arr[i] = (arr[i] - min) / range;
        }
    }
}
