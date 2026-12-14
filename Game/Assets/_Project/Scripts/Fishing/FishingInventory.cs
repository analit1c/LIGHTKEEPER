using UnityEngine;

public class FishingInventory : MonoBehaviour
{
    public const int CommonFishValue = 1;
    public const int RareFishValue = 5;

    public int CommonFish { get; private set; }
    public int RareFish { get; private set; }

    public int TotalFish => CommonFish + RareFish;

    public void AddFish(bool isRare)
    {
        if (isRare)
        {
            RareFish++;
            Debug.Log("LIGHTKEEPER: Caught a rare fish! Total rare fish: " + RareFish);
        }
        else
        {
            CommonFish++;
            Debug.Log("LIGHTKEEPER: Caught a common fish. Total common fish: " + CommonFish);
        }

        Debug.Log("LIGHTKEEPER: Fish inventory: " + TotalFish);
    }
}