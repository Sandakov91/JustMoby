using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class CharacterTurretController : MyMono
{
    private InputBase input;
    private Vector3 targetDirection;
    
    [Inject]
    private void Init(InputBase _input)
    {
        input = _input;
    }
    private void Update()
    {
        targetDirection = input.RotationAxis.Vector2ToVector3().normalized;
        int multiplier = Vector3.Dot(Vector3.right, targetDirection) > 0f ? 1 : -1;
        float angle = Vector3.Angle(Vector3.forward, targetDirection) * multiplier;
        Quaternion targetRotation = Quaternion.Euler(new Vector3(0f, angle, 0f));
        transform.rotation = targetRotation;
    }
}
