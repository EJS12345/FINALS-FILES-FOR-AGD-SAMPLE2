using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIStore : MonoBehaviour
{
    public TextMeshProUGUI StoreCountText;
    public Slider ProgressSlider;
    public TextMeshProUGUI BuyButtonText;
    public Button BuyButton;

    [Header("Manager")]
    public Button ButtonManager;
    public TextMeshProUGUI ManagerButtonText;
    public Button UpgradeButton;

    private Store store;

    void OnEnable()
    {
        GameManager.OnUpdateBalance += UpdateUI;
        LoadGameData.OnLoadDataComplete += UpdateUI;
    }

    void OnDisable()
    {
        GameManager.OnUpdateBalance -= UpdateUI;
        LoadGameData.OnLoadDataComplete -= UpdateUI;
    }

    void Awake()
    {
        store = GetComponent<Store>();

        if (store == null)
            Debug.LogError("Store component not found on this GameObject!");
    }

    void Start()
    {
        UpdateUI();
    }

    void Update()
    {
        if (store == null || GameManager.instance == null)
            return;

        // -----------------------------
        // PROGRESS BAR
        // -----------------------------
        if (ProgressSlider != null)
        {
            float timer = store.GetStoreTimer();

            if (timer > 0)
                ProgressSlider.value =
                    store.GetCurrentTimer() / timer;
            else
                ProgressSlider.value = 0f;
        }

        // -----------------------------
        // BUY BUTTON INTERACTABLE
        // -----------------------------
        if (BuyButton != null)
        {
            float nextCost = store.GetNextStoreCost();

            BuyButton.interactable =
                GameManager.instance.CanAfford(nextCost);
        }

        // -----------------------------
        // MANAGER BUTTON INTERACTABLE
        // -----------------------------
        if (ButtonManager != null)
        {
            if (store.ManagerUnlocked)
            {
                ButtonManager.interactable = false;
            }
            else
            {
                ButtonManager.interactable =
                    GameManager.instance.CanAfford(store.ManagerCost);
            }
        }
    }

    public void UpdateUI()
    {
        if (store == null || GameManager.instance == null)
            return;

        // -----------------------------
        // STORE COUNT
        // -----------------------------
        if (StoreCountText != null)
            StoreCountText.text =
                store.GetStoreCount().ToString();

        // -----------------------------
        // BUY BUTTON TEXT (FIX 0 PRICE BUG)
        // -----------------------------
        if (BuyButtonText != null)
        {
            float nextCost = store.GetNextStoreCost();

            if (nextCost <= 0)
                nextCost = store.BaseStoreCost; // fallback safety

            BuyButtonText.text =
                "Buy " + nextCost.ToString("C2");
        }

        // -----------------------------
        // MANAGER BUTTON TEXT
        // -----------------------------
        if (ManagerButtonText != null)
        {
            if (store.ManagerUnlocked)
                ManagerButtonText.text = "PURCHASED";
            else
                ManagerButtonText.text =
                    "Hire (" + store.ManagerCost.ToString("C2") + ")";
        }

        // Force refresh interactable states
        if (BuyButton != null)
            BuyButton.interactable =
                GameManager.instance.CanAfford(store.GetNextStoreCost());

        if (ButtonManager != null)
            ButtonManager.interactable =
                !store.ManagerUnlocked &&
                GameManager.instance.CanAfford(store.ManagerCost);
    }

    public void UpgradeUnlocked()
    {
        Text ButtonText = UpgradeButton.transform.Find("UnlockUpgradeButtonText").GetComponent<Text>();
        ButtonText.text = "PURCHASED";
    }
    public void BuyStoreOnClick()
    {
        if (store == null) return;

        store.BuyStoreOnClick();
        UpdateUI();
    }

    public void UnlockManagerOnClick()
    {
        if (store == null) return;

        store.UnlockManager();
        UpdateUI();
    }
}