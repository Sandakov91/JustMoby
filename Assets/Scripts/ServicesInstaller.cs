using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class ServicesInstaller : MonoInstaller
{
    [SerializeField] private InputPC inputPC;
    [SerializeField] private InputMobile inputMobile;
    
    public override void InstallBindings()
    {
        InputBase input = Container.InstantiatePrefabForComponent<InputBase>(inputPC);
        Container.Bind<InputBase>().FromInstance(input).AsSingle();

        Container.Bind<Attributes>().AsSingle();
    }
}
