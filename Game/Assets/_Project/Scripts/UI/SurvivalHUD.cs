using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class SurvivalHUD : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerSurvival survival;

    [Header("Layout")]
    [SerializeField] private Vector2 panelOffset = new Vector2(28f, -28f);
    [SerializeField] private Vector2 panelSize = new Vector2(300f, 154f);

    private Canvas canvas;
    private Image healthFill;
    private Image hungerFill;
    private Image staminaFill;
    private Text healthValue;
    private Text hungerValue;
    private Text staminaValue;

    private static readonly Color PanelColor = new Color(0.055f, 0.075f, 0.085f, 0.88f);
    private static readonly Color TrackColor = new Color(0.17f, 0.19f, 0.19f, 1f);

    private void Awake()
    {
        if (survival == null)
            survival = GetComponent<PlayerSurvival>();

        if (survival == null)
            survival = FindFirstObjectByType<PlayerSurvival>();

        if (survival == null)
        {
            Debug.LogError("LIGHTKEEPER SurvivalHUD: PlayerSurvival was not found.");
            enabled = false;
            return;
        }

        BuildInterface();
    }

    private void Update()
    {
        if (survival == null)
            return;

        UpdateBar(healthFill, healthValue, survival.HealthNormalized, survival.CurrentHealth);
        UpdateBar(hungerFill, hungerValue, survival.HungerNormalized, survival.CurrentHunger);
        UpdateBar(staminaFill, staminaValue, survival.StaminaNormalized, survival.CurrentStamina);
    }

    private void BuildInterface()
    {
        GameObject canvasObject = new GameObject("LIGHTKEEPER Survival HUD");
        canvasObject.transform.SetParent(null);
        canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();

        RectTransform panel = CreateRect("Status Panel", canvas.transform);
        panel.anchorMin = new Vector2(0f, 1f);
        panel.anchorMax = new Vector2(0f, 1f);
        panel.pivot = new Vector2(0f, 1f);
        panel.anchoredPosition = panelOffset;
        panel.sizeDelta = panelSize;

        Image panelImage = panel.gameObject.AddComponent<Image>();
        panelImage.color = PanelColor;

        VerticalLayoutGroup layout = panel.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(18, 18, 14, 14);
        layout.spacing = 9f;
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        AddBar(panel, "HEALTH", new Color(0.82f, 0.24f, 0.22f), out healthFill, out healthValue);
        AddBar(panel, "HUNGER", new Color(0.91f, 0.58f, 0.22f), out hungerFill, out hungerValue);
        AddBar(panel, "STAMINA", new Color(0.57f, 0.72f, 0.42f), out staminaFill, out staminaValue);
    }

    private void AddBar(Transform parent, string label, Color fillColor,
        out Image fillImage, out Text valueText)
    {
        GameObject rowObject = new GameObject(label + " Row");
        rowObject.transform.SetParent(parent, false);
        RectTransform rowRect = rowObject.AddComponent<RectTransform>();
        rowRect.sizeDelta = new Vector2(0f, 34f);

        VerticalLayoutGroup rowLayout = rowObject.AddComponent<VerticalLayoutGroup>();
        rowLayout.spacing = 4f;
        rowLayout.childControlWidth = true;
        rowLayout.childControlHeight = false;
        rowLayout.childForceExpandWidth = true;
        rowLayout.childForceExpandHeight = false;
        rowLayout.padding = new RectOffset(0, 0, 0, 0);

        GameObject header = new GameObject(label + " Header");
        header.transform.SetParent(rowObject.transform, false);
        RectTransform headerRect = header.AddComponent<RectTransform>();
        headerRect.sizeDelta = new Vector2(0f, 15f);

        HorizontalLayoutGroup headerLayout = header.AddComponent<HorizontalLayoutGroup>();
        headerLayout.childControlWidth = true;
        headerLayout.childControlHeight = true;
        headerLayout.childForceExpandWidth = true;
        headerLayout.childForceExpandHeight = true;

        Text labelText = CreateText(label, header.transform, 11, TextAnchor.MiddleLeft);
        labelText.color = new Color(0.82f, 0.85f, 0.82f);
        labelText.fontStyle = FontStyle.Bold;

        valueText = CreateText("100", header.transform, 11, TextAnchor.MiddleRight);
        valueText.color = Color.white;
        valueText.fontStyle = FontStyle.Bold;

        GameObject trackObject = new GameObject(label + " Track");
        trackObject.transform.SetParent(rowObject.transform, false);
        RectTransform trackRect = trackObject.AddComponent<RectTransform>();
        trackRect.sizeDelta = new Vector2(0f, 11f);
        Image trackImage = trackObject.AddComponent<Image>();
        trackImage.color = TrackColor;

        GameObject fillObject = new GameObject(label + " Fill");
        fillObject.transform.SetParent(trackObject.transform, false);
        RectTransform fillRect = fillObject.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        fillImage = fillObject.AddComponent<Image>();
        fillImage.color = fillColor;
        fillImage.type = Image.Type.Simple;
    }

    private Text CreateText(string content, Transform parent, int size, TextAnchor alignment)
    {
        GameObject textObject = new GameObject(content + " Text");
        textObject.transform.SetParent(parent, false);
        Text text = textObject.AddComponent<Text>();
        text.font = Font.CreateDynamicFontFromOSFont("Arial", size);
        text.fontSize = size;
        text.alignment = alignment;
        text.text = content;
        text.raycastTarget = false;
        return text;
    }

    private RectTransform CreateRect(string objectName, Transform parent)
    {
        GameObject item = new GameObject(objectName);
        item.transform.SetParent(parent, false);
        return item.AddComponent<RectTransform>();
    }

    private void UpdateBar(Image fill, Text value, float normalized, float current)
    {
        float amount = Mathf.Clamp01(normalized);

        RectTransform fillRect = fill.rectTransform;
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = new Vector2(amount, 1f);
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        value.text = Mathf.FloorToInt(current).ToString();
    }
}


