using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MythicWorldGen.Tests.Framework;

/// <summary>
/// Base type for lightweight C# test suites.
/// </summary>
public abstract class DotNetNativeTestSuite
{
    /// <summary>
    /// Gets the suite name.
    /// </summary>
    public abstract string SuiteName { get; }

    /// <summary>
    /// Builds the test cases contained in the suite.
    /// </summary>
    /// <returns>A read-only list of test cases.</returns>
    public abstract IReadOnlyList<TestCaseDefinition> BuildTests();

    /// <summary>
    /// Creates a synchronous test case.
    /// </summary>
    /// <param name="name">Test name.</param>
    /// <param name="testAction">Synchronous test body.</param>
    /// <returns>A wrapped test case definition.</returns>
    protected TestCaseDefinition Test(string name, Action testAction)
    {
        return new TestCaseDefinition(
            name,
            () =>
            {
                testAction();
                return Task.CompletedTask;
            });
    }

    /// <summary>
    /// Creates an asynchronous test case.
    /// </summary>
    /// <param name="name">Test name.</param>
    /// <param name="testFunc">Asynchronous test body.</param>
    /// <returns>A wrapped test case definition.</returns>
    protected TestCaseDefinition Test(string name, Func<Task> testFunc)
    {
        return new TestCaseDefinition(name, testFunc);
    }
}

