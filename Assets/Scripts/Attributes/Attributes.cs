using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class Attributes
{
    public Dictionary<AttributeID, UpgradableAttribute> upgradableAttributes { get; private set; }
    public BaseAttributeSettings baseAttributeSettings { get; private set; }
    
    private int availableUpgradesAmount;
    public event Action OnAttirbutesChange;
    public event Action OnReset;
    
    public int AvailableUpgradesAmount
    {
        get { return availableUpgradesAmount; }
        set { availableUpgradesAmount = value; }
    }

    [Inject] public Attributes(UpgradableAttributeSettings _settings, BaseAttributeSettings _baseAttributeSettings)
    {
        upgradableAttributes = new Dictionary<AttributeID, UpgradableAttribute>();
        _settings.settings.ForEach(a => upgradableAttributes.Add(a.attributeID, new UpgradableAttribute(a)));
        baseAttributeSettings = _baseAttributeSettings;
    }

    public void AddAvailableUpgrade() => availableUpgradesAmount++;
    
    public UpgradableAttribute GetAttribute(AttributeID id)
    {
        UpgradableAttribute attribute;
        upgradableAttributes.TryGetValue(id, out attribute);

        return attribute;
    }
    
    public float GetAttributeValue(AttributeID id)
    {
        upgradableAttributes.TryGetValue(id, out var attribute);

        return attribute.settings.baseValue + attribute.settings.bonusForUpgrade * attribute.upgradesAmount;
    }

    public void OnAttirbutesUpdate()
    {
        OnAttirbutesChange?.Invoke();
    }
    
    public void OnProgressReset()
    {
        OnReset?.Invoke();
        OnAttirbutesChange?.Invoke();
    }
}
