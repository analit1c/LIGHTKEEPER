using UnityEngine;

public class PlayerSurvival : MonoBehaviour
{
    [Header("Starting values")]
    [SerializeField, Min(1f)] private float maxHealth = 100f;
    [SerializeField, Min(1f)] private float maxHunger = 100f;
    [SerializeField, Min(1f)] private float maxStamina = 100f;

    [Header("Survival balance")]
    [SerializeField] private float hungerDrainPerMinute = 1.5f;
    [SerializeField] private float runningHungerExtraPerMinute = 6f;
    [SerializeField] private float staminaDrainPerSecond = 18f;
    [SerializeField] private float staminaRecoveryPerSecond = 7f;
    [SerializeField] private float starvationDamagePerSecond = 1.5f;

    public float CurrentHealth { get; private set; }
    public float CurrentHunger { get; private set; }
    public float CurrentStamina { get; private set; }

    public float HealthNormalized => maxHealth <= 0f ? 0f : CurrentHealth / maxHealth;
    public float HungerNormalized => maxHunger <= 0f ? 0f : CurrentHunger / maxHunger;
    public float StaminaNormalized => maxStamina <= 0f ? 0f : CurrentStamina / maxStamina;

    public bool IsDead { get; private set; }

    private bool isMoving;
    private bool isRunning;
    private bool isSprintRequested;

    private void Awake()
    {
        CurrentHealth = maxHealth;
        CurrentHunger = maxHunger;
        CurrentStamina = maxStamina;

        if (GetComponent<PlayerRespawnManager>() == null)
            gameObject.AddComponent<PlayerRespawnManager>();
    }

    private void Update()
    {
        if (IsDead)
            return;

        float delta = Time.deltaTime;
        float hungerDrain = hungerDrainPerMinute / 60f;

        if (isSprintRequested && isMoving)
            hungerDrain += runningHungerExtraPerMinute / 60f;

        CurrentHunger = Mathf.Max(0f, CurrentHunger - hungerDrain * delta);

        if (isRunning && isMoving && CurrentStamina > 0f)
        {
            CurrentStamina = Mathf.Max(
                0f,
                CurrentStamina - staminaDrainPerSecond * delta
            );
        }
        else
        {
            CurrentStamina = Mathf.Min(
                maxStamina,
                CurrentStamina + staminaRecoveryPerSecond * delta
            );
        }

        if (CurrentHunger <= 0f)
        {
            CurrentHealth = Mathf.Max(
                0f,
                CurrentHealth - starvationDamagePerSecond * delta
            );

            if (CurrentHealth <= 0f)
                Die();
        }
    }

    public void SetMovementState(bool moving, bool running, bool sprintRequested)
    {
        if (IsDead)
        {
            isMoving = false;
            isRunning = false;
            isSprintRequested = false;
            return;
        }

        isMoving = moving;
        isRunning = running && CurrentStamina > 0f;
        isSprintRequested = sprintRequested;
    }

    public void TakeDamage(float amount)
    {
        if (IsDead || amount <= 0f)
            return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);

        if (CurrentHealth <= 0f)
            Die();
        else if (GameAudioManager.Instance != null)
            GameAudioManager.Instance.PlayPlayerHurt();
    }

    public void RestoreHealth(float amount)
    {
        if (!IsDead)
            CurrentHealth = Mathf.Clamp(CurrentHealth + amount, 0f, maxHealth);
    }

    public void RestoreHunger(float amount)
    {
        if (!IsDead)
            CurrentHunger = Mathf.Clamp(CurrentHunger + amount, 0f, maxHunger);
    }

    public void RestoreStamina(float amount)
    {
        if (!IsDead)
            CurrentStamina = Mathf.Clamp(CurrentStamina + amount, 0f, maxStamina);
    }

    public void Revive()
    {
        CurrentHealth = maxHealth;
        CurrentHunger = maxHunger;
        CurrentStamina = maxStamina;

        IsDead = false;

        isMoving = false;
        isRunning = false;
        isSprintRequested = false;

        Debug.Log("LIGHTKEEPER: Player revived. Survival stats restored.");
    }

    private void Die()
    {
        if (IsDead)
            return;

        IsDead = true;

        isMoving = false;
        isRunning = false;
        isSprintRequested = false;

        if (GameAudioManager.Instance != null)
            GameAudioManager.Instance.PlayPlayerDeath();

        Debug.Log("LIGHTKEEPER: Player died.");

        PlayerRespawnManager respawn = GetComponent<PlayerRespawnManager>();

        if (respawn == null)
            respawn = gameObject.AddComponent<PlayerRespawnManager>();

        respawn.BeginDeath();
    }
}

