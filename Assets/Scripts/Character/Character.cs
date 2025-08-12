using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

[DefaultExecutionOrder(-1000)]
public class Character : MyMono
{
    private Attributes attributes;
    
    [Inject]
    private void Init(Attributes _attributes)
    {
        attributes = _attributes;
    }
    
    private void Awake()
    {
        character = this;
        foreach (var (key, value) in attributes.upgradableAttributes)
        {
            value.SetUpgradesAmount(PlayerPrefs.GetInt(key.ToString()));
        }
    }
}
