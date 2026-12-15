using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

public static class LightkeeperMainMenuBuilder
{
    private const string ScenePath = "Assets/Scenes/MainMenu.unity";
    private const string BackgroundPath =
        "Assets/_Project/Art/MainMenuBackground.png";

    [MenuItem("LIGHTKEEPER/Build Main Menu")]
    public static void BuildMainMenu()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        if (File.Exists(ScenePath))
        {
            if (!EditorUtility.DisplayDialog(
                "LIGHTKEEPER",
                "MainMenu.unity already exists. Replace it?",
                "Replace",
                "Cancel"))
                return;
        }

        TextureImporter importer =
            AssetImporter.GetAtPath(BackgroundPath) as TextureImporter;

        if (importer == null)
        {
            EditorUtility.DisplayDialog(
                "LIGHTKEEPER",
                "Background image was not imported. Wait for Unity and try again.",
                "OK");
            return;
        }

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();

        Sprite background =
            AssetDatabase.LoadAssetAtPath<Sprite>(BackgroundPath);

        if (background == null)
        {
            Debug.LogError("LIGHTKEEPER: Background sprite not found.");
            return;
        }

        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single);

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);

        Camera mainCamera = cameraObject.AddComponent<Camera>();
        mainCamera.clearFlags = CameraClearFlags.SolidColor;
        mainCamera.backgroundColor = new Color(0.02f, 0.035f, 0.05f);
        mainCamera.orthographic = true;
        mainCamera.orthographicSize = 5f;
        mainCamera.nearClipPlane = 0.1f;
        mainCamera.farClipPlane = 100f;

        cameraObject.AddComponent<AudioListener>();

        GameObject canvasObject = new GameObject(
            "MainMenuCanvas",
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        Image backgroundImage = CreateImage(
            "Background", canvasObject.transform, background);

        Stretch(backgroundImage.rectTransform);
        backgroundImage.preserveAspect = false;

        Image shade = CreateImage(
            "DarkOverlay", canvasObject.transform, null);

        Stretch(shade.rectTransform);
        shade.color = new Color(0.02f, 0.04f, 0.06f, 0.38f);

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        if (font == null)
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        CreateText(
            "GameTitle",
            canvasObject.transform,
            "LIGHTKEEPER",
            font,
            76,
            FontStyle.Bold,
            new Vector2(0, 260),
            new Vector2(850, 110));

        CreateText(
            "Subtitle",
            canvasObject.transform,
            "SURVIVE. RESTORE. GUIDE THE LIGHT.",
            font,
            22,
            FontStyle.Normal,
            new Vector2(0, 190),
            new Vector2(850, 45));

        GameObject settingsPanel = CreatePanel(
            "SettingsPanel",
            canvasObject.transform,
            new Vector2(650, 430),
            new Color(0.035f, 0.055f, 0.065f, 0.96f));

        CreateText(
            "SettingsTitle",
            settingsPanel.transform,
            "SETTINGS",
            font,
            42,
            FontStyle.Bold,
            new Vector2(0, 125),
            new Vector2(550, 70));

        CreateText(
            "SettingsDescription",
            settingsPanel.transform,
            "Audio and display settings will be configured here.",
            font,
            20,
            FontStyle.Normal,
            new Vector2(0, 20),
            new Vector2(540, 80));

        GameObject manager = new GameObject("MainMenuManager");
        MainMenuController controller =
            manager.AddComponent<MainMenuController>();

        SerializedObject serializedController =
            new SerializedObject(controller);

        serializedController.FindProperty("settingsPanel")
            .objectReferenceValue = settingsPanel;

        serializedController.FindProperty("gameSceneName")
            .stringValue = "LIGHTKEEPER_Main";

        serializedController.ApplyModifiedPropertiesWithoutUndo();

        Button play = CreateButton(
            "PlayButton", canvasObject.transform,
            "PLAY", font, new Vector2(0, 65));

        Button settings = CreateButton(
            "SettingsButton", canvasObject.transform,
            "SETTINGS", font, new Vector2(0, -25));

        Button quit = CreateButton(
            "QuitButton", canvasObject.transform,
            "QUIT", font, new Vector2(0, -115));

        Button back = CreateButton(
            "BackButton", settingsPanel.transform,
            "BACK", font, new Vector2(0, -135));

        UnityEventTools.AddPersistentListener(
            play.onClick, controller.PlayGame);

        UnityEventTools.AddPersistentListener(
            settings.onClick, controller.OpenSettings);

        UnityEventTools.AddPersistentListener(
            quit.onClick, controller.QuitGame);

        UnityEventTools.AddPersistentListener(
            back.onClick, controller.CloseSettings);

        if (Object.FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystemObject = new GameObject(
                "EventSystem",
                typeof(EventSystem),
                typeof(InputSystemUIInputModule));

            InputSystemUIInputModule inputModule =
                eventSystemObject.GetComponent<InputSystemUIInputModule>();

            inputModule.AssignDefaultActions();
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Selection.activeGameObject = canvasObject;

        EditorUtility.DisplayDialog(
            "LIGHTKEEPER",
            "Main Menu scene created successfully!\n\n" +
            "Scene: " + ScenePath +
            "\n\nCheck the scene before adding it to Build Settings.",
            "OK");

        Debug.Log("LIGHTKEEPER: Main Menu scene created at " + ScenePath);
    }

    private static Image CreateImage(
        string objectName,
        Transform parent,
        Sprite sprite)
    {
        GameObject go = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));

        go.transform.SetParent(parent, false);

        Image image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.raycastTarget = false;

        return image;
    }

    private static GameObject CreatePanel(
        string objectName,
        Transform parent,
        Vector2 size,
        Color color)
    {
        GameObject go = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));

        go.transform.SetParent(parent, false);

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;

        go.GetComponent<Image>().color = color;

        return go;
    }

    private static Text CreateText(
        string objectName,
        Transform parent,
        string content,
        Font font,
        int fontSize,
        FontStyle style,
        Vector2 position,
        Vector2 size)
    {
        GameObject go = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Text));

        go.transform.SetParent(parent, false);

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Text text = go.GetComponent<Text>();
        text.text = content;
        text.font = font;
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.raycastTarget = false;

        return text;
    }

    private static Button CreateButton(
        string objectName,
        Transform parent,
        string caption,
        Font font,
        Vector2 position)
    {
        GameObject go = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Button));

        go.transform.SetParent(parent, false);

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(340, 68);

        Image image = go.GetComponent<Image>();
        image.color = new Color(0.035f, 0.075f, 0.085f, 0.92f);

        Button button = go.GetComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;

        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.10f, 0.17f, 0.18f, 0.95f);
        colors.highlightedColor = new Color(0.22f, 0.34f, 0.32f, 1f);
        colors.pressedColor = new Color(0.32f, 0.42f, 0.36f, 1f);
        colors.selectedColor = colors.highlightedColor;
        colors.fadeDuration = 0.15f;
        button.colors = colors;

        CreateText(
            "Label", go.transform, caption, font,
            25, FontStyle.Bold, Vector2.zero,
            new Vector2(320, 60));

        return button;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}




