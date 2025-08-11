using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public partial class MyMono : MonoBehaviour
{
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
    
    ///////// MobileInputWindowUI  ////////
    
    protected static MobileInputWindowUI _mobileInputWindowUI;

    public static MobileInputWindowUI mobileInputWindowUI
    {
        get => _mobileInputWindowUI;
        protected set => _mobileInputWindowUI = value;
    }
}
