using System;
using MythicWorldGen.Domain.Rng;

namespace MythicWorldGen.Domain.Surface.Stages;

/// <summary>
/// Assigns biome IDs from temperature, precipitation, moisture, elevation, and land mask.
/// </summary>
public static class BiomesStage
{
    private const float AlpineElevM = 4000f;
    private const float MontaneElevM = 2500f;
    private const float WetlandMoisture = 0.85f;

    /// <summary>
    /// Runs the biomes stage: fills state.Biomes (byte IDs).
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

        float[]? temp = state.Temperature;
        float[]? precipitation = state.Precipitation;
        float[]? moisture = state.Moisture;
        float[]? elev = state.ElevationM;
        bool[]? land = state.LandMask;

        if (temp == null || precipitation == null || moisture == null || elev == null || land == null)
        {
            throw new InvalidOperationException("Biomes stage requires Temperature, Precipitation, Moisture, ElevationM, LandMask.");
        }

        int count = state.CellCount;
        byte[] biomes = new byte[count];

        for (int i = 0; i < count; i += 1)
        {
            if (!land[i])
            {
                biomes[i] = 0;
                continue;
            }

            float t = temp[i];
            float p = precipitation[i];
            float m = moisture[i];
            float e = elev[i];

            if (e > AlpineElevM)
            {
                biomes[i] = 16;
                continue;
            }

            if (e > MontaneElevM)
            {
                biomes[i] = p > 500f ? (byte)17 : (byte)16;
                continue;
            }

            if (t < -10f)
            {
                biomes[i] = 1;
            }
            else if (t < 0f)
            {
                biomes[i] = 2;
            }
            else if (t < 5f)
            {
                biomes[i] = p >= 400f ? (byte)3 : (byte)4;
            }
            else if (t < 15f)
            {
                if (p >= 1500f)
                {
                    biomes[i] = 5;
                }
                else if (p >= 750f)
                {
                    biomes[i] = 6;
                }
                else if (p >= 300f)
                {
                    biomes[i] = 7;
                }
                else
                {
                    biomes[i] = 8;
                }
            }
            else if (t < 22f)
            {
                if (p >= 1000f)
                {
                    biomes[i] = 10;
                }
                else if (p >= 400f)
                {
                    biomes[i] = 9;
                }
                else
                {
                    biomes[i] = 11;
                }
            }
            else
            {
                if (p >= 2000f)
                {
                    biomes[i] = 12;
                }
                else if (p >= 1000f)
                {
                    biomes[i] = 13;
                }
                else if (p >= 500f)
                {
                    biomes[i] = 14;
                }
                else
                {
                    biomes[i] = 15;
                }
            }

            if (m > WetlandMoisture && e > 0f && e < 200f)
            {
                biomes[i] = 18;
            }
        }

        state.Biomes = biomes;
    }
}
