using System.Collections.Generic;
using MythicWorldGen.App.Surface;
using MythicWorldGen.Tests.Framework;

namespace MythicWorldGen.Tests.Unit;

/// <summary>
/// Covers NormalMapBuilder output dimensions and content.
/// </summary>
public sealed class TestNormalMapBuilder : DotNetNativeTestSuite
{
    /// <inheritdoc />
    public override string SuiteName => nameof(TestNormalMapBuilder);

    /// <inheritdoc />
    public override IReadOnlyList<TestCaseDefinition> BuildTests()
    {
        return new List<TestCaseDefinition>
        {
            Test("Output dimensions match input", OutputDimensionsMatchInput),
            Test("Output varies when height varies", OutputVariesWhenHeightVaries),
        };
    }

    private static void OutputDimensionsMatchInput()
    {
        int width = 8;
        int height = 4;
        float[] heightData = new float[width * height];
        for (int i = 0; i < heightData.Length; i += 1)
        {
            heightData[i] = 0.5f;
        }

        byte[] rgb = NormalMapBuilder.Build(heightData, width, height);

        AssertEx.Equal(width * height * 3, rgb.Length, "Output must have 3 bytes per pixel.");
    }

    private static void OutputVariesWhenHeightVaries()
    {
        int width = 4;
        int height = 4;
        float[] heightData = new float[width * height];
        for (int i = 0; i < heightData.Length; i += 1)
        {
            int x = i % width;
            int y = i / width;
            heightData[i] = (float)x / width * (float)y / height;
        }

        byte[] rgb = NormalMapBuilder.Build(heightData, width, height);

        bool hasVariation = false;
        byte firstR = rgb[0];
        for (int i = 0; i < rgb.Length; i += 3)
        {
            if (rgb[i] != firstR || rgb[i + 1] != rgb[1] || rgb[i + 2] != rgb[2])
            {
                hasVariation = true;
                break;
            }
        }

        AssertEx.True(hasVariation, "Output must vary when height varies.");
    }
}
