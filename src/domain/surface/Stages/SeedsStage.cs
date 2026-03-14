using System;
using System.Collections.Generic;
using MythicWorldGen.Domain.Rng;

namespace MythicWorldGen.Domain.Surface.Stages;

/// <summary>
/// Populates state.SubSeeds with deterministic seeds per stage name.
/// </summary>
public static class SeedsStage
{
    private static readonly string[] StageNames =
    {
        "terrain", "warp_a", "warp_b", "detail", "ridges",
        "climate", "hydro", "spare_a", "spare_b", "spare_c",
    };

    /// <summary>
    /// Runs the seeds stage: fills state.SubSeeds from spec.Seed.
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

        state.SubSeeds = new Dictionary<string, int>();
        foreach (string name in StageNames)
        {
            SeededRng forked = rng.Fork(name);
            int subSeed = CombineSeedAndSalt(spec.Seed, name);
            state.SubSeeds[name] = subSeed;
        }
    }

    private static int CombineSeedAndSalt(int seed, string salt)
    {
        unchecked
        {
            int hash = 17;
            hash = (hash * 31) + seed;
            for (int i = 0; i < salt.Length; i += 1)
            {
                hash = (hash * 31) + salt[i];
            }

            return hash;
        }
    }
}
