using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradableAttribute
{
    public UpgradableAttributeSettings.Settings settings;
    public float upgradesAmount;

    public UpgradableAttribute(UpgradableAttributeSettings.Settings _settings)
    {
        settings = _settings;
        upgradesAmount = 0;
    }
}
