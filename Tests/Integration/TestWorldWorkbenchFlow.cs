using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Godot;
using MythicWorldGen.Domain.Cosmology;
using MythicWorldGen.Tests.Framework;

namespace MythicWorldGen.Tests.Integration;

/// <summary>
/// Covers generate and export flow through the release workbench.
/// </summary>
public sealed class TestWorldWorkbenchFlow : DotNetNativeTestSuite
{
    /// <inheritdoc />
    public override string SuiteName => nameof(TestWorldWorkbenchFlow);

    /// <inheritdoc />
    public override IReadOnlyList<TestCaseDefinition> BuildTests()
    {
        return new List<TestCaseDefinition>
        {
            Test("Workbench generates and exports dossiers", WorkbenchGeneratesAndExportsDossiersAsync),
        };
    }

    private static async Task WorkbenchGeneratesAndExportsDossiersAsync()
    {
        App.WorldWorkbench workbench = await IntegrationTestUtils.AddSceneToRootAsync<App.WorldWorkbench>("res://src/app/world_workbench/WorldWorkbench.tscn");

        LineEdit worldNameInput = workbench.GetNode<LineEdit>("Root/ControlsPanel/Controls/WorldNameInput");
        LineEdit seedInput = workbench.GetNode<LineEdit>("Root/ControlsPanel/Controls/SeedInput");
        OptionButton archetypePicker = workbench.GetNode<OptionButton>("Root/ControlsPanel/Controls/ArchetypePicker");

        worldNameInput.Text = "Workbench Test";
        seedInput.Text = "7777";
        archetypePicker.Select(1);

        workbench.GenerateCurrentDossier();
        AssertEx.NotNull(workbench.CurrentWorldProfile, "GenerateCurrentDossier should produce a world profile.");
        AssertEx.Equal(CosmologyArchetypeCatalog.CovenantCosmosId, workbench.CurrentWorldProfile!.CosmologyDossier.Archetype.Id, "Selected archetype should match the generated dossier.");

        string markdownPath = workbench.ExportMarkdown();
        string jsonPath = workbench.ExportJson();

        AssertEx.True(File.Exists(markdownPath), "Markdown export should create a file.");
        AssertEx.True(File.Exists(jsonPath), "JSON export should create a file.");

        await IntegrationTestUtils.RemoveNodeAsync(workbench);
    }
}
