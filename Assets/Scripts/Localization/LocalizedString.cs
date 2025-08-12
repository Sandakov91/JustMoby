using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Zenject;

public class LocalizedString : MyMono
{
    [SerializeField] private string key;

    private TextMeshProUGUI text;
    private LocalizationSystem localizationSystem;

    [Inject]
    private void Init(LocalizationSystem _localizationSystem)
    {
        localizationSystem = _localizationSystem;
    }
    
    private void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        UpdateText();
        localizationSystem.OnLocalizationChanged += UpdateText;
    }

    private void UpdateText()
    {
        text.text = localizationSystem.GetStringByKey(key);
    }
}
