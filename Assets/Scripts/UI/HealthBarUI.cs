using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class HealthBarUI : MyMono
{
    private Attributes attributes;
    private float baseHpBarLength;
    private float hpBarLengthPerUpgrade;
    
    [Inject]
    private void Init(Attributes _attributes)
    {
        attributes = _attributes;
    }

    private void Start()
    {
        baseHpBarLength = _rectTransform.sizeDelta.x;
        hpBarLengthPerUpgrade = baseHpBarLength / attributes.GetAttribute(AttributeID.Health).settings.baseValue;
        UpdateHPBar();
        attributes.OnAttirbutesChange += UpdateHPBar;
    }

    private void UpdateHPBar()
    {
        UpgradableAttribute attribute = attributes.GetAttribute(AttributeID.Health);
        _rectTransform.sizeDelta = new Vector2(baseHpBarLength + attribute.upgradesAmount * attribute.settings.bonusForUpgrade * hpBarLengthPerUpgrade, _rectTransform.sizeDelta.y);
    }
}
