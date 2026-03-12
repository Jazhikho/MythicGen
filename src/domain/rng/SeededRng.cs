using System;

namespace MythicWorldGen.Domain.Rng;

/// <summary>
/// Provides deterministic random values derived from a single seed.
/// </summary>
public sealed class SeededRng
{
    private readonly Random _random;

    /// <summary>
    /// Initializes a new deterministic random source.
    /// </summary>
    /// <param name="seed">Seed used to initialize the generator.</param>
    public SeededRng(int seed)
    {
        Seed = seed;
        _random = new Random(seed);
    }

    /// <summary>
    /// Gets the seed used for this generator instance.
    /// </summary>
    public int Seed { get; }

    /// <summary>
    /// Returns a random integer within the provided range.
    /// </summary>
    /// <param name="minInclusive">Inclusive lower bound.</param>
    /// <param name="maxExclusive">Exclusive upper bound.</param>
    /// <returns>A deterministic integer in the requested range.</returns>
    public int NextInt(int minInclusive, int maxExclusive)
    {
        if (maxExclusive <= minInclusive)
        {
            throw new ArgumentOutOfRangeException(nameof(maxExclusive), "The upper bound must be greater than the lower bound.");
        }

        return _random.Next(minInclusive, maxExclusive);
    }

    /// <summary>
    /// Returns a deterministic floating-point value in the range [0, 1).
    /// </summary>
    /// <returns>A deterministic floating-point value.</returns>
    public double NextDouble()
    {
        return _random.NextDouble();
    }

    /// <summary>
    /// Returns a deterministic index from the provided collection size.
    /// </summary>
    /// <param name="count">The number of available entries.</param>
    /// <returns>A zero-based deterministic index.</returns>
    public int ChooseIndex(int count)
    {
        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Count must be greater than zero.");
        }

        return _random.Next(0, count);
    }

    /// <summary>
    /// Creates a deterministic child generator derived from the current seed and the provided salt.
    /// </summary>
    /// <param name="salt">Stable text used to derive the child generator.</param>
    /// <returns>A new deterministic child generator.</returns>
    public SeededRng Fork(string salt)
    {
        if (string.IsNullOrWhiteSpace(salt))
        {
            throw new ArgumentException("Salt is required.", nameof(salt));
        }

        int derivedSeed = CombineSeedAndSalt(Seed, salt);
        return new SeededRng(derivedSeed);
    }

    private static int CombineSeedAndSalt(int seed, string salt)
    {
        unchecked
        {
            int hash = 17;
            hash = (hash * 31) + seed;

            for (int index = 0; index < salt.Length; index += 1)
            {
                hash = (hash * 31) + salt[index];
            }

            return hash;
        }
    }
}

