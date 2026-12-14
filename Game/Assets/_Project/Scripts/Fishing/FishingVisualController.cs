using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class FishingVisualController : MonoBehaviour
{
    [Header("Fishing visuals")]
    [SerializeField] private float castDistance = 3.2f;
    [SerializeField] private float bobberHeight = 0.05f;

    private Transform rodRoot;
    private Transform bobberRoot;
    private Transform fishRoot;
    private LineRenderer fishingLine;
    private Transform fishingSpot;

    private Vector3 bobberTarget;
    private bool fishingActive;
    private bool biting;
    private Quaternion rodRestRotation;
    private Coroutine animationRoutine;

    private void EnsureVisuals()
    {
        if (rodRoot != null) return;

        GameObject rod = new GameObject("Procedural Fishing Rod");
        rodRoot = rod.transform;
        rodRoot.SetParent(transform, false);
        rodRoot.localPosition = new Vector3(0.34f, 1.05f, 0.18f);
        rodRoot.localRotation = Quaternion.Euler(8f, 0f, 0f);
        rodRestRotation = rodRoot.localRotation;

        Material wood = CreateMaterial(new Color(0.30f, 0.16f, 0.075f));
        Material dark = CreateMaterial(new Color(0.10f, 0.085f, 0.07f));
        Material metal = CreateMaterial(new Color(0.55f, 0.57f, 0.53f));
        Material red = CreateMaterial(new Color(0.85f, 0.12f, 0.08f));
        Material white = CreateMaterial(new Color(0.92f, 0.90f, 0.78f));

        CreateSegment(rodRoot, Vector3.zero,
            new Vector3(0f, 0f, 0.30f), 0.045f, wood);

        CreateSegment(rodRoot, new Vector3(0f, 0f, 0.22f),
            new Vector3(0f, 0.02f, 0.38f), 0.065f, dark);

        GameObject reel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        reel.name = "Fishing Reel";
        reel.transform.SetParent(rodRoot, false);
        reel.transform.localPosition = new Vector3(0f, -0.055f, 0.24f);
        reel.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        reel.transform.localScale = new Vector3(0.105f, 0.035f, 0.105f);
        SetPrimitiveMaterial(reel, metal);

        CreateSegment(rodRoot, new Vector3(0f, 0.015f, 0.30f),
            new Vector3(0.025f, 0.22f, 1.05f), 0.024f, wood);

        CreateSegment(rodRoot, new Vector3(0.025f, 0.22f, 1.05f),
            new Vector3(0.035f, 0.30f, 1.48f), 0.012f, dark);

        CreateSegment(rodRoot, new Vector3(0.035f, 0.30f, 1.48f),
            new Vector3(0.035f, 0.32f, 1.62f), 0.006f, metal);

        GameObject bobber = new GameObject("Fishing Bobber");
        bobberRoot = bobber.transform;

        GameObject bobberTop = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bobberTop.name = "Red Bobber";
        bobberTop.transform.SetParent(bobberRoot, false);
        bobberTop.transform.localPosition = new Vector3(0f, 0.07f, 0f);
        bobberTop.transform.localScale = new Vector3(0.11f, 0.12f, 0.11f);
        SetPrimitiveMaterial(bobberTop, red);

        GameObject bobberBottom = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bobberBottom.name = "White Bobber";
        bobberBottom.transform.SetParent(bobberRoot, false);
        bobberBottom.transform.localPosition = new Vector3(0f, -0.025f, 0f);
        bobberBottom.transform.localScale = new Vector3(0.105f, 0.075f, 0.105f);
        SetPrimitiveMaterial(bobberBottom, white);

        GameObject lineObject = new GameObject("Fishing Line");
        fishingLine = lineObject.AddComponent<LineRenderer>();
        fishingLine.positionCount = 12;
        fishingLine.useWorldSpace = true;
        fishingLine.startWidth = 0.012f;
        fishingLine.endWidth = 0.006f;
        fishingLine.material = new Material(Shader.Find("Sprites/Default"));
        fishingLine.startColor = new Color(0.83f, 0.79f, 0.67f);
        fishingLine.endColor = new Color(0.83f, 0.79f, 0.67f);
        fishingLine.enabled = false;

        rodRoot.gameObject.SetActive(false);
        bobberRoot.gameObject.SetActive(false);
    }

    private Material CreateMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");

        Material material = new Material(shader);
        material.color = color;
        return material;
    }

    private void SetPrimitiveMaterial(GameObject obj, Material material)
    {
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null) renderer.material = material;

        Collider collider = obj.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
    }

    private void CreateSegment(
        Transform parent, Vector3 start, Vector3 end,
        float radius, Material material)
    {
        Vector3 direction = end - start;

        GameObject segment = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        segment.transform.SetParent(parent, false);
        segment.transform.localPosition = (start + end) * 0.5f;
        segment.transform.localRotation =
            Quaternion.FromToRotation(Vector3.up, direction.normalized);
        segment.transform.localScale =
            new Vector3(radius, direction.magnitude * 0.5f, radius);

        SetPrimitiveMaterial(segment, material);
    }

    public void BeginFishing(Transform spot)
    {
        EnsureVisuals();

        fishingSpot = spot;
        fishingActive = true;
        biting = false;

        PlayerProceduralMovement movement = GetComponent<PlayerProceduralMovement>();
        if (movement != null) movement.SetFishingPose(1);

        Vector3 direction = transform.forward;
        direction.y = 0f;
        direction.Normalize();

        bobberTarget = transform.position + direction * castDistance;

        if (fishingSpot != null)
            bobberTarget.y = fishingSpot.position.y + bobberHeight;
        else
            bobberTarget.y = transform.position.y - 0.1f;

        rodRoot.gameObject.SetActive(true);
        bobberRoot.gameObject.SetActive(true);
        fishingLine.enabled = true;

        if (animationRoutine != null)
            StopCoroutine(animationRoutine);

        animationRoutine = StartCoroutine(CastRoutine());
    }

    private IEnumerator CastRoutine()
    {
        Vector3 start = rodRoot.TransformPoint(new Vector3(0.035f, 0.32f, 1.62f));

        rodRoot.localRotation = rodRestRotation * Quaternion.Euler(-30f, 0f, -12f);
        bobberRoot.position = start;

        yield return new WaitForSeconds(0.18f);

        float elapsed = 0f;
        const float duration = 0.7f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float smooth = t * t * (3f - 2f * t);

            Vector3 position = Vector3.Lerp(start, bobberTarget, smooth);
            position.y += Mathf.Sin(t * Mathf.PI) * 0.75f;
            bobberRoot.position = position;

            rodRoot.localRotation = Quaternion.Slerp(
                rodRoot.localRotation, rodRestRotation, smooth);

            UpdateFishingLine();
            yield return null;
        }

        bobberRoot.position = bobberTarget;
        rodRoot.localRotation = rodRestRotation;
        PlayerProceduralMovement movement = GetComponent<PlayerProceduralMovement>();
        if (movement != null) movement.SetFishingPose(2);
        animationRoutine = null;
    }

    public void OnBite()
    {
        if (!fishingActive) return;
        biting = true;
        PlayerProceduralMovement movement = GetComponent<PlayerProceduralMovement>();
        if (movement != null) movement.SetFishingPose(3);
    }

    private void Update()
    {
        if (!fishingActive || bobberRoot == null) return;

        float movement = biting
            ? Mathf.Abs(Mathf.Sin(Time.time * 12f)) * 0.18f
            : Mathf.Sin(Time.time * 2.2f) * 0.035f;

        bobberRoot.position = bobberTarget + Vector3.up * movement;
        UpdateFishingLine();
    }

    private void UpdateFishingLine()
    {
        if (fishingLine == null || !fishingLine.enabled ||
            rodRoot == null || bobberRoot == null) return;

        Vector3 start = rodRoot.TransformPoint(
            new Vector3(0.035f, 0.32f, 1.62f));

        Vector3 end = bobberRoot.position;

        for (int i = 0; i < fishingLine.positionCount; i++)
        {
            float t = i / (float)(fishingLine.positionCount - 1);
            Vector3 point = Vector3.Lerp(start, end, t);
            point.y -= Mathf.Sin(t * Mathf.PI) * 0.12f;
            fishingLine.SetPosition(i, point);
        }
    }

    public void EndFishing()
    {
        if (!fishingActive) return;

        PlayerProceduralMovement movement = GetComponent<PlayerProceduralMovement>();
        if (movement != null) movement.SetFishingPose(4);

        if (animationRoutine != null)
            StopCoroutine(animationRoutine);

        animationRoutine = StartCoroutine(RetrieveRoutine());
    }

    private IEnumerator RetrieveRoutine()
    {
        biting = false;

        Vector3 start = bobberRoot.position;
        Vector3 hand = transform.position + transform.forward * 0.35f
            + Vector3.up * 1.1f;

        float elapsed = 0f;
        const float duration = 0.65f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float smooth = t * t * (3f - 2f * t);

            bobberRoot.position = Vector3.Lerp(start, hand, smooth);
            UpdateFishingLine();

            rodRoot.localRotation = Quaternion.Slerp(
                rodRestRotation,
                rodRestRotation * Quaternion.Euler(-35f, 0f, 0f),
                Mathf.Sin(t * Mathf.PI) * 0.65f);

            yield return null;
        }

        ShowCaughtFish(hand);

        fishingActive = false;
        fishingLine.enabled = false;
        bobberRoot.gameObject.SetActive(false);
        rodRoot.gameObject.SetActive(false);
        rodRoot.localRotation = rodRestRotation;
        PlayerProceduralMovement movement = GetComponent<PlayerProceduralMovement>();
        if (movement != null) movement.SetFishingPose(0);

        animationRoutine = null;
    }

    private void ShowCaughtFish(Vector3 position)
    {
        GameObject fish = new GameObject("Caught Fish Visual");
        fish.transform.position = position;

        Material fishMaterial = CreateMaterial(
            new Color(0.78f, 0.53f, 0.24f));

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        body.transform.SetParent(fish.transform, false);
        body.transform.localScale = new Vector3(0.32f, 0.17f, 0.15f);
        SetPrimitiveMaterial(body, fishMaterial);

        GameObject tail = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tail.transform.SetParent(fish.transform, false);
        tail.transform.localPosition = new Vector3(0f, 0f, -0.19f);
        tail.transform.localScale = new Vector3(0.035f, 0.18f, 0.14f);
        SetPrimitiveMaterial(tail, fishMaterial);

        fish.transform.rotation = transform.rotation;
        Destroy(fish, 1.5f);
        Destroy(fishMaterial, 1.6f);
    }
}
