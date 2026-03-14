using System;
using MythicWorldGen.Domain.Rng;

namespace MythicWorldGen.Domain.Surface.Stages;

/// <summary>
/// Computes circumference and surface area from radius.
/// </summary>
public static class PhysicalStage
{
    private const double TwoPi = 2.0 * Math.PI;
    private const double FourPi = 4.0 * Math.PI;

    /// <summary>
    /// Runs the physical stage: sets state.CircumferenceKm and state.SurfaceAreaKm2.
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

        state.CircumferenceKm = TwoPi * spec.RadiusKm;
        state.SurfaceAreaKm2 = FourPi * spec.RadiusKm * spec.RadiusKm;
    }
}
