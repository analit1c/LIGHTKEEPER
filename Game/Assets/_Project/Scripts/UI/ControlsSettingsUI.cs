using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class ControlsSettingsUI : MonoBehaviour
{
    private GameObject settingsPanel;
    private GameObject overlay;
    private Text statusText;
    private Font uiFont;

    private string listeningAction;
    private Button listeningButton;

    public void Initialize(GameObject parent)
    {
        if (parent == null || overlay != null)
            return;

        settingsPanel = parent;
        uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        BuildControlsButton();
        BuildOverlay();
    }

    private void BuildControlsButton()
    {
        Button button = CreateButton(
            settingsPanel.transform,
            "CONTROLS",
            new Vector2(-130f, 185f),
            new Vector2(180f, 42f),
            Open
        );

        button.name = "ControlsSettingsButton";
    }

    private void BuildOverlay()
    {
        overlay = new GameObject(
            "ControlsSettingsOverlay",
            typeof(RectTransform),
            typeof(Image)
        );

        overlay.transform.SetParent(settingsPanel.transform, false);

        RectTransform panelRect = overlay.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        overlay.GetComponent<Image>().color =
            new Color(0.025f, 0.045f, 0.035f, 0.99f);

        CreateText(
            overlay.transform, "CONTROLS",
            new Vector2(0f, 245f), new Vector2(600f, 55f), 32
        );

        for (int i = 0; i < ControlsSettingsStore.Actions.Length; i++)
        {
            string action = ControlsSettingsStore.Actions[i];
            CreateActionRow(action, 185f - i * 40f);
        }

        statusText = CreateText(
            overlay.transform, "Select REMAP to change a key.",
            new Vector2(0f, -230f), new Vector2(650f, 35f), 15
        );

        CreateButton(
            overlay.transform, "RESTORE DEFAULTS",
            new Vector2(-155f, -285f), new Vector2(250f, 48f),
            RestoreDefaults
        );

        CreateButton(
            overlay.transform, "BACK",
            new Vector2(155f, -285f), new Vector2(250f, 48f),
            Close
        );

        overlay.SetActive(false);
    }

    private void CreateActionRow(string action, float y)
    {
        GameObject row = new GameObject(
            action + "Row", typeof(RectTransform)
        );

        row.transform.SetParent(overlay.transform, false);

        RectTransform rowRect = row.GetComponent<RectTransform>();
        rowRect.anchorMin = new Vector2(0.5f, 0.5f);
        rowRect.anchorMax = new Vector2(0.5f, 0.5f);
        rowRect.anchoredPosition = new Vector2(0f, y);
        rowRect.sizeDelta = new Vector2(650f, 36f);

        Text label = CreateText(
            row.transform,
            ControlsSettingsStore.GetDisplayName(action),
            new Vector2(-135f, 0f),
            new Vector2(330f, 34f),
            15
        );

        label.alignment = TextAnchor.MiddleLeft;

        Button remap = CreateButton(
            row.transform,
            ControlsSettingsStore.GetKey(action).ToString().ToUpperInvariant(),
            new Vector2(205f, 0f),
            new Vector2(150f, 32f),
            null
        );

        remap.name = action + "RemapButton";
        remap.onClick.AddListener(() => StartListening(action, remap));
    }

    private Text CreateText(
        Transform parent,
        string value,
        Vector2 position,
        Vector2 size,
        int fontSize)
    {
        GameObject obj = new GameObject(
            "Text",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Text)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Text text = obj.GetComponent<Text>();
        text.font = uiFont;
        text.text = value;
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;

        return text;
    }

    private Button CreateButton(
        Transform parent,
        string caption,
        Vector2 position,
        Vector2 size,
        UnityEngine.Events.UnityAction action)
    {
        GameObject obj = new GameObject(
            caption + "Button",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Button)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = obj.GetComponent<Image>();
        image.color = new Color(0.10f, 0.19f, 0.13f, 1f);

        Button button = obj.GetComponent<Button>();
        button.targetGraphic = image;

        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.10f, 0.19f, 0.13f, 1f);
        colors.highlightedColor = new Color(0.22f, 0.34f, 0.24f, 1f);
        colors.pressedColor = new Color(0.32f, 0.44f, 0.32f, 1f);
        button.colors = colors;

        if (action != null)
            button.onClick.AddListener(action);

        Text text = CreateText(
            obj.transform, caption, Vector2.zero, size, 15
        );

        RectTransform textRect = text.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        return button;
    }

    private void StartListening(string action, Button button)
    {
        listeningAction = action;
        listeningButton = button;

        listeningButton.GetComponentInChildren<Text>().text = "PRESS KEY...";
        statusText.text = "Press a key. ESC cancels.";
    }

    private void Update()
    {
        if (string.IsNullOrEmpty(listeningAction) ||
            overlay == null || !overlay.activeInHierarchy)
            return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            CancelListening();
            return;
        }

        foreach (KeyControl control in keyboard.allKeys)
        {
            if (!control.wasPressedThisFrame)
                continue;

            Key pressed = control.keyCode;

            if (pressed == Key.None || pressed == Key.Escape)
                continue;

            if (ControlsSettingsStore.SetKey(listeningAction, pressed))
            {
                listeningButton.GetComponentInChildren<Text>().text =
                    pressed.ToString().ToUpperInvariant();

                statusText.text = "KEY SAVED";
                listeningAction = null;
                listeningButton = null;
                return;
            }

            statusText.text = "THIS KEY IS ALREADY IN USE";
        }
    }

    private void CancelListening()
    {
        if (listeningButton != null && !string.IsNullOrEmpty(listeningAction))
        {
            listeningButton.GetComponentInChildren<Text>().text =
                ControlsSettingsStore.GetKey(listeningAction)
                    .ToString().ToUpperInvariant();
        }

        listeningAction = null;
        listeningButton = null;
        statusText.text = "REBIND CANCELLED";
    }

    private void RestoreDefaults()
    {
        listeningAction = null;
        listeningButton = null;

        ControlsSettingsStore.RestoreDefaults();

        foreach (string action in ControlsSettingsStore.Actions)
        {
            Transform row = overlay.transform.Find(action + "Row");
            if (row == null)
                continue;

            Transform buttonTransform = row.Find(action + "RemapButton");
            if (buttonTransform == null)
                continue;

            Text text = buttonTransform.GetComponentInChildren<Text>();
            if (text != null)
                text.text = ControlsSettingsStore.GetKey(action)
                    .ToString().ToUpperInvariant();
        }

        statusText.text = "DEFAULT KEYS RESTORED";
    }

    private void Open()
    {
        if (overlay == null)
            return;

        listeningAction = null;
        listeningButton = null;
        overlay.SetActive(true);
        overlay.transform.SetAsLastSibling();
    }

    private void Close()
    {
        listeningAction = null;
        listeningButton = null;

        if (overlay != null)
            overlay.SetActive(false);
    }
}
