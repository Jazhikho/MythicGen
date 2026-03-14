using System;
using MythicWorldGen.Domain.Rng;

namespace MythicWorldGen.Domain.Surface.Stages;

/// <summary>
/// Assigns biome IDs from temperature, moisture, and elevation.
/// </summary>
public static class BiomesStage
{
    private const float SnowTemp = 0f;
    private const float TundraTemp = 5f;
    private const float BorealTemp = 10f;
    private const float TemperateTemp = 18f;
    private const float SubtropicalTemp = 24f;
    private const float DryMoisture = 0.25f;
    private const float MoistMoisture = 0.55f;
    private const float MountainElev = 2000f;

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
        float[]? moisture = state.Moisture;
        float[]? elev = state.ElevationM;
        bool[]? land = state.LandMask;

        if (temp == null || moisture == null || elev == null || land == null)
        {
            throw new InvalidOperationException("Biomes stage requires Temperature, Moisture, ElevationM, LandMask.");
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
            float m = moisture[i];
            float e = elev[i];

            if (e > MountainElev)
            {
                biomes[i] = 10;
                continue;
            }

            if (t < SnowTemp)
            {
                biomes[i] = 1;
            }
            else if (t < TundraTemp)
            {
                biomes[i] = 2;
            }
            else if (t < BorealTemp)
            {
                biomes[i] = m < DryMoisture ? (byte)3 : (byte)4;
            }
            else if (t < TemperateTemp)
            {
                if (m < DryMoisture)
                {
                    biomes[i] = 5;
                }
                else if (m < MoistMoisture)
                {
                    biomes[i] = 6;
                }
                else
                {
                    biomes[i] = 7;
                }
            }
            else if (t < SubtropicalTemp)
            {
                if (m < DryMoisture)
                {
                    biomes[i] = 5;
                }
                else if (m < MoistMoisture)
                {
                    biomes[i] = 8;
                }
                else
                {
                    biomes[i] = 9;
                }
            }
            else
            {
                if (m < DryMoisture)
                {
                    biomes[i] = 5;
                }
                else
                {
                    biomes[i] = 9;
                }
            }
        }

        state.Biomes = biomes;
    }
}
