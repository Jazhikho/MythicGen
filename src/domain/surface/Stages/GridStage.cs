using System;
using MythicWorldGen.Domain.Rng;

namespace MythicWorldGen.Domain.Surface.Stages;

/// <summary>
/// Sets grid dimensions from resolution and fills latitude array.
/// </summary>
public static class GridStage
{
    private static readonly (int W, int H) Low = (400, 200);
    private static readonly (int W, int H) Medium = (800, 400);
    private static readonly (int W, int H) High = (1200, 600);
    private static readonly (int W, int H) Ultra = (1600, 800);

    /// <summary>
    /// Runs the grid stage: sets W, H, cell sizes, and latitude array.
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

        (int w, int h) = ResolutionToSize(spec.Resolution);
        state.W = w;
        state.H = h;
        state.CellKmX = state.CircumferenceKm / state.W;
        state.CellKmY = (state.CircumferenceKm / 2.0) / state.H;
        state.CellArea = state.CellKmX * state.CellKmY;

        int count = state.CellCount;
        state.Latitude = new float[count];
        for (int y = 0; y < state.H; y += 1)
        {
            float latDeg = 90f - (180f * y) / state.H;
            for (int x = 0; x < state.W; x += 1)
            {
                state.Latitude[y * state.W + x] = latDeg;
            }
        }
    }

    private static (int W, int H) ResolutionToSize(string resolution)
    {
        if (resolution == null)
        {
            return Medium;
        }

        switch (resolution.ToLowerInvariant())
        {
            case "low":
                return Low;
            case "high":
                return High;
            case "ultra":
                return Ultra;
            default:
                return Medium;
        }
    }
}
