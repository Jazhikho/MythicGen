using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace MythicWorldGen.Tests.Framework;

/// <summary>
/// Executes registered test suites and returns structured results.
/// </summary>
public sealed class DotNetTestRunner
{
    /// <summary>
    /// Executes the provided suites in registration order.
    /// </summary>
    /// <param name="suites">Suites to execute.</param>
    /// <param name="logger">Logger callback.</param>
    /// <returns>The executed test results.</returns>
    public async Task<IReadOnlyList<DotNetTestResult>> RunAsync(IEnumerable<DotNetNativeTestSuite> suites, Action<string> logger)
    {
        List<DotNetTestResult> results = new List<DotNetTestResult>();

        foreach (DotNetNativeTestSuite suite in suites)
        {
            IReadOnlyList<TestCaseDefinition> tests = suite.BuildTests();
            logger($"SUITE {suite.SuiteName} ({tests.Count} tests)");

            foreach (TestCaseDefinition test in tests)
            {
                Stopwatch stopwatch = Stopwatch.StartNew();
                DotNetTestResult result = new DotNetTestResult();
                result.SuiteName = suite.SuiteName;
                result.TestName = test.Name;

                try
                {
                    await test.ExecuteAsync();
                    stopwatch.Stop();
                    result.Passed = true;
                    result.Message = "PASS";
                    result.DurationMilliseconds = stopwatch.ElapsedMilliseconds;
                    logger($"PASS {suite.SuiteName} :: {test.Name} ({result.DurationMilliseconds} ms)");
                }
                catch (Exception exception)
                {
                    stopwatch.Stop();
                    result.Passed = false;
                    result.Message = exception.ToString();
                    result.DurationMilliseconds = stopwatch.ElapsedMilliseconds;
                    logger($"FAIL {suite.SuiteName} :: {test.Name} ({result.DurationMilliseconds} ms)");
                    logger(exception.ToString());
                }

                results.Add(result);
            }
        }

        return results;
    }
}

