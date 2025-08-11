using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputBase : MyMono
{
    public Vector2 MoveAxis { get; protected set; }
    public Vector2 RotationAxis { get; protected set; }
    public event Action OnAttack;
    
    private void Update()
    {
        UpdateMovement();
        UpdateRotation();
        UpdateAttack();
    }

    protected virtual void UpdateMovement() { }
    protected virtual void UpdateRotation() { }
    protected virtual void UpdateAttack() { }

    protected void LaunchAttack()
    {
        OnAttack?.Invoke();
    }
}
