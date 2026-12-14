using UnityEngine;

public class FishingSpot : MonoBehaviour, IInteractable
{
    private enum FishingState
    {
        Idle,
        WaitingForBite,
        Bite
    }

    [Header("Fishing Settings")]
    [SerializeField, Min(1f)] private float minimumBiteTime = 3f;
    [SerializeField, Min(1f)] private float maximumBiteTime = 7f;
    [SerializeField, Range(0f, 1f)] private float rareFishChance = 0.01f;

    private FishingState state = FishingState.Idle;
    private float biteTime;
    private FishingInventory inventory;
    private FishingVisualController visualController;

    public string InteractionPrompt
    {
        get
        {
            switch (state)
            {
                case FishingState.Idle:
                    return "Press E to cast your fishing rod";
                case FishingState.WaitingForBite:
                    return "Waiting for a bite...";
                case FishingState.Bite:
                    return "A fish is biting! Press E to reel it in!";
                default:
                    return "Fish";
            }
        }
    }

    private void Update()
    {
        if (state != FishingState.WaitingForBite)
            return;

        if (Time.time >= biteTime)
        {
            state = FishingState.Bite;

            if (visualController != null)
                visualController.OnBite();

            if (GameAudioManager.Instance != null)
                GameAudioManager.Instance.PlayFishingBite();

            Debug.Log("LIGHTKEEPER: A fish is biting! Press E to reel it in!");
        }
    }

    public void Interact(GameObject interactor)
    {
        if (state == FishingState.Idle)
        {
            StartFishing(interactor);
            return;
        }

        if (state == FishingState.WaitingForBite)
        {
            Debug.Log("LIGHTKEEPER: Be patient. Wait for the fish to bite.");
            return;
        }

        if (state == FishingState.Bite)
            CatchFish();
    }

    private void StartFishing(GameObject interactor)
    {
        inventory = interactor.GetComponent<FishingInventory>();

        if (inventory == null)
        {
            Debug.LogWarning("LIGHTKEEPER: FishingInventory component is missing from the player.");
            return;
        }

        visualController = interactor.GetComponent<FishingVisualController>();

        if (visualController == null)
            visualController = interactor.AddComponent<FishingVisualController>();

        visualController.BeginFishing(transform);

        float minTime = Mathf.Max(1f, minimumBiteTime);
        float maxTime = Mathf.Max(minTime, maximumBiteTime);

        biteTime = Time.time + Random.Range(minTime, maxTime);
        state = FishingState.WaitingForBite;

        if (GameAudioManager.Instance != null)
            GameAudioManager.Instance.PlayFishingCast();

        Debug.Log("LIGHTKEEPER: Fishing started. Waiting for a bite...");
    }

    private void CatchFish()
    {
        if (inventory == null)
        {
            state = FishingState.Idle;
            return;
        }

        bool isRare = Random.value < rareFishChance;

        if (visualController != null)
            visualController.EndFishing();

        if (GameAudioManager.Instance != null)
            GameAudioManager.Instance.PlayFishingCatch(isRare);

        inventory.AddFish(isRare);

        state = FishingState.Idle;
        inventory = null;
        visualController = null;
    }
}