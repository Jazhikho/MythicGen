using System;
using System.Collections.Generic;

namespace MythicWorldGen.Tests.Framework;

/// <summary>
/// Provides minimal assertion helpers for the bootstrap test harness.
/// </summary>
public static class AssertEx
{
    /// <summary>
    /// Asserts that a condition is true.
    /// </summary>
    /// <param name="condition">Condition under test.</param>
    /// <param name="message">Failure message.</param>
    public static void True(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    /// <summary>
    /// Asserts that two values are equal.
    /// </summary>
    /// <typeparam name="T">Value type.</typeparam>
    /// <param name="expected">Expected value.</param>
    /// <param name="actual">Actual value.</param>
    /// <param name="message">Failure message.</param>
    public static void Equal<T>(T expected, T actual, string message)
    {
        bool equals = EqualityComparer<T>.Default.Equals(expected, actual);
        if (!equals)
        {
            throw new InvalidOperationException($"{message} Expected: {expected}. Actual: {actual}.");
        }
    }

    /// <summary>
    /// Asserts that a reference is not null.
    /// </summary>
    /// <param name="value">Reference to inspect.</param>
    /// <param name="message">Failure message.</param>
    public static void NotNull(object? value, string message)
    {
        if (value == null)
        {
            throw new InvalidOperationException(message);
        }
    }
}

