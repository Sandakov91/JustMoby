using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradableAttribute
{
    public UpgradableAttributeSettings.Settings settings;
    public int upgradesAmount { get; private set; }
    
    public UpgradableAttribute(UpgradableAttributeSettings.Settings _settings)
    {
        settings = _settings;
    }
    
    public void SetUpgradesAmount(int amount)
    {
        upgradesAmount = amount;
        PlayerPrefs.SetInt(settings.attributeID.ToString(), upgradesAmount);
    }
}
