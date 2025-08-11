using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

[CreateAssetMenu(fileName = "AttributesSettings", menuName = "ScriptableObjects/AttributesSettings", order = 1)]
public class AttributesSettingsInstaller : ScriptableObjectInstaller<AttributesSettingsInstaller>
{
     public UpgradableAttributeSettings upgradableAttributesSettings;
     
     public override void InstallBindings()
     {
          Container.Bind<UpgradableAttributeSettings>().FromInstance(upgradableAttributesSettings).AsSingle();
     }
}
