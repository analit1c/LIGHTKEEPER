using System.Collections;
using UnityEngine;

public class CampfireRestStation : MonoBehaviour, IInteractable
{
    [Header("Rest recovery")]
    [SerializeField] private float healthRecovery = 20f;
    [SerializeField] private float hungerRecovery = 25f;
    [SerializeField] private float staminaRecovery = 50f;

    [Header("Rest timing")]
    [SerializeField] private float restDuration = 10f;
    [SerializeField] private float cooldown = 600f;
    [SerializeField] private float restRadius = 2.5f;

    private float nextRestTime;
    private Coroutine activeRestRoutine;

    public string InteractionPrompt => "E - Rest by the campfire";

    public void Interact(GameObject interactor)
    {
        if (interactor == null)
            return;

        PlayerSurvival survival = interactor.GetComponent<PlayerSurvival>();

        if (survival == null || survival.IsDead)
            return;

        if (activeRestRoutine != null)
        {
            Debug.Log("LIGHTKEEPER: Rest is already in progress.");
            return;
        }

        if (Time.time < nextRestTime)
        {
            float remaining = nextRestTime - Time.time;
            Debug.Log($"LIGHTKEEPER: Campfire rest available in {Mathf.CeilToInt(remaining / 60f)} minute(s).");
            return;
        }

        if (Vector3.Distance(interactor.transform.position, transform.position) > restRadius)
        {
            Debug.Log("LIGHTKEEPER: Move closer to the campfire.");
            return;
        }

        activeRestRoutine = StartCoroutine(RestRoutine(interactor, survival));
    }

    private IEnumerator RestRoutine(GameObject interactor, PlayerSurvival survival)
    {
        Debug.Log("LIGHTKEEPER: Rest started. Stay by the campfire for 10 seconds.");

        float elapsed = 0f;

        while (elapsed < restDuration)
        {
            if (interactor == null || survival == null || survival.IsDead)
            {
                activeRestRoutine = null;
                yield break;
            }

            float distance = Vector3.Distance(
                interactor.transform.position,
                transform.position
            );

            if (distance > restRadius)
            {
                Debug.Log("LIGHTKEEPER: Rest cancelled because the player walked away.");
                activeRestRoutine = null;
                yield break;
            }

            elapsed += 0.25f;
            yield return new WaitForSeconds(0.25f);
        }

        survival.RestoreHealth(healthRecovery);
        survival.RestoreHunger(hungerRecovery);
        survival.RestoreStamina(staminaRecovery);

        nextRestTime = Time.time + cooldown;

        Debug.Log("LIGHTKEEPER: Rest complete! Health, hunger and stamina restored. Next rest available in 10 minutes.");

        activeRestRoutine = null;
    }

    private void OnDisable()
    {
        if (activeRestRoutine != null)
        {
            StopCoroutine(activeRestRoutine);
            activeRestRoutine = null;
        }
    }
}
