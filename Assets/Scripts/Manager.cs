using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace IdleBusinessTycoon
{
    public class Manager : MonoBehaviour
    {
        [Header("Manager Data")]
        public float ManagerCost;
        public string ManagerName;
        public Store LinkedStore;

        [Header("Optional UI")]
        public TextMeshProUGUI ManagerNameText;
        public TextMeshProUGUI ManagerCostText;
        public Button HireButton;

        void Start()
        {
            UpdateUI();

            if (HireButton != null)
                HireButton.onClick.AddListener(HireManager);
        }

        void UpdateUI()
        {
            if (ManagerNameText != null)
                ManagerNameText.text = ManagerName;

            if (ManagerCostText != null)
                ManagerCostText.text = "$" + ManagerCost.ToString("F0");
        }

        void HireManager()
        {
            if (GameManager.instance == null)
                return;

            if (GameManager.instance.CanAfford(ManagerCost))
            {
                GameManager.instance.SpendMoney(ManagerCost);


                if (HireButton != null)
                    HireButton.interactable = false;
            }
        }
    }
}