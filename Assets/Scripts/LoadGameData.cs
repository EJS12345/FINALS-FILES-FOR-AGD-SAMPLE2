using System;
using System.Xml;
using IdleBusinessTycoon;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadGameData : MonoBehaviour
{
    public delegate void LoadDataComplete();
    public static event LoadDataComplete OnLoadDataComplete;

    [Header("Data File")]
    public TextAsset GameData;

    [Header("Prefabs & Panels")]
    public GameObject StorePrefab;
    public Transform StorePanel;

    [Header("Optional UI")]
    public TextMeshProUGUI CompanyNameText;

    [Header("Manager System (Optional)")]
    public GameObject ManagerPanel;
    public GameObject ManagerPrefab;

    private int UpgradeCount = 0;

    void Start()
    {
        if (GameData == null)
        {
            Debug.LogError("GameData XML missing!");
            return;
        }

        LoadGameDataFromXML();
        OnLoadDataComplete?.Invoke();
    }

    void LoadGameDataFromXML()
    {
        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.LoadXml(GameData.text);

        LoadGameManagerData(xmlDoc);
        LoadStores(xmlDoc);
    }

    void LoadGameManagerData(XmlDocument xmlDoc)
    {
        if (GameManager.instance == null)
        {
            Debug.LogError("GameManager instance missing!");
            return;
        }

        string companyName = GetElement(xmlDoc, "CompanyName");
        string startingBalance = GetElement(xmlDoc, "StartingBalance");

        if (!string.IsNullOrEmpty(companyName))
        {
            GameManager.instance.CompanyName = companyName;

            if (CompanyNameText != null)
                CompanyNameText.text = companyName;
        }

        if (float.TryParse(startingBalance, out float balance))
            GameManager.instance.AddToBalance(balance);
    }

    void LoadStores(XmlDocument xmlDoc)
    {
        XmlNodeList storeList = xmlDoc.GetElementsByTagName("store");

        foreach (XmlNode storeNode in storeList)
        {
            CreateStore(storeNode);
        }
    }

    void CreateStore(XmlNode storeNode)
    {
        GameObject newStore = Instantiate(StorePrefab, StorePanel);
        Store storeComponent = newStore.GetComponent<Store>();

        if (storeComponent == null)
        {
            Debug.LogError("Store prefab missing Store component!");
            return;
        }

        foreach (XmlNode node in storeNode.ChildNodes)
        {
            SetStoreValues(storeComponent, newStore, node);
        }

        Debug.Log("Loaded store: " + newStore.name);

        // Load Manager
        XmlNode managerNode = storeNode.SelectSingleNode("Manager");
        if (managerNode != null && ManagerPrefab != null && ManagerPanel != null)
        {
            CreateManager(managerNode, storeComponent);
        }

        // Load Upgrade
        XmlNode upgradeNode = storeNode.SelectSingleNode("Upgrade");
        if (upgradeNode != null)
        {
            CreateUpgrade(upgradeNode, storeComponent);
        }
    }

    void SetStoreValues(Store storeComponent, GameObject storeObject, XmlNode node)
    {
        switch (node.Name)
        {
            case "name":
                storeObject.name = node.InnerText;
                storeComponent.StoreName = node.InnerText;
                break;

            case "BaseStoreCost":
                if (float.TryParse(node.InnerText, out float cost))
                    storeComponent.BaseStoreCost = cost;
                break;

            case "BaseStoreProfit":
                if (float.TryParse(node.InnerText, out float profit))
                    storeComponent.BaseStoreProfits = profit;
                break;

            case "StoreTimer":
                if (float.TryParse(node.InnerText, out float timer))
                    storeComponent.StoreTimer = timer;
                break;
        }
    }

    void CreateManager(XmlNode managerNode, Store storeObj)
    {
        string managerName = "";
        float managerCost = 0f;

        foreach (XmlNode info in managerNode.ChildNodes)
        {
            if (info.Name == "ManagerName")
                managerName = info.InnerText;

            if (info.Name == "ManagerCost")
                float.TryParse(info.InnerText, out managerCost);
        }

        GameObject newManager = Instantiate(ManagerPrefab, ManagerPanel.transform);
        newManager.name = managerName;

        Manager managerComponent = newManager.GetComponent<Manager>();
        if (managerComponent != null)
        {
            managerComponent.ManagerName = managerName;
            managerComponent.ManagerCost = managerCost;
            managerComponent.LinkedStore = storeObj;
        }
    }

    // ? FIXED VERSION
    void CreateUpgrade(XmlNode upgradeNode, Store storeObj)
    {
        float upgradeMultiplier = 1f;
        float upgradeCost = 1f;
        string upgradeName = "";

        foreach (XmlNode upgradeInfo in upgradeNode.ChildNodes)
        {
            if (upgradeInfo.Name == "UpgradeMultiplier")
                float.TryParse(upgradeInfo.InnerText, out upgradeMultiplier);

            if (upgradeInfo.Name == "UpgradeCost")
                float.TryParse(upgradeInfo.InnerText, out upgradeCost);

            if (upgradeInfo.Name == "UpgradeName")
                upgradeName = upgradeInfo.InnerText;
        }

        // Assign directly to Store
        storeObj.UpgradeCost = upgradeCost;
        storeObj.UpgradeMultiplier = upgradeMultiplier;

        Debug.Log("Loaded upgrade: " + upgradeName + " for " + storeObj.StoreName);

        UpgradeCount++;
    }

    string GetElement(XmlDocument doc, string tag)
    {
        XmlNodeList nodes = doc.GetElementsByTagName(tag);
        if (nodes.Count > 0)
            return nodes[0].InnerText;

        return null;
    }
}