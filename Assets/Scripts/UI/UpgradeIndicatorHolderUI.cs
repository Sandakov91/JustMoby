using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeIndicatorHolderUI : MyMono
{
    [SerializeField] private UpgradeIndicatorUI upgradeIndicatorPrefab;
    
    private List<UpgradeIndicatorUI> upgradeIndicators = new List<UpgradeIndicatorUI>();
    public int ActiveUpgradesAmount { get; private set; }
    public int PendingUpgradesAmount { get; private set; }

    public bool IsFull => ActiveUpgradesAmount + PendingUpgradesAmount >= upgradeIndicators.Count;
    
    public void CreateIndicators(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            upgradeIndicators.Add(Instantiate(upgradeIndicatorPrefab, transform));
        }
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
        for (int i = 0; i < ActiveUpgradesAmount; i++)
        {
            upgradeIndicators[i].SetActiveColor();
        }
        
        for (int i = ActiveUpgradesAmount; i < ActiveUpgradesAmount + PendingUpgradesAmount; i++)
        {
            upgradeIndicators[i].SetPendingColor();
        }
    }
    
}
