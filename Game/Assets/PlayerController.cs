using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerSurvival))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float runSpeed = 6.2f;
    [SerializeField] private float rotationSpeed = 720f;
    [SerializeField] private float gravity = -22f;

    [Header("References")]
    [SerializeField] private Transform cameraTransform;

    private CharacterController characterController;
    private PlayerSurvival survival;
    private float verticalVelocity;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        survival = GetComponent<PlayerSurvival>();

        if (GetComponent<PlayerProceduralMovement>() == null)
            gameObject.AddComponent<PlayerProceduralMovement>();

        characterController.height = 2f;
        characterController.radius = 0.34f;
        characterController.center = new Vector3(0f, 1f, 0f);
        characterController.stepOffset = 0.3f;
        characterController.slopeLimit = 50f;

        Collider[] childColliders = GetComponentsInChildren<Collider>(true);

        foreach (Collider childCollider in childColliders)
        {
            if (childCollider != characterController)
                childCollider.enabled = false;
        }

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        if (survival == null || survival.IsDead)
        {
            if (survival != null)
                survival.SetMovementState(false, false, false);

            return;
        }

        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        Vector2 input = Vector2.zero;

        if (keyboard[ControlsSettingsStore.GetKey(ControlsSettingsStore.Forward)].isPressed || keyboard.upArrowKey.isPressed) input.y += 1f;
        if (keyboard[ControlsSettingsStore.GetKey(ControlsSettingsStore.Backward)].isPressed || keyboard.downArrowKey.isPressed) input.y -= 1f;
        if (keyboard[ControlsSettingsStore.GetKey(ControlsSettingsStore.Right)].isPressed || keyboard.rightArrowKey.isPressed) input.x += 1f;
        if (keyboard[ControlsSettingsStore.GetKey(ControlsSettingsStore.Left)].isPressed || keyboard.leftArrowKey.isPressed) input.x -= 1f;

        input = Vector2.ClampMagnitude(input, 1f);

        Vector3 forward = cameraTransform != null
            ? cameraTransform.forward
            : Vector3.forward;

        Vector3 right = cameraTransform != null
            ? cameraTransform.right
            : Vector3.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection =
            (forward * input.y + right * input.x).normalized;

        bool wantsToRun =
            keyboard[ControlsSettingsStore.GetKey(ControlsSettingsStore.Run)].isPressed ||
            keyboard.rightShiftKey.isPressed;

        bool isMoving = input.sqrMagnitude > 0.01f;

        bool canRun =
            wantsToRun &&
            isMoving &&
            survival.CurrentStamina >= 1f;

        float speed = canRun ? runSpeed : walkSpeed;

        if (isMoving)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(moveDirection, Vector3.up);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        if (characterController.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = moveDirection * speed;
        velocity.y = verticalVelocity;

        characterController.Move(velocity * Time.deltaTime);

        survival.SetMovementState(isMoving, canRun, wantsToRun);
    }

    public void ResetAfterRespawn()
    {
        verticalVelocity = 0f;

        if (survival != null)
            survival.SetMovementState(false, false, false);
    }
}
