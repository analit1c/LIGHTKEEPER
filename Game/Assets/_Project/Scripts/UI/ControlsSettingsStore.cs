using UnityEngine;
using UnityEngine.InputSystem;

public static class ControlsSettingsStore
{
    public const string Forward = "Forward";
    public const string Backward = "Backward";
    public const string Left = "Left";
    public const string Right = "Right";
    public const string Run = "Run";
    public const string Interact = "Interact";
    public const string Inventory = "Inventory";
    public const string UpgradeRange = "UpgradeRange";
    public const string UpgradeIntensity = "UpgradeIntensity";
    public const string SellFish = "SellFish";

    private const string Prefix = "LIGHTKEEPER_CONTROLS_";

    public static readonly string[] Actions =
    {
        Forward, Backward, Left, Right, Run,
        Interact, Inventory, UpgradeRange,
        UpgradeIntensity, SellFish
    };

    public static string GetDisplayName(string action)
    {
        switch (action)
        {
            case Forward: return "MOVE FORWARD";
            case Backward: return "MOVE BACKWARD";
            case Left: return "MOVE LEFT";
            case Right: return "MOVE RIGHT";
            case Run: return "RUN";
            case Interact: return "INTERACT";
            case Inventory: return "INVENTORY";
            case UpgradeRange: return "UPGRADE RANGE";
            case UpgradeIntensity: return "UPGRADE INTENSITY";
            case SellFish: return "SELL ALL FISH";
            default: return action.ToUpperInvariant();
        }
    }

    public static Key GetDefault(string action)
    {
        switch (action)
        {
            case Forward: return Key.W;
            case Backward: return Key.S;
            case Left: return Key.A;
            case Right: return Key.D;
            case Run: return Key.LeftShift;
            case Interact: return Key.E;
            case Inventory: return Key.I;
            case UpgradeRange: return Key.Digit1;
            case UpgradeIntensity: return Key.Digit2;
            case SellFish: return Key.Digit3;
            default: return Key.None;
        }
    }

    public static Key GetKey(string action)
    {
        Key defaultKey = GetDefault(action);
        if (defaultKey == Key.None)
            return Key.None;

        string key = Prefix + action;

        if (!PlayerPrefs.HasKey(key))
            return defaultKey;

        Key saved = (Key)PlayerPrefs.GetInt(key);

        if (!System.Enum.IsDefined(typeof(Key), saved) ||
            saved == Key.None || saved == Key.Escape)
            return defaultKey;

        return saved;
    }

    public static bool SetKey(string action, Key key)
    {
        if (GetDefault(action) == Key.None ||
            key == Key.None || key == Key.Escape ||
            !System.Enum.IsDefined(typeof(Key), key))
            return false;

        foreach (string other in Actions)
        {
            if (other == action)
                continue;

            if (GetKey(other) == key)
                return false;
        }

        PlayerPrefs.SetInt(Prefix + action, (int)key);
        PlayerPrefs.Save();
        return true;
    }

    public static void RestoreDefaults()
    {
        foreach (string action in Actions)
            PlayerPrefs.DeleteKey(Prefix + action);

        PlayerPrefs.Save();
    }
}
