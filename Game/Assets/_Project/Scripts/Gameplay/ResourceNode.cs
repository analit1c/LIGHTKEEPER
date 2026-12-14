using System.Collections;
using UnityEngine;

public class ResourceNode : MonoBehaviour, IInteractable
{
    [Header("Resource")]
    [SerializeField] private string resourceName = "wood";
    [SerializeField, Min(1)] private int amount = 2;
    [SerializeField, Min(1)] private int hitsRequired = 1;

    [Header("Respawn")]
    [SerializeField] private float respawnSeconds = 30f;

    private int hits;
    private bool depleted;
    private Renderer[] renderers;
    private Collider[] colliders;

    public string InteractionPrompt =>
        depleted ? "" : "Collect " + resourceName + " (E)";

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        colliders = GetComponents<Collider>();
    }

    public void Interact(GameObject interactor)
    {
        if (depleted) return;

        GameInventory inventory = interactor.GetComponent<GameInventory>();

        if (inventory == null)
            inventory = interactor.GetComponentInChildren<GameInventory>();

        if (inventory == null)
        {
            Debug.LogWarning("Player has no GameInventory.");
            return;
        }

        hits++;

        if (hits < hitsRequired)
        {
            Debug.Log("Resource gathering: " + hits + "/" + hitsRequired);
            return;
        }

        inventory.AddResource(resourceName, amount);
        depleted = true;

        foreach (Renderer r in renderers)
            r.enabled = false;

        foreach (Collider c in colliders)
            c.enabled = false;

        Debug.Log("Collected " + amount + " " + resourceName);

        if (respawnSeconds > 0)
            StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(respawnSeconds);

        hits = 0;
        depleted = false;

        foreach (Renderer r in renderers)
            r.enabled = true;

        foreach (Collider c in colliders)
            c.enabled = true;
    }
}
