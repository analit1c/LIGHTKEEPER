using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class LightkeeperBuildSceneSetup
{
    private const string MenuScene = "Assets/Scenes/MainMenu.unity";
    private const string GameScene = "Assets/Scenes/LIGHTKEEPER_Main.unity";

    [MenuItem("LIGHTKEEPER/Setup Build Scenes")]
    public static void SetupBuildScenes()
    {
        if (!System.IO.File.Exists(MenuScene) ||
            !System.IO.File.Exists(GameScene))
        {
            EditorUtility.DisplayDialog(
                "LIGHTKEEPER",
                "MainMenu or LIGHTKEEPER_Main scene was not found.",
                "OK");
            return;
        }

        var result = new List<EditorBuildSettingsScene>();

        result.Add(new EditorBuildSettingsScene(MenuScene, true));
        result.Add(new EditorBuildSettingsScene(GameScene, true));

        foreach (var scene in EditorBuildSettings.scenes)
        {
            if (scene.path == MenuScene || scene.path == GameScene)
                continue;

            result.Add(scene);
        }

        EditorBuildSettings.scenes = result.ToArray();

        AssetDatabase.SaveAssets();

        Debug.Log("LIGHTKEEPER: Build scenes configured successfully.");

        foreach (var scene in EditorBuildSettings.scenes)
            Debug.Log("Build Scene: " + scene.path + " | Enabled: " + scene.enabled);

        EditorUtility.DisplayDialog(
            "LIGHTKEEPER",
            "Build scenes configured!\n\n" +
            "0 - MainMenu\n" +
            "1 - LIGHTKEEPER_Main",
            "OK");
    }
}
