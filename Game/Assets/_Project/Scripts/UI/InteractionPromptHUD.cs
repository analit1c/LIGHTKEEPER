using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class InteractionPromptHUD : MonoBehaviour
{
    [Header("Appearance")]
    [SerializeField] private Vector2 panelSize = new Vector2(520f, 64f);
    [SerializeField] private float bottomOffset = 90f;

    private PlayerInteraction interaction;
    private Canvas canvas;
    private GameObject panel;
    private Text promptText;

    private static readonly Color PanelColor =
        new Color(0.055f, 0.075f, 0.085f, 0.88f);

    private void Awake()
    {
        interaction = GetComponent<PlayerInteraction>();

        if (interaction == null)
        {
            Debug.LogError("LIGHTKEEPER: PlayerInteraction is missing.");
            enabled = false;
            return;
        }

        BuildInterface();
    }

    private void Update()
    {
        IInteractable target = interaction.CurrentTarget;

        bool shouldShow = target != null;
        panel.SetActive(shouldShow);

        if (shouldShow)
            promptText.text = target.InteractionPrompt;
    }

    private void BuildInterface()
    {
        GameObject canvasObject = new GameObject("LIGHTKEEPER Interaction HUD");

        canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 30;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();

        panel = new GameObject("Interaction Prompt");
        panel.transform.SetParent(canvas.transform, false);

        RectTransform panelRect = panel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0f);
        panelRect.anchorMax = new Vector2(0.5f, 0f);
        panelRect.pivot = new Vector2(0.5f, 0f);
        panelRect.anchoredPosition = new Vector2(0f, bottomOffset);
        panelRect.sizeDelta = panelSize;

        Image background = panel.AddComponent<Image>();
        background.color = PanelColor;
        background.raycastTarget = false;

        GameObject textObject = new GameObject("Prompt Text");
        textObject.transform.SetParent(panel.transform, false);

        RectTransform textRect = textObject.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(16f, 8f);
        textRect.offsetMax = new Vector2(-16f, -8f);

        promptText = textObject.AddComponent<Text>();
        promptText.font = Font.CreateDynamicFontFromOSFont("Arial", 20);
        promptText.fontSize = 20;
        promptText.alignment = TextAnchor.MiddleCenter;
        promptText.color = Color.white;
        promptText.fontStyle = FontStyle.Bold;
        promptText.raycastTarget = false;
        promptText.text = "";

        panel.SetActive(false);
    }
}