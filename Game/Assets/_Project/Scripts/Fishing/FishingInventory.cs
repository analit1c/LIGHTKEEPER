using System;
using UnityEngine;

public enum FishType
{
    Sardine,
    Mackerel,
    Cod,
    Salmon,
    Tuna,
    GoldenKoi
}

public class FishingInventory : MonoBehaviour
{
    public const int CommonFishValue = 2;
    public const int RareFishValue = 8;

    private readonly int[] counts = new int[6];

    public int CommonFish
    {
        get
        {
            return GetCount(FishType.Sardine) +
                   GetCount(FishType.Mackerel) +
                   GetCount(FishType.Cod) +
                   GetCount(FishType.Salmon);
        }
    }

    public int RareFish
    {
        get
        {
            return GetCount(FishType.Tuna) +
                   GetCount(FishType.GoldenKoi);
        }
    }

    public int TotalFish => CommonFish + RareFish;

    private void Awake()
    {
        Load();
    }

    public void AddFish(bool isRare)
    {
        FishType fish;

        if (isRare)
        {
            fish = UnityEngine.Random.value < 0.65f
                ? FishType.Tuna
                : FishType.GoldenKoi;
        }
        else
        {
            FishType[] common =
            {
                FishType.Sardine,
                FishType.Mackerel,
                FishType.Cod,
                FishType.Salmon
            };

            fish = common[UnityEngine.Random.Range(0, common.Length)];
        }

        AddFish(fish);
    }

    public void AddFish(FishType fish)
    {
        int index = (int)fish;
        if (index < 0 || index >= counts.Length) return;

        counts[index]++;
        Save();

        Debug.Log("LIGHTKEEPER: Caught " + GetFishName(fish));
    }

    public int GetCount(FishType fish)
    {
        return counts[(int)fish];
    }

    public int GetSellValue(FishType fish)
    {
        switch (fish)
        {
            case FishType.Tuna: return 8;
            case FishType.GoldenKoi: return 15;
            default: return 2;
        }
    }

    public int GetTotalSellValue()
    {
        int total = 0;

        for (int i = 0; i < counts.Length; i++)
            total += counts[i] * GetSellValue((FishType)i);

        return total;
    }

    public int SellAll()
    {
        int value = GetTotalSellValue();

        if (value <= 0) return 0;

        Array.Clear(counts, 0, counts.Length);
        Save();

        return value;
    }

    public static string GetFishName(FishType fish)
    {
        switch (fish)
        {
            case FishType.Sardine: return "Sardine";
            case FishType.Mackerel: return "Mackerel";
            case FishType.Cod: return "Cod";
            case FishType.Salmon: return "Salmon";
            case FishType.Tuna: return "Tuna";
            case FishType.GoldenKoi: return "Golden Koi";
            default: return fish.ToString();
        }
    }

    private void Save()
    {
        for (int i = 0; i < counts.Length; i++)
            PlayerPrefs.SetInt("LK_Fish_" + i, counts[i]);

        PlayerPrefs.Save();
    }

    private void Load()
    {
        for (int i = 0; i < counts.Length; i++)
            counts[i] = PlayerPrefs.GetInt("LK_Fish_" + i, 0);
    }
}
