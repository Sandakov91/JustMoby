using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyMono : MonoBehaviour
{
    ///////// Rigidbody  ////////
    
    private Rigidbody __rigidbody;
    private bool __rigidbodyLoaded;

    public Rigidbody _rigidbody {   
        get
        {
            if (!__rigidbodyLoaded)
            {
                __rigidbodyLoaded = true;
                __rigidbody = GetComponentInChildren(typeof(Rigidbody), true) as Rigidbody;
            }
            
            return __rigidbody;
        }
    }
    
    ///////// Character  ////////
    
    protected static Character _character;

    public static Character character
    {
        get => _character;
        protected set => _character = value;
    }
    
    ///////// AttributeUpgraderWindowUI  ////////
    
    protected static AttributeUpgraderWindowUI _attributeUpgraderWindowUI;

    public static AttributeUpgraderWindowUI attributeUpgraderWindowUI
    {
        get => _attributeUpgraderWindowUI;
        protected set => _attributeUpgraderWindowUI = value;
    }
}
