using System;
using MythicWorldGen.Domain.Rng;

namespace MythicWorldGen.Domain.Surface.Stages;

/// <summary>
/// Latitude-based temperature plus lapse and continentality; optional calibration to avg land temp.
/// </summary>
public static class TemperatureStage
{
    private const float LapseRatePerKm = -6.5f / 1000f;
    private const float ContinentalityFactor = 0.15f;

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
            float latDeg = lat[i];
            float baseTemp = 28f - (float)(0.6 * Math.Abs(latDeg));
            float lapse = elev[i] * LapseRatePerKm;
            float cont = 0f;
            if (oceanDist != null && land[i])
            {
                cont = Math.Min(1f, oceanDist[i] / 50f) * ContinentalityFactor * 10f;
            }

            temp[i] = baseTemp + lapse + cont;
        }

        CalibrateLandTemp(spec, state, temp, land);
        state.Temperature = temp;
    }

    private static void CalibrateLandTemp(WorldSpec spec, WorldState state, float[] temp, bool[] land)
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
            temp[i] += (float)delta;
        }
    }
}
