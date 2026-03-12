using System;
using System.Threading.Tasks;
using Godot;

namespace MythicWorldGen.Tests.Framework;

/// <summary>
/// Provides helpers for scene-loading integration tests.
/// </summary>
public static class IntegrationTestUtils
{
    /// <summary>
    /// Instantiates a scene and adds it to the root viewport.
    /// </summary>
    /// <typeparam name="T">Scene node type.</typeparam>
    /// <param name="scenePath">Scene resource path.</param>
    /// <returns>The instantiated node after one frame of processing.</returns>
    public static async Task<T> AddSceneToRootAsync<T>(string scenePath)
        where T : Node
    {
        PackedScene? packedScene = ResourceLoader.Load<PackedScene>(scenePath);
        if (packedScene == null)
        {
            throw new InvalidOperationException($"Unable to load scene: {scenePath}");
        }

        T? scene = packedScene.InstantiateOrNull<T>();
        if (scene == null)
        {
            throw new InvalidOperationException($"Unable to instantiate scene: {scenePath}");
        }

        SceneTree sceneTree = GetSceneTree();
        Window root = sceneTree.Root;
        root.CallDeferred(Node.MethodName.AddChild, scene);
        await scene.ToSignal(scene, Node.SignalName.Ready);
        await root.ToSignal(sceneTree, SceneTree.SignalName.ProcessFrame);
        return scene;
    }

    /// <summary>
    /// Removes a node from the tree and waits one frame.
    /// </summary>
    /// <param name="node">Node to remove.</param>
    public static async Task RemoveNodeAsync(Node node)
    {
        SceneTree sceneTree = GetSceneTree();
        Window root = sceneTree.Root;
        node.QueueFree();
        await root.ToSignal(sceneTree, SceneTree.SignalName.ProcessFrame);
    }

    private static SceneTree GetSceneTree()
    {
        SceneTree? sceneTree = Engine.GetMainLoop() as SceneTree;
        if (sceneTree == null)
        {
            throw new InvalidOperationException("SceneTree is not available.");
        }

        return sceneTree;
    }
}
