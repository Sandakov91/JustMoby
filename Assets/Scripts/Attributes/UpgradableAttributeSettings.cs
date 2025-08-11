using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class UpgradableAttributeSettings
{
    public List<Settings> settings;

    [Serializable]
    public class Settings
    {
        public AttributeID attributeID;
        public float baseValue;
        public float bonusForUpgrade;
        public int maxUpgradesAmount;
    }
}
