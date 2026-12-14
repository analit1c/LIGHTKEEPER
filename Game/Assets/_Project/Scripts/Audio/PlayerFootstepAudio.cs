using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerFootstepAudio : MonoBehaviour
{
    [Header("Step timing")]
    [SerializeField, Min(0.1f)] private float walkingInterval = 0.48f;
    [SerializeField, Min(0.1f)] private float runningInterval = 0.34f;
    [SerializeField, Min(0f)] private float movementThreshold = 0.2f;

    private CharacterController characterController;
    private float stepTimer;
    private bool hasSurface;
    private bool lastSurfaceWasWood;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    private void LateUpdate()
    {
        GameAudioManager audioManager = GameAudioManager.Instance;
        if (audioManager == null || characterController == null)
            return;

        Vector3 rayOrigin = transform.position + Vector3.up * 0.2f;
        bool isWood = false;
        bool hasGround = Physics.Raycast(
            rayOrigin,
            Vector3.down,
            out RaycastHit hit,
            1.6f,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );

        if (hasGround)
        {
            string surfaceName = hit.collider.gameObject.name.ToLowerInvariant();
            isWood = surfaceName.Contains("dock") ||
                     surfaceName.Contains("plank") ||
                     surfaceName.Contains("wood");
        }

        if (hasSurface && (!hasGround || isWood != lastSurfaceWasWood))
        {
            audioManager.StopFootstep();
            stepTimer = 0f;
        }

        hasSurface = hasGround;
        lastSurfaceWasWood = isWood;

        Vector3 horizontalVelocity = characterController.velocity;
        horizontalVelocity.y = 0f;

        if (!characterController.isGrounded ||
            !hasGround ||
            horizontalVelocity.magnitude < movementThreshold)
        {
            audioManager.StopFootstep();
            stepTimer = 0f;
            return;
        }

        bool running = horizontalVelocity.magnitude > 5f;
        float interval = running ? runningInterval : walkingInterval;

        stepTimer += Time.deltaTime;
        if (stepTimer < interval)
            return;

        stepTimer = 0f;
        audioManager.PlayFootstep(isWood);
    }

    private void OnDisable()
    {
        if (GameAudioManager.Instance != null)
            GameAudioManager.Instance.StopFootstep();

        stepTimer = 0f;
        hasSurface = false;
    }
}
