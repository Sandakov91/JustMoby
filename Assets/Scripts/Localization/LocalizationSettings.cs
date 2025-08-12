using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

[CreateAssetMenu(fileName = "LocalizationSettings", menuName = "ScriptableObjects/LocalizationSettings", order = 0)]
public class LocalizationSettings : ScriptableObjectInstaller<LocalizationSettings>
{
    public LocalizationHolder localizationHolder;
    
    public override void InstallBindings()
    {
        Container.Bind<LocalizationHolder>().FromInstance(localizationHolder).AsSingle();
    }
}
