using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MobileInputWindowUI : MyMono
{    
    [SerializeField] private Joystick leftJoystick;
    [SerializeField] private Joystick rightJoystick;
    [SerializeField] private Button shootButton;

    public Joystick LeftJoystick => leftJoystick;
    public Joystick RightJoystick => rightJoystick;
    public Button ShootButton => shootButton;
    
    private void Awake()
    {
        mobileInputWindowUI = this;
        gameObject.SetActive(false);
    }
}
