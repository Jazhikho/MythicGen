using System;
using System.Text;
using Godot;
using MythicWorldGen.Domain.Cosmology;
using MythicWorldGen.Domain.Export;
using MythicWorldGen.Domain.Rng;
using MythicWorldGen.Domain.World;
using MythicWorldGen.Services.Export;

namespace MythicWorldGen.App;

/// <summary>
/// Provides the release-focused cosmology dossier generation workflow.
/// </summary>
public partial class WorldWorkbench : Control
{
    /// <summary>
    /// Emitted when the user requests return to the welcome screen.
    /// </summary>
    [Signal]
    public delegate void ReturnRequestedEventHandler();

    private LineEdit? _worldNameInput;
    private LineEdit? _seedInput;
    private OptionButton? _archetypePicker;
    private RichTextLabel? _dossierPreview;
    private RichTextLabel? _statusOutput;

    private readonly CosmologyGenerator _generator = new CosmologyGenerator();
    private readonly MarkdownWorldExporter _markdownExporter = new MarkdownWorldExporter();
    private readonly JsonWorldExporter _jsonExporter = new JsonWorldExporter();
    private readonly WorldExportFileService _fileService = new WorldExportFileService();

    private WorldProfile? _currentWorldProfile;

    /// <summary>
    /// Gets the last generated world profile, if any.
    /// </summary>
    public WorldProfile? CurrentWorldProfile => _currentWorldProfile;

    /// <summary>
    /// Wires controls and loads the release archetype list.
    /// </summary>
    public override void _Ready()
    {
        _worldNameInput = GetNode<LineEdit>("Root/ControlsPanel/Controls/WorldNameInput");
        _seedInput = GetNode<LineEdit>("Root/ControlsPanel/Controls/SeedInput");
        _archetypePicker = GetNode<OptionButton>("Root/ControlsPanel/Controls/ArchetypePicker");
        _dossierPreview = GetNode<RichTextLabel>("Root/PreviewPanel/PreviewContainer/DossierPreview");
        _statusOutput = GetNode<RichTextLabel>("Root/PreviewPanel/PreviewContainer/StatusOutput");

        Button generateButton = GetNode<Button>("Root/ControlsPanel/Controls/GenerateButton");
        Button regenerateButton = GetNode<Button>("Root/ControlsPanel/Controls/RegenerateButton");
        Button exportMarkdownButton = GetNode<Button>("Root/ControlsPanel/Controls/ExportMarkdownButton");
        Button exportJsonButton = GetNode<Button>("Root/ControlsPanel/Controls/ExportJsonButton");
        Button backButton = GetNode<Button>("Root/ControlsPanel/Controls/BackButton");

        generateButton.Pressed += OnGeneratePressed;
        regenerateButton.Pressed += OnGeneratePressed;
        exportMarkdownButton.Pressed += OnExportMarkdownPressed;
        exportJsonButton.Pressed += OnExportJsonPressed;
        backButton.Pressed += OnBackPressed;

        PopulateArchetypes();
        RenderWelcomeState();
    }

    /// <summary>
    /// Generates a dossier from the current UI state.
    /// </summary>
    public WorldProfile GenerateCurrentDossier()
    {
        WorldGenerationSpec spec = CreateSpecFromInputs();
        SeededRng rng = new SeededRng(spec.Seed);
        _currentWorldProfile = _generator.Generate(spec, rng);
        RenderWorldProfile(_currentWorldProfile);
        AppendStatusLine($"Generated dossier for '{_currentWorldProfile.WorldName}' with archetype '{_currentWorldProfile.CosmologyDossier.Archetype.DisplayName}'.");
        return _currentWorldProfile;
    }

    /// <summary>
    /// Exports the current dossier to Markdown in the default user export directory.
    /// </summary>
    /// <returns>The absolute output path.</returns>
    public string ExportMarkdown()
    {
        return ExportCurrentProfile(_markdownExporter);
    }

    /// <summary>
    /// Exports the current dossier to JSON in the default user export directory.
    /// </summary>
    /// <returns>The absolute output path.</returns>
    public string ExportJson()
    {
        return ExportCurrentProfile(_jsonExporter);
    }

    private void PopulateArchetypes()
    {
        if (_archetypePicker == null)
        {
            throw new InvalidOperationException("ArchetypePicker is not available.");
        }

        _archetypePicker.Clear();
        System.Collections.Generic.IReadOnlyList<CosmologyArchetype> archetypes = CosmologyArchetypeCatalog.GetAll();

        for (int index = 0; index < archetypes.Count; index += 1)
        {
            CosmologyArchetype archetype = archetypes[index];
            _archetypePicker.AddItem(archetype.DisplayName);
            _archetypePicker.SetItemMetadata(index, archetype.Id);
            _archetypePicker.SetItemTooltip(index, archetype.Summary);
        }
    }

    private WorldGenerationSpec CreateSpecFromInputs()
    {
        if (_worldNameInput == null || _seedInput == null || _archetypePicker == null)
        {
            throw new InvalidOperationException("Workbench inputs are not available.");
        }

        if (!int.TryParse(_seedInput.Text, out int seed))
        {
            throw new InvalidOperationException("Seed must be a valid integer.");
        }

        Variant metadata = _archetypePicker.GetItemMetadata(_archetypePicker.Selected);
        string archetypeId = metadata.AsString();
        if (string.IsNullOrWhiteSpace(archetypeId))
        {
            throw new InvalidOperationException("An archetype must be selected.");
        }

        WorldGenerationSpec spec = new WorldGenerationSpec();
        spec.WorldName = _worldNameInput.Text.Trim();
        spec.Seed = seed;
        spec.CosmologyArchetypeId = archetypeId;
        spec.OutputProfileId = "writer_and_neutral";
        spec.SchemaId = "mythicworldgen.cosmology-dossier.v1";
        spec.Validate();
        return spec;
    }

    private string ExportCurrentProfile(IWorldExporter exporter)
    {
        if (_currentWorldProfile == null)
        {
            throw new InvalidOperationException("Generate a dossier before exporting.");
        }

        WorldExportDocument document = exporter.Export(_currentWorldProfile);
        string outputPath = _fileService.WriteToDefaultDirectory(
            _currentWorldProfile.WorldName,
            _currentWorldProfile.CosmologyDossier.Archetype.Id,
            _currentWorldProfile.Provenance.Seed,
            document);
        AppendStatusLine($"Exported {document.ExportFormatId} to {outputPath}");
        return outputPath;
    }

    private void RenderWelcomeState()
    {
        if (_dossierPreview == null || _statusOutput == null)
        {
            throw new InvalidOperationException("Workbench outputs are not available.");
        }

        _dossierPreview.Text = "[center][b]Cosmology Dossier Alpha[/b][/center]\n\nChoose a world name, seed, and cosmology archetype to generate a structured dossier.";
        _statusOutput.Text = "Status:\n- Ready";
    }

    private void RenderWorldProfile(WorldProfile worldProfile)
    {
        if (_dossierPreview == null)
        {
            throw new InvalidOperationException("DossierPreview is not available.");
        }

        CosmologyDossier dossier = worldProfile.CosmologyDossier;
        StringBuilder builder = new StringBuilder();
        builder.AppendLine($"[b]{worldProfile.WorldName}[/b]");
        builder.AppendLine($"Archetype: {dossier.Archetype.DisplayName}");
        builder.AppendLine($"Seed: {worldProfile.Provenance.Seed}");
        builder.AppendLine();
        builder.AppendLine("[b]Creation and Cosmic Premise[/b]");
        builder.AppendLine(dossier.CreationOriginFrame);
        builder.AppendLine();
        builder.AppendLine("[b]Divine Order[/b]");
        builder.AppendLine($"- {dossier.DivineOrder.CosmicArrangement}");
        builder.AppendLine($"- {dossier.DivineOrder.MortalLegitimacy}");
        builder.AppendLine($"- {dossier.DivineOrder.RitualObligation}");
        builder.AppendLine($"- {dossier.DivineOrder.FailureMode}");
        builder.AppendLine();
        builder.AppendLine("[b]Soul and Death[/b]");
        builder.AppendLine($"- {dossier.SoulModel.SoulOrigin}");
        builder.AppendLine($"- {dossier.SoulModel.PostDeathPath}");
        builder.AppendLine($"- {dossier.SoulModel.AncestorRelationship}");
        builder.AppendLine($"- {dossier.SoulModel.SoulRisk}");
        builder.AppendLine();
        builder.AppendLine("[b]Resurrection[/b]");
        if (dossier.ResurrectionRules.IsPossible)
        {
            builder.AppendLine("- Possible under constrained ritual conditions.");
        }
        else
        {
            builder.AppendLine("- Not possible.");
        }

        builder.AppendLine($"- {dossier.ResurrectionRules.AccessRule}");
        builder.AppendLine($"- {dossier.ResurrectionRules.Cost}");
        builder.AppendLine($"- {dossier.ResurrectionRules.SocialConsequence}");
        builder.AppendLine();
        builder.AppendLine("[b]Sacred Geography[/b]");
        builder.AppendLine($"- {dossier.SacredGeography.LandscapePattern}");
        builder.AppendLine($"- {dossier.SacredGeography.SacredSites}");
        builder.AppendLine($"- {dossier.SacredGeography.PilgrimagePattern}");
        builder.AppendLine($"- {dossier.SacredGeography.BoundaryTaboo}");
        builder.AppendLine();
        builder.AppendLine("[b]Monster Ontology[/b]");
        builder.AppendLine($"- {dossier.MonsterOntology.OriginFrame}");
        builder.AppendLine($"- {dossier.MonsterOntology.ClassificationLogic}");
        builder.AppendLine($"- {dossier.MonsterOntology.ContainmentPractice}");
        builder.AppendLine();
        AppendBulletSection(builder, "Cosmological Tensions", dossier.CosmologicalTensions);
        AppendBulletSection(builder, "Story Hooks", dossier.StoryHooks.Hooks);
        AppendBulletSection(builder, "Prompt Questions", dossier.StoryHooks.PromptQuestions);
        AppendBulletSection(builder, "Future Implications", dossier.FutureImplications);
        _dossierPreview.Text = builder.ToString();
    }

    private static void AppendBulletSection(StringBuilder builder, string title, System.Collections.Generic.IReadOnlyList<string> values)
    {
        builder.AppendLine($"[b]{title}[/b]");
        for (int index = 0; index < values.Count; index += 1)
        {
            builder.AppendLine($"- {values[index]}");
        }

        builder.AppendLine();
    }

    private void AppendStatusLine(string message)
    {
        if (_statusOutput == null)
        {
            throw new InvalidOperationException("StatusOutput is not available.");
        }

        if (_statusOutput.Text.Length == 0)
        {
            _statusOutput.Text = "Status:";
        }

        _statusOutput.Text += $"\n- {message}";
    }

    private void OnGeneratePressed()
    {
        try
        {
            GenerateCurrentDossier();
        }
        catch (Exception exception)
        {
            AppendStatusLine($"Generation failed: {exception.Message}");
        }
    }

    private void OnExportMarkdownPressed()
    {
        try
        {
            ExportMarkdown();
        }
        catch (Exception exception)
        {
            AppendStatusLine($"Markdown export failed: {exception.Message}");
        }
    }

    private void OnExportJsonPressed()
    {
        try
        {
            ExportJson();
        }
        catch (Exception exception)
        {
            AppendStatusLine($"JSON export failed: {exception.Message}");
        }
    }

    private void OnBackPressed()
    {
        EmitSignal(SignalName.ReturnRequested);
    }
}

