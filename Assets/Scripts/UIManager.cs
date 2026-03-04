using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public enum State
    {
        Main, Managers, Upgrades, LoadGame
    }

    [Header("Top UI")]
    public TextMeshProUGUI CurrentBalanceText;
    public TextMeshProUGUI CompanyNameText;

    [Header("Panels")]
    public GameObject ManagerPanel;
    public GameObject UpgradesListPanel;
    public GameObject LoadGamePanel;   // ? FIX: Added missing panel

    public State CurrentState;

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

    void Start()
    {
        CurrentState = State.Main;
        UpdateUI();
    }

    // =========================
    // Panel State Handlers
    // =========================

    void ShowManagers()
    {
        CurrentState = State.Managers;

        if (ManagerPanel != null)
            ManagerPanel.SetActive(true);

        if (UpgradesListPanel != null)
            UpgradesListPanel.SetActive(false);

        if (LoadGamePanel != null)
            LoadGamePanel.SetActive(false);
    }

    void ShowUpgrades()
    {
        CurrentState = State.Upgrades;

        if (UpgradesListPanel != null)
            UpgradesListPanel.SetActive(true);

        if (ManagerPanel != null)
            ManagerPanel.SetActive(false);

        if (LoadGamePanel != null)
            LoadGamePanel.SetActive(false);
    }

    void ShowMain()
    {
        CurrentState = State.Main;

        if (ManagerPanel != null)
            ManagerPanel.SetActive(false);

        if (UpgradesListPanel != null)
            UpgradesListPanel.SetActive(false);

        if (LoadGamePanel != null)
            LoadGamePanel.SetActive(false);
    }

    // =========================
    // Button Callbacks (Unity UI)
    // =========================

    public void OnClickManager()
    {
        if (CurrentState == State.Main)
            ShowManagers();
        else
            ShowMain();
    }

    public void OnClickUpgrades()
    {
        if (CurrentState == State.Main)
            ShowUpgrades();
        else
            ShowMain();
    }

    // =========================
    // UI Updates
    // =========================

    public void UpdateUI()
    {
        if (GameManager.instance == null)
            return;

        if (CurrentBalanceText != null)
            CurrentBalanceText.text =
                GameManager.instance.GetCurrentBalance().ToString("C2");

        if (CompanyNameText != null)
            CompanyNameText.text =
                GameManager.instance.CompanyName;
    }
}