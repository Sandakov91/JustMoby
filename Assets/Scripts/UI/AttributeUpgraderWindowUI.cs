using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using Zenject;

public class AttributeUpgraderWindowUI : MyMono
{
    [SerializeField] private TextMeshProUGUI upgradesAmount;

    private List<AttributeUpgraderUI> attributeUpgraders;
    private Attributes attributes;
    public int AvailableUpgradesAmount { get; private set; }
    
    [Inject]
    private void Init(Attributes _attributes)
    {
        attributes = _attributes;
    }
    
    private void Awake()
    {
        attributeUpgraderWindowUI = this;
        attributeUpgraders = GetComponentsInChildren<AttributeUpgraderUI>().ToList();
        attributeUpgraders.ForEach(a => a.CreateIndicators());
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        AvailableUpgradesAmount = attributes.AvailableUpgradesAmount;
        UpdateText();
        UpdateButtons();
    }

    public void RemoveAvailableUpgradesAmount()
    {
        AvailableUpgradesAmount--;
        UpdateText();
    }

    public void ApplyPending()
    {
        attributeUpgraders.ForEach(a =>
        {
            a.UpgradeIndicatorHolder.ApplyPending();
            a.SetUpgradeLevel(AvailableUpgradesAmount);
        });
        
        attributes.AvailableUpgradesAmount = AvailableUpgradesAmount;
        attributes.OnAttirbutesUpdate();
        UpdateText();
    }
    
    public void CancelPending()
    {
        AvailableUpgradesAmount = attributes.AvailableUpgradesAmount;
        attributeUpgraders.ForEach(a => a.UpgradeIndicatorHolder.CancelPending());
        UpdateText();
    }
    public void UpdateButtons() => attributeUpgraders.ForEach(a => a.UpdateButtonStatus());

    private void UpdateText() => upgradesAmount.text = AvailableUpgradesAmount.ToString();
}
