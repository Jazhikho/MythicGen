using System.Collections.Generic;
using System.Linq;
using Godot;
using MythicWorldGen.Tests.Framework;

namespace MythicWorldGen.Tests;

/// <summary>
/// Boots the C# test runner and exits the application with an appropriate status code.
/// </summary>
public partial class TestSceneCSharp : Node
{
    /// <summary>
    /// Runs the registered suites when the scene enters the tree.
    /// </summary>
    public override async void _Ready()
    {
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

        DotNetTestRunner runner = new DotNetTestRunner();
        IReadOnlyList<DotNetTestResult> results = await runner.RunAsync(TestRegistry.CreateSuites(), GD.Print);

        int passedCount = results.Count(static result => result.Passed);
        int failedCount = results.Count - passedCount;

        GD.Print($"SUMMARY Passed={passedCount} Failed={failedCount}");

        if (failedCount > 0)
        {
            GetTree().Quit(1);
            return;
        }

        GetTree().Quit(0);
    }
}
