using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

public class LightkeeperUI : MonoBehaviour
{
    private Canvas canvas;
    private GameObject inventoryPanel;
    private GameObject shopPanel;
    private Text inventoryText;
    private Text shopText;
    private PauseMenuController pauseMenu;

    private FishingInventory fish;
    private GameInventory inventory;
    private LighthouseUpgradeController upgrades;

    private bool inventoryOpen;
    private bool shopOpen;
    private string statusMessage = "";

    private void Awake()
    {
        fish = GetComponent<FishingInventory>();
        inventory = GetComponent<GameInventory>();

        if (fish == null)
            fish = GetComponentInChildren<FishingInventory>();

        if (inventory == null)
            inventory = GetComponentInChildren<GameInventory>();

        BuildUI();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (shopOpen)
            {
                CloseShop();
                return;
            }

            if (inventoryOpen)
            {
                inventoryOpen = false;
                inventoryPanel.SetActive(false);
                return;
            }

            if (pauseMenu != null)
                pauseMenu.TogglePause();

            return;
        }

        if (pauseMenu != null && pauseMenu.IsPaused)
            return;

        if (keyboard[ControlsSettingsStore.GetKey(ControlsSettingsStore.Inventory)].wasPressedThisFrame && !shopOpen)
        {
            inventoryOpen = !inventoryOpen;
            inventoryPanel.SetActive(inventoryOpen);
            RefreshInventory();
        }

        if (shopOpen)
        {
            if (keyboard[ControlsSettingsStore.GetKey(ControlsSettingsStore.UpgradeRange)].wasPressedThisFrame)
                BuyUpgrade(LighthouseUpgradeType.Range);

            if (keyboard[ControlsSettingsStore.GetKey(ControlsSettingsStore.UpgradeIntensity)].wasPressedThisFrame)
                BuyUpgrade(LighthouseUpgradeType.Intensity);

            if (keyboard[ControlsSettingsStore.GetKey(ControlsSettingsStore.SellFish)].wasPressedThisFrame)
                SellFish();

            RefreshShop();
        }

        if (inventoryOpen)
            RefreshInventory();
    }

    public void OpenShop()
    {
        upgrades = FindFirstObjectByType<LighthouseUpgradeController>();

        if (upgrades == null)
        {
            Debug.LogWarning("Lighthouse upgrade controller not found.");
            return;
        }

        shopOpen = true;
        inventoryOpen = false;

        inventoryPanel.SetActive(false);
        shopPanel.SetActive(true);

        RefreshShop();
    }

    private void CloseShop()
    {
        shopOpen = false;
        shopPanel.SetActive(false);
    }

    private void BuyUpgrade(LighthouseUpgradeType type)
    {
        if (upgrades == null || inventory == null) return;

        upgrades.TryUpgrade(type, inventory, out statusMessage);
        RefreshShop();
    }

    private void SellFish()
    {
        if (fish == null || inventory == null) return;

        int value = fish.SellAll();

        if (value > 0)
        {
            inventory.AddCoins(value);
            if (GameAudioManager.Instance != null)
                GameAudioManager.Instance.PlayFishSold();

            statusMessage = "Sold fish for " + value + " coins!";
        }
        else
        {
            statusMessage = "No fish to sell.";
        }

        RefreshShop();
    }


    private void EnsureUIEventSystem()
    {
        EventSystem eventSystem = EventSystem.current;

        if (eventSystem == null)
        {
            GameObject eventObject = new GameObject(
                "LIGHTKEEPER EventSystem",
                typeof(EventSystem),
                typeof(InputSystemUIInputModule));

            eventSystem = eventObject.GetComponent<EventSystem>();

            InputSystemUIInputModule inputModule =
                eventObject.GetComponent<InputSystemUIInputModule>();

            inputModule.AssignDefaultActions();
        }

        InputSystemUIInputModule uiModule =
            eventSystem.GetComponent<InputSystemUIInputModule>();

        if (uiModule == null)
        {
            uiModule = eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
            uiModule.AssignDefaultActions();
        }

        BaseInputModule[] modules =
            eventSystem.GetComponents<BaseInputModule>();

        foreach (BaseInputModule module in modules)
        {
            if (module != uiModule)
                module.enabled = false;
        }
    }
    private void BuildUI()
    {
        EnsureUIEventSystem();
        BuildUI_INTERNAL();
    }

    private void BuildUI_INTERNAL()
    {
        GameObject canvasObject = new GameObject(
            "Lightkeeper Gameplay Canvas",
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));

        canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        inventoryPanel = CreatePanel("Inventory Panel");
        shopPanel = CreatePanel("Lighthouse Shop Panel");

        inventoryText = CreateText(inventoryPanel.transform, 30);
        shopText = CreateText(shopPanel.transform, 27);

        inventoryPanel.SetActive(false);
        shopPanel.SetActive(false);

        pauseMenu = canvasObject.AddComponent<PauseMenuController>();
        pauseMenu.Initialize(canvas);
    }

    private GameObject CreatePanel(string name)
    {
        GameObject panel = new GameObject(
            name, typeof(RectTransform), typeof(Image));

        panel.transform.SetParent(canvas.transform, false);

        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(650, 540);
        rect.anchoredPosition = Vector2.zero;

        panel.GetComponent<Image>().color =
            new Color(0.055f, 0.075f, 0.09f, 0.94f);

        return panel;
    }

    private Text CreateText(Transform parent, int fontSize)
    {
        GameObject textObject = new GameObject(
            "Content",
            typeof(RectTransform),
            typeof(Text));

        textObject.transform.SetParent(parent, false);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(30, 25);
        rect.offsetMax = new Vector2(-30, -25);

        Text text = textObject.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = TextAnchor.UpperLeft;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        return text;
    }

    private void RefreshInventory()
    {
        if (inventoryText == null) return;

        StringBuilder sb = new StringBuilder();

        sb.AppendLine("INVENTORY");
        sb.AppendLine("");
        sb.AppendLine("FISH");

        if (fish != null)
        {
            foreach (FishType type in System.Enum.GetValues(typeof(FishType)))
            {
                int count = fish.GetCount(type);

                if (count > 0)
                    sb.AppendLine(FishingInventory.GetFishName(type) + "  x" + count);
            }

            if (fish.TotalFish == 0)
                sb.AppendLine("No fish yet.");
        }

        sb.AppendLine("");
        sb.AppendLine("RESOURCES");

        if (inventory != null)
        {
            sb.AppendLine("Wood: " + inventory.Wood);
            sb.AppendLine("Stone: " + inventory.Stone);
            sb.AppendLine("Fiber: " + inventory.Fiber);
            sb.AppendLine("Coins: " + inventory.Coins);
        }

        sb.AppendLine("");
        sb.AppendLine("Press I to close.");

        inventoryText.text = sb.ToString();
    }

    private void RefreshShop()
    {
        if (shopText == null || upgrades == null || inventory == null)
            return;

        StringBuilder sb = new StringBuilder();

        sb.AppendLine("LIGHTHOUSE WORKSHOP");
        sb.AppendLine("");
        sb.AppendLine("Coins: " + inventory.Coins);
        sb.AppendLine("Wood: " + inventory.Wood);
        sb.AppendLine("");
        sb.AppendLine("1. BEACON RANGE");
        sb.AppendLine("Level: " + upgrades.RangeLevel + "/5");
        sb.AppendLine("Cost: " +
            upgrades.GetCoinCost(LighthouseUpgradeType.Range) +
            " coins + " +
            upgrades.GetWoodCost(LighthouseUpgradeType.Range) +
            " wood");
        sb.AppendLine("");
        sb.AppendLine("2. BEACON INTENSITY");
        sb.AppendLine("Level: " + upgrades.IntensityLevel + "/5");
        sb.AppendLine("Cost: " +
            upgrades.GetCoinCost(LighthouseUpgradeType.Intensity) +
            " coins + " +
            upgrades.GetWoodCost(LighthouseUpgradeType.Intensity) +
            " wood");
        sb.AppendLine("");
        sb.AppendLine("3. SELL ALL FISH");
        sb.AppendLine("Fish value: " +
            (fish != null ? fish.GetTotalSellValue() : 0) +
            " coins");
        sb.AppendLine("");
        sb.AppendLine(statusMessage);
        sb.AppendLine("");
        sb.AppendLine("1 / 2 / 3 — Select");
        sb.AppendLine("ESC — Close");

        shopText.text = sb.ToString();
    }
}

