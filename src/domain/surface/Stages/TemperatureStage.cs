using System;
using MythicWorldGen.Domain.Rng;

namespace MythicWorldGen.Domain.Surface.Stages;

/// <summary>
/// Latitude-based temperature plus lapse and continental cooling, calibrated to the target land average.
/// </summary>
public static class TemperatureStage
{
    /// <summary>
    /// Runs the temperature stage: fills state.Temperature (Celsius).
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

        float[]? lat = state.Latitude;
        float[]? elev = state.ElevationM;
        bool[]? land = state.LandMask;
        float[]? oceanDist = state.OceanDist;

        if (lat == null || elev == null || land == null)
        {
            throw new InvalidOperationException("Temperature stage requires Latitude, ElevationM, LandMask.");
        }

        int count = state.CellCount;
        float[] temp = new float[count];

        for (int i = 0; i < count; i += 1)
        {
            float absLat = Math.Abs(lat[i]);
            float latFactor = absLat / 90f;
            float baseLand = 30f + ((-25f - 30f) * MathF.Pow(latFactor, 1.6f));
            float baseOcean = 28f + ((-22f - 28f) * MathF.Pow(latFactor, 1.3f));
            float lapse = land[i] ? Math.Max(elev[i], 0f) * 6.5f / 1000f : 0f;
            float continentalCooling = 0f;
            if (oceanDist != null && land[i])
            {
                float coastKm = oceanDist[i] * (float)state.CellKmX;
                continentalCooling = -2.5f * Math.Min(coastKm / 1500f, 1f);
            }

            temp[i] = land[i] ? baseLand - lapse + continentalCooling : baseOcean;
        }

        CalibrateLandTemp(spec, temp, land);
        state.Temperature = temp;
    }

    private static void CalibrateLandTemp(WorldSpec spec, float[] temp, bool[] land)
    {
        double sum = 0;
        int n = 0;
        for (int i = 0; i < temp.Length; i += 1)
        {
            if (land[i])
            {
                sum += temp[i];
                n += 1;
            }
        }

        if (n == 0)
        {
            return;
        }

        double avg = sum / n;
        double delta = spec.AvgLandTempC - avg;
        for (int i = 0; i < temp.Length; i += 1)
        {
            temp[i] += land[i] ? (float)delta : (float)(delta * 0.4);
        }
    }
}
