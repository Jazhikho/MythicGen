using MythicWorldGen.Domain.Rng;

namespace MythicWorldGen.Domain.World;

/// <summary>
/// Defines the minimal deterministic generator contract used by future world-generation modules.
/// </summary>
/// <typeparam name="TSpec">Generator input type.</typeparam>
/// <typeparam name="TResult">Generator output type.</typeparam>
public interface IWorldGenerator<in TSpec, out TResult>
{
    /// <summary>
    /// Generates a deterministic result from the provided specification and random source.
    /// </summary>
    /// <param name="spec">Input specification.</param>
    /// <param name="rng">Deterministic random source.</param>
    /// <returns>A deterministic generation result.</returns>
    TResult Generate(TSpec spec, SeededRng rng);
}
