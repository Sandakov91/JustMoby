using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class ResetButtonUI : MyMono
{
    private Attributes attributes;

    [Inject]
    private void Init(Attributes _attributes)
    {
        attributes = _attributes;
    }
    
    public void ResetProgress()
    {
        PlayerPrefs.DeleteAll();
        foreach (var (key, value) in attributes.upgradableAttributes)
        {
            value.SetUpgradesAmount(0);
        }
        attributes.OnProgressReset();
    }
}
