using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class LightkeeperGameplayInstaller
{
    [MenuItem("LIGHTKEEPER/Install Gameplay Package")]
    public static void Install()
    {
        GameObject player = GameObject.Find("Player - Low Poly Fisher");
        GameObject door = GameObject.Find("Lighthouse Door");
        GameObject beacon = GameObject.Find("Warm Beacon Light");
        GameObject firewood = GameObject.Find("Firewood");

        if (player == null)
        {
            EditorUtility.DisplayDialog(
                "LIGHTKEEPER",
                "Player - Low Poly Fisher was not found in the open scene.",
                "OK"
            );
            return;
        }

        if (player.GetComponent<GameInventory>() == null)
            player.AddComponent<GameInventory>();

        if (player.GetComponent<FishingInventory>() == null)
            player.AddComponent<FishingInventory>();

        if (player.GetComponent<LightkeeperUI>() == null)
            player.AddComponent<LightkeeperUI>();

        if (door != null)
        {
            if (door.GetComponent<LighthouseShopStation>() == null)
                door.AddComponent<LighthouseShopStation>();

            if (door.GetComponent<Collider>() == null)
            {
                BoxCollider box = door.AddComponent<BoxCollider>();
                box.size = new Vector3(1.5f, 2f, 1f);
                box.center = Vector3.zero;
            }
        }

        if (beacon != null)
        {
            if (beacon.GetComponent<Light>() == null)
            {
                EditorUtility.DisplayDialog(
                    "LIGHTKEEPER",
                    "Warm Beacon Light has no Light component. No upgrade controller was added.",
                    "OK"
                );
            }
            else if (beacon.GetComponent<LighthouseUpgradeController>() == null)
            {
                beacon.AddComponent<LighthouseUpgradeController>();
            }
        }

        if (firewood != null)
        {
            if (firewood.GetComponent<ResourceNode>() == null)
                firewood.AddComponent<ResourceNode>();

            if (firewood.GetComponent<Collider>() == null)
            {
                BoxCollider box = firewood.AddComponent<BoxCollider>();
                box.size = Vector3.one;
            }
        }

        EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene()
        );

        EditorUtility.DisplayDialog(
            "LIGHTKEEPER",
            "Gameplay package installed!\n\n" +
            "Player: Inventory + UI\n" +
            "Lighthouse Door: Shop\n" +
            "Warm Beacon Light: Upgrades\n" +
            "Firewood: Resource gathering\n\n" +
            "Save the scene with Ctrl+S.",
            "Great!"
        );
    }
}
