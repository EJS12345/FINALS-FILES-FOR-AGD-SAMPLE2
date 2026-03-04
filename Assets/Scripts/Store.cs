using UnityEngine;

public class Store : MonoBehaviour
{
    [Header("Store Settings")]
    public float BaseStoreCost = 10f;
    public float BaseStoreProfits = 1f;
    public float StoreTimer = 4f;
    public float StoreMultiplier = 1.15f;
    public bool StoreUnlocked = false;
    public bool ManagerUnblocked;
    public int StoreTimerDivision = 20;

    [Header("Manager")]
    public bool ManagerUnlocked = false;

    [SerializeField] private int storeCount = 1;

    public string StoreName;
    private float nextStoreCost;
    private float currentTimer = 0f;
    private bool isTimerRunning = false;

    public float ManagerCost;

    [Header("Upgrade")]
    public float UpgradeCost;
    public float UpgradeMultiplier = 2f;
    public bool UpgradeUnblocked = false;

    void Awake()
    {
        if (BaseStoreCost <= 0) BaseStoreCost = 10f;
        if (BaseStoreProfits <= 0) BaseStoreProfits = 1f;
        if (StoreMultiplier <= 1f) StoreMultiplier = 1.15f;

        nextStoreCost = BaseStoreCost;
    }

    void Update()
    {
        if (!isTimerRunning) return;

        currentTimer += Time.deltaTime;

        if (currentTimer >= StoreTimer)
        {
            currentTimer = 0f;

            if (GameManager.instance != null)
                GameManager.instance.AddToBalance(BaseStoreProfits * storeCount);

            isTimerRunning = ManagerUnlocked;
        }
    }

    // =====================
    // BUY STORE
    // =====================

    public void BuyStoreOnClick()
    {
        if (GameManager.instance == null) return;

        if (!GameManager.instance.CanAfford(nextStoreCost))
        {
            Debug.Log("Not enough money!");
            return;
        }

        GameManager.instance.SpendMoney(nextStoreCost);

        storeCount++;

        nextStoreCost = BaseStoreCost * Mathf.Pow(StoreMultiplier, storeCount);

        if (StoreTimerDivision > 0 && storeCount % StoreTimerDivision == 0)
            StoreTimer /= 2f;

        Debug.Log(name + " Store Count: " + storeCount);
        Debug.Log(name + " Next Cost: " + nextStoreCost);
    }

    // =====================
    // MANUAL CLICK
    // =====================

    public void StoreOnClick()
    {
        if (!isTimerRunning && storeCount > 0)
            isTimerRunning = true;
    }

    // =====================
    // MANAGER UNLOCK
    // =====================

    public void UnlockManager()
    {
        if (ManagerUnlocked)
            return;

        if (GameManager.instance == null)
            return;

        if (GameManager.instance.CanAfford(ManagerCost))
        {
            GameManager.instance.SpendMoney(ManagerCost);
            ManagerUnlocked = true;
            isTimerRunning = true;
        }
    }

    // =====================
    // UPGRADE UNLOCK
    // =====================

    public void UnlockUpgrade()
    {
        if (UpgradeUnblocked)
            return;

        if (GameManager.instance == null)
            return;

        if (GameManager.instance.CanAfford(UpgradeCost))
        {
            GameManager.instance.SpendMoney(UpgradeCost);

            UpgradeUnblocked = true;

            // Increase profits permanently
            BaseStoreProfits *= UpgradeMultiplier;

            Debug.Log(StoreName + " Upgrade Purchased!");
        }
    }

    // =====================
    // GETTERS
    // =====================

    public float GetCurrentTimer()
    {
        return currentTimer;
    }

    public float GetStoreTimer()
    {
        return StoreTimer > 0 ? StoreTimer : 1f;
    }

    public float GetNextStoreCost()
    {
        return nextStoreCost;
    }

    public int GetStoreCount()
    {
        return storeCount;
    }
}