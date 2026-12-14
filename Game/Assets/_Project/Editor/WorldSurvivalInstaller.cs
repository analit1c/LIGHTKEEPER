using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class WorldSurvivalInstaller
{
    [MenuItem("LIGHTKEEPER/Install World Survival")]
    public static void Install()
    {
        GameObject player = GameObject.Find("Player - Low Poly Fisher");
        GameObject campfire = GameObject.Find("Campfire");

        if (player == null)
        {
            Debug.LogError("LIGHTKEEPER: Player - Low Poly Fisher was not found.");
            return;
        }

        if (campfire == null)
        {
            Debug.LogError("LIGHTKEEPER: Campfire was not found.");
            return;
        }

        if (player.GetComponent<PlayerWaterSafety>() == null)
        {
            player.AddComponent<PlayerWaterSafety>();
            Debug.Log("LIGHTKEEPER: Water rescue installed on player.");
        }

        if (campfire.GetComponent<CampfireRestStation>() == null)
        {
            campfire.AddComponent<CampfireRestStation>();
            Debug.Log("LIGHTKEEPER: Campfire rest installed.");
        }

        Collider existingCollider = campfire.GetComponent<Collider>();

        if (existingCollider == null)
        {
            SphereCollider sphere = campfire.AddComponent<SphereCollider>();
            sphere.isTrigger = true;
            sphere.radius = 1.5f;
            sphere.center = new Vector3(0f, 0.7f, 0f);

            Debug.Log("LIGHTKEEPER: Campfire interaction collider installed.");
        }

        EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("LIGHTKEEPER: World Survival installation complete. Save the scene with Ctrl+S.");
    }
}
