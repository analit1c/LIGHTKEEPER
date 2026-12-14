using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private float interactionRange = 3f;
    [SerializeField] private LayerMask interactionLayers = ~0;
    [SerializeField] private Key interactionKey = Key.E;

    private IInteractable currentTarget;

    public IInteractable CurrentTarget => currentTarget;

    private void Update()
    {
        FindTarget();

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard[interactionKey].wasPressedThisFrame)
            return;

        if (currentTarget != null)
            currentTarget.Interact(gameObject);
    }

    private void FindTarget()
    {
        currentTarget = null;

        Collider[] hits = Physics.OverlapSphere(
            transform.position + Vector3.up, interactionRange, interactionLayers);

        float closestDistance = float.MaxValue;

        foreach (Collider hit in hits)
        {
            IInteractable candidate = hit.GetComponentInParent<IInteractable>();
            if (candidate == null)
                continue;

            float distance = (hit.ClosestPoint(transform.position) - transform.position).sqrMagnitude;
            if (distance < closestDistance)
            {
                closestDistance = distance;
                currentTarget = candidate;
            }
        }
    }
}
