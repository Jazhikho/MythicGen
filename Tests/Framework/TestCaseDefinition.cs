using System;
using System.Threading.Tasks;

namespace MythicWorldGen.Tests.Framework;

/// <summary>
/// Defines a single executable test case.
/// </summary>
public sealed class TestCaseDefinition
{
    /// <summary>
    /// Initializes a new test case definition.
    /// </summary>
    /// <param name="name">Test name.</param>
    /// <param name="executeAsync">Asynchronous test body.</param>
    public TestCaseDefinition(string name, Func<Task> executeAsync)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Test name is required.", nameof(name));
        }

        Name = name;
        ExecuteAsync = executeAsync ?? throw new ArgumentNullException(nameof(executeAsync));
    }

    /// <summary>
    /// Gets the test name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the asynchronous test body.
    /// </summary>
    public Func<Task> ExecuteAsync { get; }
}

