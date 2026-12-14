using UnityEngine;

[DisallowMultipleComponent]
public class GameAudioManager : MonoBehaviour
{
    public static GameAudioManager Instance { get; private set; }

    [Header("Fishing Sounds")]
    [SerializeField] private AudioClip fishingCastClip;
    [SerializeField] private AudioClip fishingBiteClip;
    [SerializeField] private AudioClip fishingCatchClip;
    [SerializeField] private AudioClip rareFishCatchClip;

    [Header("Footstep Sounds")]
    [SerializeField] private AudioClip footstepsGrassClip;
    [SerializeField] private AudioClip footstepsWoodClip;
    [SerializeField] private AudioClip footstepsSandClip;

    [Header("Environment Sounds")]
    [SerializeField] private AudioClip oceanAmbienceClip;
    [SerializeField] private AudioClip windAmbienceClip;
    [SerializeField] private AudioClip campfireLoopClip;

    [Header("UI Sounds")]
    [SerializeField] private AudioClip uiClickClip;
    [SerializeField] private AudioClip uiOpenClip;
    [SerializeField] private AudioClip coinEarnedClip;
    [SerializeField] private AudioClip fishSoldClip;

    [Header("Player Sounds")]
    [SerializeField] private AudioClip playerHurtClip;
    [SerializeField] private AudioClip playerDeathClip;

    [Header("Volume")]
    [SerializeField, Range(0f, 1f)] private float masterVolume = 1f;
    [SerializeField, Range(0f, 1f)] private float effectsVolume = 1f;
    [SerializeField, Range(0f, 1f)] private float ambienceVolume = 0.5f;

    private AudioSource effectsSource;
    private AudioSource oceanSource;
    private AudioSource windSource;

    public float MasterVolume => masterVolume;
    public float EffectsVolume => effectsVolume;
    public float AmbienceVolume => ambienceVolume;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("LIGHTKEEPER: Multiple GameAudioManager instances found.");
            enabled = false;
            return;
        }

        Instance = this;

        effectsSource = CreateSource();
        oceanSource = CreateSource();
        windSource = CreateSource();
    }

    private void Start()
    {
        PlayLoop(oceanSource, oceanAmbienceClip);
        PlayLoop(windSource, windAmbienceClip);
    }

    private AudioSource CreateSource()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
        source.volume = masterVolume;
        return source;
    }

    private void PlayLoop(AudioSource source, AudioClip clip)
    {
        if (source == null || clip == null)
            return;

        source.clip = clip;
        source.loop = true;
        source.volume = masterVolume * ambienceVolume;
        source.Play();
    }

    private void PlayEffect(AudioClip clip)
    {
        if (clip != null && effectsSource != null)
            effectsSource.PlayOneShot(clip, masterVolume * effectsVolume);
    }

    public void PlayFishingCast() => PlayEffect(fishingCastClip);
    public void PlayFishingBite() => PlayEffect(fishingBiteClip);

    public void PlayFishingCatch(bool isRare)
    {
        PlayEffect(isRare ? rareFishCatchClip : fishingCatchClip);
    }

    public void PlayFootstepsGrass() => PlayEffect(footstepsGrassClip);
    public void PlayFootstepsWood() => PlayEffect(footstepsWoodClip);
    public void PlayFootstepsSand() => PlayEffect(footstepsSandClip);

    public void PlayUIClick() => PlayEffect(uiClickClip);
    public void PlayUIOpen() => PlayEffect(uiOpenClip);
    public void PlayCoinEarned() => PlayEffect(coinEarnedClip);
    public void PlayFishSold() => PlayEffect(fishSoldClip);

    public void PlayPlayerHurt() => PlayEffect(playerHurtClip);
    public void PlayPlayerDeath() => PlayEffect(playerDeathClip);

    public void PlayCampfireLoop(AudioSource target)
    {
        PlayLoop(target, campfireLoopClip);
    }

    public void StopLoop(AudioSource target)
    {
        if (target != null)
            target.Stop();
    }

    public void SetMasterVolume(float value)
    {
        masterVolume = Mathf.Clamp01(value);
        UpdateVolumes();
    }

    public void SetEffectsVolume(float value)
    {
        effectsVolume = Mathf.Clamp01(value);
    }

    public void SetAmbienceVolume(float value)
    {
        ambienceVolume = Mathf.Clamp01(value);

        if (oceanSource != null)
            oceanSource.volume = masterVolume * ambienceVolume;

        if (windSource != null)
            windSource.volume = masterVolume * ambienceVolume;
    }

    private void UpdateVolumes()
    {
        if (effectsSource != null)
            effectsSource.volume = masterVolume;

        SetAmbienceVolume(ambienceVolume);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}