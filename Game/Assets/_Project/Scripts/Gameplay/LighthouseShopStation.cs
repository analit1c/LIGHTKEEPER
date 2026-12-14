using UnityEngine;

public class LighthouseShopStation : MonoBehaviour, IInteractable
{
    public string InteractionPrompt => "Open Lighthouse Workshop (E)";

    public void Interact(GameObject interactor)
    {
        LightkeeperUI ui = interactor.GetComponent<LightkeeperUI>();

        if (ui == null)
            ui = FindFirstObjectByType<LightkeeperUI>();

        if (ui != null)
            ui.OpenShop();
        else
            Debug.LogWarning("LightkeeperUI not found.");
    }
}
