using UnityEngine;
using TMPro;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    float currentBalance = 0;

    public string CompanyName = "Company";

    public TextMeshProUGUI currentBalanceText;

    public static event Action OnUpdateBalance;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        UpdateBalanceDisplay();
        OnUpdateBalance?.Invoke();
    }

    // ===============================
    public void AddToBalance(float amt)
    {
        currentBalance += amt;

        UpdateBalanceDisplay();
        OnUpdateBalance?.Invoke();
    }

    // ===============================
    public void SpendMoney(float amount)
    {
        currentBalance -= amount;

        if (currentBalance < 0)
            currentBalance = 0;

        UpdateBalanceDisplay();
        OnUpdateBalance?.Invoke();
    }

    // ===============================
    public float GetCurrentBalance()
    {
        return currentBalance;
    }

    public bool CanAfford(float amount)
    {
        return currentBalance >= amount;
    }

    // ===============================
    void UpdateBalanceDisplay()
    {
        if (currentBalanceText != null)
            currentBalanceText.text = currentBalance.ToString("C2");
    }
}