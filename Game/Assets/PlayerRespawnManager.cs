using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerSurvival))]
[RequireComponent(typeof(CharacterController))]
public class PlayerRespawnManager : MonoBehaviour
{
    [Header("Respawn")]
    [SerializeField, Min(0f)] private float respawnDelay = 3f;
    [SerializeField] private float respawnHeightOffset = 0.1f;

    private PlayerSurvival survival;
    private CharacterController characterController;
    private PlayerController playerController;
    private PlayerWaterSafety waterSafety;

    private Vector3 checkpointPosition;
    private Quaternion checkpointRotation;

    private Canvas deathCanvas;
    private Text countdownText;

    private bool deathInProgress;

    private void Awake()
    {
        survival = GetComponent<PlayerSurvival>();
        characterController = GetComponent<CharacterController>();
        playerController = GetComponent<PlayerController>();
        waterSafety = GetComponent<PlayerWaterSafety>();

        checkpointPosition = transform.position;
        checkpointRotation = transform.rotation;

        BuildDeathScreen();

        deathCanvas.gameObject.SetActive(false);
    }

    public void SetCheckpoint(Transform checkpoint)
    {
        if (checkpoint == null)
            return;

        SetCheckpoint(checkpoint.position, checkpoint.rotation);
    }

    public void SetCheckpoint(Vector3 position, Quaternion rotation)
    {
        checkpointPosition = position;
        checkpointRotation = rotation;

        if (waterSafety != null)
            waterSafety.SetSafePosition(position);

        Debug.Log("LIGHTKEEPER: New respawn checkpoint activated.");
    }

    public void BeginDeath()
    {
        if (deathInProgress)
            return;

        deathInProgress = true;

        if (playerController == null)
            playerController = GetComponent<PlayerController>();

        if (playerController != null)
            playerController.ResetAfterRespawn();

        deathCanvas.gameObject.SetActive(true);

        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        float elapsed = 0f;

        while (elapsed < respawnDelay)
        {
            float remaining = Mathf.Max(0f, respawnDelay - elapsed);

            if (countdownText != null)
            {
                countdownText.text =
                    "Returning in " + Mathf.CeilToInt(remaining) + "...";
            }

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        Respawn();
    }

    private void Respawn()
    {
        Vector3 destination = checkpointPosition;
        destination.y += respawnHeightOffset;

        if (characterController != null)
            characterController.enabled = false;

        transform.SetPositionAndRotation(destination, checkpointRotation);

        if (characterController != null)
            characterController.enabled = true;

        if (playerController == null)
            playerController = GetComponent<PlayerController>();

        if (playerController != null)
            playerController.ResetAfterRespawn();

        if (waterSafety == null)
            waterSafety = GetComponent<PlayerWaterSafety>();

        if (waterSafety != null)
            waterSafety.SetSafePosition(destination);

        survival.Revive();

        deathCanvas.gameObject.SetActive(false);
        deathInProgress = false;

        Debug.Log("LIGHTKEEPER: Respawn complete.");
    }

    private void BuildDeathScreen()
    {
        GameObject canvasObject = new GameObject(
            "LIGHTKEEPER Death Screen",
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        deathCanvas = canvasObject.GetComponent<Canvas>();
        deathCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        deathCanvas.sortingOrder = 200;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        GameObject panel = new GameObject(
            "Death Background",
            typeof(RectTransform),
            typeof(Image)
        );

        panel.transform.SetParent(canvasObject.transform, false);

        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Image background = panel.GetComponent<Image>();
        background.color = new Color(0.025f, 0.035f, 0.045f, 0.88f);

        Text title = CreateDeathText(
            panel.transform,
            "YOU DIED",
            72,
            new Vector2(0.1f, 0.52f),
            new Vector2(0.9f, 0.72f)
        );

        title.fontStyle = FontStyle.Bold;

        countdownText = CreateDeathText(
            panel.transform,
            "Returning in 3...",
            34,
            new Vector2(0.1f, 0.36f),
            new Vector2(0.9f, 0.49f)
        );
    }

    private Text CreateDeathText(
        Transform parent,
        string content,
        int fontSize,
        Vector2 anchorMin,
        Vector2 anchorMax)
    {
        GameObject textObject = new GameObject(
            "Death Text",
            typeof(RectTransform),
            typeof(Text)
        );

        textObject.transform.SetParent(parent, false);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Text text = textObject.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.text = content;

        return text;
    }
}
