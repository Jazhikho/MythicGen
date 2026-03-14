using System;
using MythicWorldGen.Domain.Rng;

namespace MythicWorldGen.Domain.Surface.Stages;

/// <summary>
/// Base precipitation from latitude and moisture; aridity and orographic effects; fills Precipitation and Moisture.
/// </summary>
public static class PrecipitationStage
{
    /// <summary>
    /// Runs the precipitation stage: fills state.Precipitation and state.Moisture.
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
            throw new InvalidOperationException("Precipitation stage requires Latitude, ElevationM, LandMask.");
        }

        int count = state.CellCount;
        float[] precip = new float[count];
        float[] moisture = new float[count];

        for (int i = 0; i < count; i += 1)
        {
            float latDeg = lat[i];
            float basePrecip = 1.2f - (float)(0.4 * Math.Abs(latDeg) / 90.0);
            if (basePrecip < 0.1f)
            {
                basePrecip = 0.1f;
            }

            float aridity = (float)(1.0 - spec.Aridity);
            float orographic = land[i] && elev[i] > 0 ? (float)Math.Min(0.5, elev[i] * 0.0001) : 0f;
            float rainShadow = oceanDist != null && land[i] && oceanDist[i] > 20
                ? (float)(-0.2 * Math.Min(1.0, (oceanDist[i] - 20) / 80.0))
                : 0f;

            precip[i] = basePrecip * aridity + orographic + rainShadow;
            if (precip[i] < 0.05f)
            {
                precip[i] = 0.05f;
            }

            moisture[i] = (float)Math.Min(1.0, precip[i] * (1.0 - spec.Aridity * 0.5));
        }

        state.Precipitation = precip;
        state.Moisture = moisture;
    }
}
