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
#if UNITY_STANDALONE_WIN
        InputBase input = Container.InstantiatePrefabForComponent<InputBase>(inputPC);
#elif UNITY_ANDROID || UNITY_IOS
        InputBase input = Container.InstantiatePrefabForComponent<InputBase>(inputMobile);
#endif
        Container.Bind<InputBase>().FromInstance(input).AsSingle();

        Container.Bind<Attributes>().AsSingle();
        Container.Bind<LocalizationSystem>().AsSingle();
    }
}
