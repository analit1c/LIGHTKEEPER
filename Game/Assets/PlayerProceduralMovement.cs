using UnityEngine;

[DisallowMultipleComponent]
public class PlayerProceduralMovement : MonoBehaviour
{
    [Header("Movement animation")]
    [SerializeField] private float walkCadence = 7.5f;
    [SerializeField] private float runCadence = 11f;
    [SerializeField] private float walkSwing = 27f;
    [SerializeField] private float runSwing = 43f;
    [SerializeField] private float animationSmoothness = 12f;

    private CharacterController characterController;

    private Transform leftArmPivot;
    private Transform rightArmPivot;
    private Transform leftLegPivot;
    private Transform rightLegPivot;

    private Transform torso;
    private Transform head;
    private Transform hair;

    private Vector3 torsoBasePosition;
    private Vector3 headBasePosition;
    private Vector3 hairBasePosition;
    private Quaternion torsoBaseRotation;

    private float phase;
    private float currentSwing;
    private float swingVelocity;
    private float currentBob;
    private float bobVelocity;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();

        torso = FindPart("Torso");
        head = FindPart("Head");
        hair = FindPart("Hair");

        if (torso != null)
        {
            torsoBasePosition = torso.localPosition;
            torsoBaseRotation = torso.localRotation;
        }

        if (head != null)
            headBasePosition = head.localPosition;

        if (hair != null)
            hairBasePosition = hair.localPosition;

        leftLegPivot = CreatePivot(
            "Left Leg Animation Pivot",
            new Vector3(-0.2f, 0.84f, 0f),
            FindPart("Left Leg"),
            FindPart("Left Shoe"));

        rightLegPivot = CreatePivot(
            "Right Leg Animation Pivot",
            new Vector3(0.2f, 0.84f, 0f),
            FindPart("Right Leg"),
            FindPart("Right Shoe"));

        leftArmPivot = CreatePivot(
            "Left Arm Animation Pivot",
            new Vector3(-0.38f, 1.43f, 0f),
            FindPart("Left Arm"));

        rightArmPivot = CreatePivot(
            "Right Arm Animation Pivot",
            new Vector3(0.38f, 1.43f, 0f),
            FindPart("Right Arm"));
    }

    private Transform FindPart(string partName)
    {
        Transform[] allParts = GetComponentsInChildren<Transform>(true);

        foreach (Transform part in allParts)
        {
            if (part != transform && part.name == partName)
                return part;
        }

        Debug.LogWarning("LIGHTKEEPER: Animation part not found: " + partName);
        return null;
    }

    private Transform CreatePivot(
        string pivotName,
        Vector3 localPosition,
        params Transform[] parts)
    {
        GameObject pivotObject = new GameObject(pivotName);
        Transform pivot = pivotObject.transform;

        pivot.SetParent(transform, false);
        pivot.localPosition = localPosition;
        pivot.localRotation = Quaternion.identity;
        pivot.localScale = Vector3.one;

        foreach (Transform part in parts)
        {
            if (part != null)
                part.SetParent(pivot, true);
        }

        return pivot;
    }

    private void LateUpdate()
    {
        if (characterController == null)
            return;

        Vector3 velocity = characterController.velocity;
        velocity.y = 0f;

        float speed = velocity.magnitude;
        bool moving = speed > 0.15f;
        bool running = speed > 5.1f;

        float speedFactor = running
            ? Mathf.Clamp01(speed / 6.2f)
            : Mathf.Clamp01(speed / 4f);

        float targetSwing = 0f;
        float targetBob = 0f;

        if (moving)
        {
            float cadence = running ? runCadence : walkCadence;
            float amplitude = running ? runSwing : walkSwing;

            phase += Time.deltaTime * cadence * Mathf.Max(0.35f, speedFactor);

            targetSwing = Mathf.Sin(phase) * amplitude;
            targetBob = Mathf.Abs(Mathf.Sin(phase * 2f))
                * (running ? 0.075f : 0.035f);
        }
        else
        {
            targetBob = Mathf.Sin(Time.time * 2f) * 0.008f;
        }

        currentSwing = Mathf.SmoothDamp(
            currentSwing,
            targetSwing,
            ref swingVelocity,
            1f / animationSmoothness);

        currentBob = Mathf.SmoothDamp(
            currentBob,
            targetBob,
            ref bobVelocity,
            1f / animationSmoothness);

        ApplyRotation(leftLegPivot, currentSwing);
        ApplyRotation(rightLegPivot, -currentSwing);

        ApplyRotation(leftArmPivot, -currentSwing * 0.85f);
        ApplyRotation(rightArmPivot, currentSwing * 0.85f);

        if (torso != null)
        {
            torso.localPosition = torsoBasePosition
                + Vector3.up * currentBob;

            float lean = running && moving ? 3f : 0f;

            torso.localRotation = torsoBaseRotation
                * Quaternion.Euler(-lean, 0f, 0f);
        }

        if (head != null)
            head.localPosition = headBasePosition
                + Vector3.up * currentBob * 0.65f;

        if (hair != null)
            hair.localPosition = hairBasePosition
                + Vector3.up * currentBob * 0.65f;
    }

    private void ApplyRotation(Transform pivot, float angle)
    {
        if (pivot == null)
            return;

        pivot.localRotation = Quaternion.Euler(angle, 0f, 0f);
    }
}
