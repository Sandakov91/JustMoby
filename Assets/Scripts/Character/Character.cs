using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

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
    }
}
