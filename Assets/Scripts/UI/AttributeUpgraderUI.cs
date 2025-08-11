using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class AttributeUpgraderUI : MyMono
{
    [SerializeField] private AttributeID attributeID;
    [SerializeField] private TextMeshProUGUI attributeName;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private UpgradeIndicatorHolderUI upgradeIndicatorHolder;
    
    private Attributes attributes;

    public UpgradeIndicatorHolderUI UpgradeIndicatorHolder => upgradeIndicatorHolder;
    
    [Inject]
    private void Init(Attributes _attributes)
    {
        attributes = _attributes;
    }
    public void UpdateButtonStatus()
    {
        upgradeButton.interactable = attributeUpgraderWindowUI.AvailableUpgradesAmount > 0 && !upgradeIndicatorHolder.IsFull;
    }

    public void SetUpgradeLevel(int level)
    {
        UpgradableAttribute upgradableAttribute = attributes.GetAttribute(attributeID);
        upgradableAttribute.upgradesAmount = upgradeIndicatorHolder.ActiveUpgradesAmount;
    }

    public void CreateIndicators()
    {
        UpgradableAttribute upgradableAttribute = attributes.GetAttribute(attributeID);
        attributeName.text = attributeID.ToString();
        upgradeIndicatorHolder.CreateIndicators(upgradableAttribute.settings.maxUpgradesAmount);
        upgradeButton.onClick.AddListener(() => upgradeIndicatorHolder.AddPendingUpgrade());
        upgradeButton.onClick.AddListener(() => attributeUpgraderWindowUI.RemoveAvailableUpgradesAmount());
        upgradeButton.onClick.AddListener(() => attributeUpgraderWindowUI.UpdateButtons());
    }
}
