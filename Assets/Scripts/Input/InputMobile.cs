using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputMobile : InputBase
{
    private void Start()
    {
        mobileInputWindowUI.gameObject.SetActive(true);
        mobileInputWindowUI.ShootButton.onClick.AddListener(LaunchAttack);
    }

    protected override void UpdateMovement()
    {
        MoveAxis = new Vector2(mobileInputWindowUI.LeftJoystick.Horizontal, mobileInputWindowUI.LeftJoystick.Vertical);
    }

    protected override void UpdateRotation()
    {
        RotationAxis = new Vector2(mobileInputWindowUI.RightJoystick.Horizontal, mobileInputWindowUI.RightJoystick.Vertical);
    }

}
