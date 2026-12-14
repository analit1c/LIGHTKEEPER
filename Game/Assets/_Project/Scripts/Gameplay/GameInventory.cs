using UnityEngine;

public class GameInventory : MonoBehaviour
{
    public int Coins { get; private set; }
    public int Wood { get; private set; }
    public int Stone { get; private set; }
    public int Fiber { get; private set; }

    private void Awake()
    {
        Load();
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;
        Coins += amount;
        Save();
    }

    public bool SpendCoins(int amount)
    {
        if (amount < 0 || Coins < amount) return false;
        Coins -= amount;
        Save();
        return true;
    }

    public void AddResource(string resource, int amount)
    {
        if (amount <= 0) return;

        switch (resource.ToLowerInvariant())
        {
            case "wood": Wood += amount; break;
            case "stone": Stone += amount; break;
            case "fiber": Fiber += amount; break;
            default:
                Debug.LogWarning("Unknown resource: " + resource);
                return;
        }

        Save();
    }

    public int GetResource(string resource)
    {
        switch (resource.ToLowerInvariant())
        {
            case "wood": return Wood;
            case "stone": return Stone;
            case "fiber": return Fiber;
            default: return 0;
        }
    }

    public bool SpendResource(string resource, int amount)
    {
        if (amount < 0 || GetResource(resource) < amount)
            return false;

        switch (resource.ToLowerInvariant())
        {
            case "wood": Wood -= amount; break;
            case "stone": Stone -= amount; break;
            case "fiber": Fiber -= amount; break;
            default: return false;
        }

        Save();
        return true;
    }

    private void Save()
    {
        PlayerPrefs.SetInt("LK_Coins", Coins);
        PlayerPrefs.SetInt("LK_Wood", Wood);
        PlayerPrefs.SetInt("LK_Stone", Stone);
        PlayerPrefs.SetInt("LK_Fiber", Fiber);
        PlayerPrefs.Save();
    }

    private void Load()
    {
        Coins = PlayerPrefs.GetInt("LK_Coins", 0);
        Wood = PlayerPrefs.GetInt("LK_Wood", 0);
        Stone = PlayerPrefs.GetInt("LK_Stone", 0);
        Fiber = PlayerPrefs.GetInt("LK_Fiber", 0);
    }
}
