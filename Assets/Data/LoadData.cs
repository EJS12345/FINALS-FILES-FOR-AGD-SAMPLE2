using UnityEngine;

[System.Serializable]
public class StoreData
{
    public string Name;
    public float BaseStoreCost;
    public float BaseStoreProfit;
    public float StoreTimer;
}

public class GameData : MonoBehaviour
{
    public StoreData[] Stores =
    {
        new StoreData
        {
            Name = "Coffee Shop",
            BaseStoreCost = 1.5f,
            BaseStoreProfit = 0.5f,
            StoreTimer = 5f
        },

        new StoreData
        {
            Name = "Salon Parlor",
            BaseStoreCost = 5f,
            BaseStoreProfit = 2f,
            StoreTimer = 12f
        },

        new StoreData
        {
            Name = "Supermarket",
            BaseStoreCost = 25f,
            BaseStoreProfit = 8f,
            StoreTimer = 18f
        },

        new StoreData
        {
            Name = "3 Star Hotel",
            BaseStoreCost = 150f,
            BaseStoreProfit = 40f,
            StoreTimer = 30f
        },

        new StoreData
        {
            Name = "Car Wash Branch",
            BaseStoreCost = 600f,
            BaseStoreProfit = 120f,
            StoreTimer = 45f
        },

        new StoreData
        {
            Name = "City Bank",
            BaseStoreCost = 2500f,
            BaseStoreProfit = 500f,
            StoreTimer = 60f
        }
    };
}