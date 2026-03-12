namespace MythicWorldGen.Tests.Framework;

/// <summary>
/// Captures the outcome of a single executed test.
/// </summary>
public sealed class DotNetTestResult
{
    /// <summary>
    /// Gets or sets the suite name.
    /// </summary>
    public string SuiteName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the test name.
    /// </summary>
    public string TestName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the test passed.
    /// </summary>
    public bool Passed { get; set; }

    /// <summary>
    /// Gets or sets the result message.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the execution duration in milliseconds.
    /// </summary>
    public long DurationMilliseconds { get; set; }
}

