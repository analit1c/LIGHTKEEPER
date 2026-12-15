using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject settingsPanel;

    [Header("Scene")]
    [SerializeField] private string gameSceneName = "LIGHTKEEPER_Main";

    private GameObject[] mainMenuElements;

    private void Start()
    {
        Time.timeScale = 1f;

        if (settingsPanel == null)
        {
            Debug.LogError("LIGHTKEEPER: SettingsPanel is not assigned.");
            return;
        }

        Transform menu = settingsPanel.transform.parent;

        mainMenuElements = new GameObject[]
        {
            menu.Find("GameTitle")?.gameObject,
            menu.Find("Subtitle")?.gameObject,
            menu.Find("PlayButton")?.gameObject,
            menu.Find("SettingsButton")?.gameObject,
            menu.Find("QuitButton")?.gameObject
        };

        AudioSettingsUI audioSettings =
            settingsPanel.GetComponent<AudioSettingsUI>();

        if (audioSettings == null)
            audioSettings = settingsPanel.AddComponent<AudioSettingsUI>();

        audioSettings.Initialize(settingsPanel);

        VideoSettingsUI videoSettings = settingsPanel.GetComponent<VideoSettingsUI>();
        if (videoSettings == null)
            videoSettings = settingsPanel.AddComponent<VideoSettingsUI>();
        videoSettings.Initialize(settingsPanel);

        settingsPanel.SetActive(false);
        SetMainMenuVisible(true);
    }


    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame &&
            settingsPanel != null &&
            settingsPanel.activeSelf)
        {
            CloseSettings();
        }
    }
    private void SetMainMenuVisible(bool visible)
    {
        if (mainMenuElements == null) return;

        foreach (GameObject element in mainMenuElements)
        {
            if (element != null)
                element.SetActive(visible);
        }
    }

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenSettings()
    {
        SetMainMenuVisible(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        SetMainMenuVisible(true);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Debug.Log("LIGHTKEEPER: Quit Game");
        Application.Quit();
    }
}


