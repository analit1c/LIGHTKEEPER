using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class AudioSceneInstaller
{
    private const string AudioRootName = "LIGHTKEEPER Audio";
    private const string AudioFolder = "Assets/Audio/";

    [MenuItem("LIGHTKEEPER/Audio/Install Audio System")]
    public static void Install()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.isLoaded)
        {
            Debug.LogError("LIGHTKEEPER Audio: Open LIGHTKEEPER_Main scene first.");
            return;
        }

        GameObject root = GameObject.Find(AudioRootName);
        if (root == null)
            root = new GameObject(AudioRootName);

        GameAudioManager manager = root.GetComponent<GameAudioManager>();
        if (manager == null)
            manager = root.AddComponent<GameAudioManager>();

        AssignManagerClips(manager);

        Transform campfire = FindTransform("Campfire");
        if (campfire != null)
            ConfigureEmitter(campfire.gameObject, "Campfire Fire Loop",
                Load("Environment/ogon.mp3"), 0.9775f, 2f, 16f);

        CreateWorldEmitter(root.transform, "Ocean Waves North",
            new Vector3(0f, 0.5f, 23f), Load("Ambience/volni.mp3"), 0.23f, 4f, 31f);
        CreateWorldEmitter(root.transform, "Ocean Waves East",
            new Vector3(23f, 0.5f, 0f), Load("Ambience/volni.mp3"), 0.23f, 4f, 31f);
        CreateWorldEmitter(root.transform, "Ocean Waves South",
            new Vector3(0f, 0.5f, -23f), Load("Ambience/volni.mp3"), 0.23f, 4f, 31f);
        CreateWorldEmitter(root.transform, "Ocean Waves West",
            new Vector3(-23f, 0.5f, 0f), Load("Ambience/volni.mp3"), 0.23f, 4f, 31f);

        CreateWorldEmitter(root.transform, "Seagulls East",
            new Vector3(20f, 5f, 9f), Load("Ambience/chaiki.mp3"), 0.18f, 7f, 34f);
        CreateWorldEmitter(root.transform, "Seagulls West",
            new Vector3(-19f, 5f, -8f), Load("Ambience/chaiki.mp3"), 0.15f, 7f, 34f);

        CreateTreeEmitter(root.transform, "Low Poly Tree 02", "Birds Grove North",
            Load("Ambience/ptichki.mp3"), 0.16f);
        CreateTreeEmitter(root.transform, "Low Poly Tree 08", "Birds Grove East",
            Load("Ambience/ptichki.mp3"), 0.16f);
        CreateTreeEmitter(root.transform, "Low Poly Tree 50", "Birds Grove South",
            Load("Ambience/ptichki.mp3"), 0.16f);

        GameObject player = GameObject.Find("Player - Low Poly Fisher");
        if (player != null && player.GetComponent<PlayerFootstepAudio>() == null)
            player.AddComponent<PlayerFootstepAudio>();

        EditorUtility.SetDirty(root);
        EditorSceneManager.MarkSceneDirty(scene);

        Debug.Log("LIGHTKEEPER Audio: Installation complete. Save the scene with Ctrl+S. Check the Audio Manager and emitter objects in the Hierarchy.");
    }

    private static void AssignManagerClips(GameAudioManager manager)
    {
        SerializedObject serialized = new SerializedObject(manager);

        SetFloat(serialized, "musicVolume", 0.12f);
        SetFloat(serialized, "footstepsVolume", 0.30f);

        SetClip(serialized, "musicClip", "Music/muzika.mp3");
        SetClip(serialized, "windAmbienceClip", "Ambience/veter.mp3");

        SetClip(serialized, "fishingCastClip", "Fishing/udochka  zakid.mp3");
        SetClip(serialized, "fishingBiteClip", "Fishing/poplavok.mp3");
        SetClip(serialized, "fishingReelClip", "Fishing/udochka krutitsya.mp3");
        SetClip(serialized, "fishingCatchClip", "Fishing/poimal  ribku.mp3");

        SetClip(serialized, "footstepsWoodClip", "Player/shag derevo.mp3");

        SetClip(serialized, "oceanAmbienceClip", "Ambience/volni.mp3");
        SetClip(serialized, "birdsAmbienceClip", "Ambience/ptichki.mp3");
        SetClip(serialized, "seagullsAmbienceClip", "Ambience/chaiki.mp3");
        SetClip(serialized, "campfireLoopClip", "Environment/ogon.mp3");

        SetClip(serialized, "uiClickClip", "UI/ui1.mp3");
        SetClip(serialized, "uiOpenClip", "UI/ui2.mp3");
        SetClip(serialized, "coinEarnedClip", "UI/monetka.mp3");

        SetClip(serialized, "playerHurtClip", "Player/damage.mp3");
        SetClip(serialized, "playerDeathClip", "Player/smert.mp3");

        SerializedProperty groundSteps = serialized.FindProperty("footstepsGroundClips");
        if (groundSteps != null)
        {
            string[] paths =
            {
                "Player/shag1.mp3",
                "Player/shag2.mp3",
                "Player/shag3.mp3"
            };

            groundSteps.arraySize = paths.Length;
            for (int i = 0; i < paths.Length; i++)
                groundSteps.GetArrayElementAtIndex(i).objectReferenceValue = Load(paths[i]);
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(manager);
    }

    private static void SetFloat(SerializedObject serialized, string propertyName, float value)
    {
        SerializedProperty property = serialized.FindProperty(propertyName);
        if (property != null)
            property.floatValue = value;
    }
    private static void SetClip(SerializedObject serialized, string propertyName, string relativePath)
    {
        SerializedProperty property = serialized.FindProperty(propertyName);
        if (property == null)
        {
            Debug.LogWarning("LIGHTKEEPER Audio: Serialized field not found: " + propertyName);
            return;
        }

        AudioClip clip = Load(relativePath);
        property.objectReferenceValue = clip;

        if (clip == null)
            Debug.LogWarning("LIGHTKEEPER Audio: Audio file not found: " + AudioFolder + relativePath);
    }

    private static AudioClip Load(string relativePath)
    {
        return AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + relativePath);
    }

    private static void CreateWorldEmitter(Transform parent, string objectName,
        Vector3 position, AudioClip clip, float volume, float minDistance, float maxDistance)
    {
        Transform existing = parent.Find(objectName);
        GameObject emitterObject;

        if (existing != null)
            emitterObject = existing.gameObject;
        else
        {
            emitterObject = new GameObject(objectName);
            emitterObject.transform.SetParent(parent, true);
        }

        emitterObject.transform.position = position;
        ConfigureEmitter(emitterObject, objectName, clip, volume, minDistance, maxDistance);
    }

    private static void CreateTreeEmitter(Transform parent, string treeName, string emitterName,
        AudioClip clip, float volume)
    {
        Transform tree = FindTransform(treeName);
        Vector3 position = tree != null
            ? tree.position + Vector3.up * 3.5f
            : new Vector3(0f, 5f, 0f);

        CreateWorldEmitter(parent, emitterName, position, clip, volume, 5f, 23f);
    }

    private static void ConfigureEmitter(GameObject target, string label, AudioClip clip,
        float volume, float minDistance, float maxDistance)
    {
        if (clip == null)
            return;

        AudioSource source = target.GetComponent<AudioSource>();
        if (source == null)
            source = target.AddComponent<AudioSource>();

        source.clip = clip;
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Logarithmic;
        source.minDistance = minDistance;
        source.maxDistance = maxDistance;
        source.dopplerLevel = 0f;
        source.spread = 45f;

        SpatialAudioEmitter emitter = target.GetComponent<SpatialAudioEmitter>();
        if (emitter == null)
            emitter = target.AddComponent<SpatialAudioEmitter>();

        SerializedObject serialized = new SerializedObject(emitter);
        serialized.FindProperty("clip").objectReferenceValue = clip;
        serialized.FindProperty("baseVolume").floatValue = volume;
        serialized.FindProperty("minDistance").floatValue = minDistance;
        serialized.FindProperty("maxDistance").floatValue = maxDistance;
        serialized.FindProperty("randomStartOffset").boolValue = true;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        EditorUtility.SetDirty(target);
        EditorUtility.SetDirty(emitter);
    }

    private static Transform FindTransform(string objectName)
    {
        GameObject found = GameObject.Find(objectName);
        return found != null ? found.transform : null;
    }
}


