using UnityEngine;

[RequireComponent(typeof(Camera))]
public class FollowCamera : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.1f, 0f);

    [Header("Camera framing")]
    [SerializeField] private Vector3 followOffset = new Vector3(0f, 9f, -10f);
    [SerializeField] private float orthographicSize = 8f;
    [SerializeField] private float positionSmoothTime = 0.18f;
    [SerializeField] private float lookSmoothSpeed = 8f;

    private Camera controlledCamera;
    private Vector3 smoothVelocity;

    private void Awake()
    {
        controlledCamera = GetComponent<Camera>();
        controlledCamera.orthographic = true;
        controlledCamera.orthographicSize = orthographicSize;
    }

    private void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.Find("Player - Low Poly Fisher");
            if (player != null)
                target = player.transform;
        }

        if (target != null)
        {
            transform.position = target.position + followOffset;
            transform.LookAt(target.position + targetOffset);
        }
        else
        {
            Debug.LogWarning("LIGHTKEEPER FollowCamera: Player target was not found.");
        }
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 desiredPosition = target.position + followOffset;
        transform.position = Vector3.SmoothDamp(
            transform.position, desiredPosition, ref smoothVelocity, positionSmoothTime);

        Quaternion desiredRotation = Quaternion.LookRotation(
            target.position + targetOffset - transform.position, Vector3.up);

        transform.rotation = Quaternion.Slerp(
            transform.rotation, desiredRotation, lookSmoothSpeed * Time.deltaTime);
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}
