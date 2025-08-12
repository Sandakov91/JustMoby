using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class UpgradeIndicatorHolderUI : MyMono
{
    [SerializeField] private UpgradeIndicatorUI upgradeIndicatorPrefab;
    
    private List<UpgradeIndicatorUI> upgradeIndicators = new List<UpgradeIndicatorUI>();
    private Attributes attributes;
    public int ActiveUpgradesAmount { get; private set; }
    public int PendingUpgradesAmount { get; private set; }

    public bool IsFull => ActiveUpgradesAmount + PendingUpgradesAmount >= upgradeIndicators.Count;
    
    [Inject]
    private void Init(Attributes _attributes)
    {
        attributes = _attributes;
    }
    
    public void CreateIndicators(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            upgradeIndicators.Add(Instantiate(upgradeIndicatorPrefab, transform));
        }

        attributes.OnReset += OnProgressReset;
        UpdateVisual();
    }

    public void SetActiveUpgradesAmount(int amount)
    {
        ActiveUpgradesAmount = amount;
    }

    public void AddPendingUpgrade()
    {
        if (!IsFull)
        {
            PendingUpgradesAmount++;
            UpdateVisual();
        }
    }

    public void ApplyPending()
    {
        ActiveUpgradesAmount += PendingUpgradesAmount;
        PendingUpgradesAmount = 0;
        UpdateVisual();
    }
    
    public void CancelPending()
    {
        for (int i = ActiveUpgradesAmount; i < ActiveUpgradesAmount + PendingUpgradesAmount; i++)
        {
            upgradeIndicators[i].ResetColor();
        }
        
        PendingUpgradesAmount = 0;
    }
    
    private void UpdateVisual()
    {
        for (int i = 0; i < upgradeIndicators.Count; i++)
        {
            upgradeIndicators[i].ResetColor();
        }
        
        for (int i = 0; i < ActiveUpgradesAmount; i++)
        {
            upgradeIndicators[i].SetActiveColor();
        }
        
        for (int i = ActiveUpgradesAmount; i < ActiveUpgradesAmount + PendingUpgradesAmount; i++)
        {
            upgradeIndicators[i].SetPendingColor();
        }
    }

    private void OnProgressReset()
    {
        ActiveUpgradesAmount = 0;
        PendingUpgradesAmount = 0;
        UpdateVisual();
    }
    
}
