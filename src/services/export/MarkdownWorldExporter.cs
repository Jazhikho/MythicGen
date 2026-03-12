using System;
using System.Text;
using MythicWorldGen.Domain.Cosmology;
using MythicWorldGen.Domain.Export;
using MythicWorldGen.Domain.World;

namespace MythicWorldGen.Services.Export;

/// <summary>
/// Exports neutral world data to a writer-facing Markdown dossier.
/// </summary>
public sealed class MarkdownWorldExporter : IWorldExporter
{
    /// <inheritdoc />
    public string ExportFormatId => "markdown.cosmology_dossier.v1";

    /// <inheritdoc />
    public string FileExtension => "md";

    /// <inheritdoc />
    public WorldExportDocument Export(WorldProfile worldProfile)
    {
        if (worldProfile == null)
        {
            throw new ArgumentNullException(nameof(worldProfile));
        }

        GeneratorProvenance provenance = worldProfile.Provenance.WithExportFormat(ExportFormatId);
        string content = BuildMarkdown(worldProfile, provenance);

        WorldExportDocument document = new WorldExportDocument();
        document.ExportFormatId = ExportFormatId;
        document.FileExtension = FileExtension;
        document.Content = content;
        document.Provenance = provenance;
        return document;
    }

    private static string BuildMarkdown(WorldProfile worldProfile, GeneratorProvenance provenance)
    {
        CosmologyDossier dossier = worldProfile.CosmologyDossier;
        StringBuilder builder = new StringBuilder();
        builder.AppendLine($"# {worldProfile.WorldName}");
        builder.AppendLine();
        builder.AppendLine($"**Archetype:** {dossier.Archetype.DisplayName}");
        builder.AppendLine($"**Seed:** {provenance.Seed}");
        builder.AppendLine($"**Schema:** {worldProfile.GenerationSpec.SchemaId}");
        builder.AppendLine($"**Export Format:** {provenance.ExportFormatId}");
        builder.AppendLine();
        builder.AppendLine("## Creation and Cosmic Premise");
        builder.AppendLine(dossier.CreationOriginFrame);
        builder.AppendLine();
        builder.AppendLine("## Divine Order");
        builder.AppendLine($"- Cosmic Arrangement: {dossier.DivineOrder.CosmicArrangement}");
        builder.AppendLine($"- Mortal Legitimacy: {dossier.DivineOrder.MortalLegitimacy}");
        builder.AppendLine($"- Ritual Obligation: {dossier.DivineOrder.RitualObligation}");
        builder.AppendLine($"- Failure Mode: {dossier.DivineOrder.FailureMode}");
        builder.AppendLine();
        builder.AppendLine("## Soul and Death");
        builder.AppendLine($"- Soul Origin: {dossier.SoulModel.SoulOrigin}");
        builder.AppendLine($"- Post-Death Path: {dossier.SoulModel.PostDeathPath}");
        builder.AppendLine($"- Ancestor Relationship: {dossier.SoulModel.AncestorRelationship}");
        builder.AppendLine($"- Soul Risk: {dossier.SoulModel.SoulRisk}");
        builder.AppendLine();
        builder.AppendLine("## Resurrection");
        if (dossier.ResurrectionRules.IsPossible)
        {
            builder.AppendLine("- Possible: Yes");
        }
        else
        {
            builder.AppendLine("- Possible: No");
        }
        builder.AppendLine($"- Access Rule: {dossier.ResurrectionRules.AccessRule}");
        builder.AppendLine($"- Cost: {dossier.ResurrectionRules.Cost}");
        builder.AppendLine($"- Social Consequence: {dossier.ResurrectionRules.SocialConsequence}");
        builder.AppendLine();
        builder.AppendLine("## Sacred Geography");
        builder.AppendLine($"- Pattern: {dossier.SacredGeography.LandscapePattern}");
        builder.AppendLine($"- Sacred Sites: {dossier.SacredGeography.SacredSites}");
        builder.AppendLine($"- Pilgrimage: {dossier.SacredGeography.PilgrimagePattern}");
        builder.AppendLine($"- Boundary Taboo: {dossier.SacredGeography.BoundaryTaboo}");
        builder.AppendLine();
        builder.AppendLine("## Monster Ontology");
        builder.AppendLine($"- Origin Frame: {dossier.MonsterOntology.OriginFrame}");
        builder.AppendLine($"- Classification Logic: {dossier.MonsterOntology.ClassificationLogic}");
        builder.AppendLine($"- Containment Practice: {dossier.MonsterOntology.ContainmentPractice}");
        builder.AppendLine();
        AppendList(builder, "## Cosmological Tensions", dossier.CosmologicalTensions);
        AppendList(builder, "## Story Hooks", dossier.StoryHooks.Hooks);
        AppendList(builder, "## Prompt Questions", dossier.StoryHooks.PromptQuestions);
        AppendList(builder, "## Future Implications", dossier.FutureImplications);
        builder.AppendLine("## Provenance");
        builder.AppendLine($"- Generator Version: {provenance.GeneratorVersion}");
        builder.AppendLine($"- Schema Version: {provenance.SchemaVersion}");
        builder.AppendLine($"- Archetype Id: {provenance.ArchetypeId}");
        builder.AppendLine($"- Source Id: {provenance.SourceId}");
        return builder.ToString();
    }

    private static void AppendList(StringBuilder builder, string title, System.Collections.Generic.IReadOnlyList<string> values)
    {
        builder.AppendLine(title);
        for (int index = 0; index < values.Count; index += 1)
        {
            builder.AppendLine($"- {values[index]}");
        }

        builder.AppendLine();
    }
}
