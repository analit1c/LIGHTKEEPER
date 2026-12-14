using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerWaterSafety : MonoBehaviour
{
    [Header("Water rescue")]
    [SerializeField] private float fallThreshold = -4f;
    [SerializeField] private float safeGroundHeight = -1f;
    [SerializeField] private float rescueCooldown = 1f;
    [SerializeField] private float returnHeightOffset = 0.15f;
    [SerializeField] private float waterFallDamage = 10f;

    private CharacterController controller;
    private PlayerSurvival survival;
    private Vector3 lastSafePosition;
    private float nextRescueTime;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        survival = GetComponent<PlayerSurvival>();
        lastSafePosition = transform.position;
    }

    private void Update()
    {
        if (controller == null || !controller.enabled)
            return;

        if (survival != null && survival.IsDead)
            return;

        if (transform.position.y < fallThreshold &&
            Time.time >= nextRescueTime)
        {
            RescuePlayer();
            return;
        }

        if (controller.isGrounded && transform.position.y > safeGroundHeight)
            lastSafePosition = transform.position;
    }

    private void RescuePlayer()
    {
        nextRescueTime = Time.time + rescueCooldown;

        Vector3 destination = lastSafePosition;
        destination.y += returnHeightOffset;

        controller.enabled = false;
        transform.position = destination;
        controller.enabled = true;

        if (survival != null)
            survival.TakeDamage(waterFallDamage);

        Debug.Log(
            $"LIGHTKEEPER: Player rescued from water. Water fall damage: {waterFallDamage} HP."
        );
    }

    public void SetSafePosition(Vector3 position)
    {
        if (position.y > safeGroundHeight)
            lastSafePosition = position;
    }
}
