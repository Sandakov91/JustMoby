using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class LocalizationChangeButton : MyMono
{
    [SerializeField] private LocalizationID localizationID;
    
    private LocalizationSystem localizationSystem;

    [Inject]
    private void Init(LocalizationSystem _localizationSystem)
    {
        localizationSystem = _localizationSystem;
    }

    public void ChangeLocalization()
    {
        localizationSystem.ChangeLocalization(localizationID);
    }
}
