using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class CharacterInstaller : MonoInstaller
{
    [SerializeField] private Character characterPrefab;

    public override void InstallBindings()
    {
        Character character = Container.InstantiatePrefabForComponent<Character>(characterPrefab, transform.position, Quaternion.identity, null);
        Container.Bind<Character>().FromInstance(character).AsSingle();
    }
}
