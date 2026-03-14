using System;
using MythicWorldGen.Domain.Rng;

namespace MythicWorldGen.Domain.Surface.Stages;

/// <summary>
/// Sets wind U/V from latitude (trade winds, westerlies, polar easterlies).
/// </summary>
public static class WindStage
{
    /// <summary>
    /// Runs the wind stage: fills state.WindU and state.WindV.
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
        if (lat == null)
        {
            throw new InvalidOperationException("Wind stage requires Latitude.");
        }

        int count = state.CellCount;
        state.WindU = new float[count];
        state.WindV = new float[count];

        for (int i = 0; i < count; i += 1)
        {
            float latDeg = lat[i];
            float u = 0f;
            float v = 0f;
            if (latDeg > 30)
            {
                u = 1f;
            }
            else if (latDeg < -30)
            {
                u = -1f;
            }
            else
            {
                u = -0.5f;
            }

            state.WindU[i] = u;
            state.WindV[i] = v;
        }
    }
}
