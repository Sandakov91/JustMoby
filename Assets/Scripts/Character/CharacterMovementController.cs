using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class CharacterMovementController : MyMono
{
    private float moveSpeed;
    private float rotationSpeed;
    private Vector3 targetDirection;
    private InputBase input;
    private Attributes attributes;
    
    [Inject]
    private void Init(InputBase _input, Attributes _attributes)
    {
        input = _input;
        attributes = _attributes;
    }

    private void Start()
    {
        UpdateSpeed();
        rotationSpeed = attributes.baseAttributeSettings.characterRotationSpeed;
        attributes.OnAttirbutesChange += UpdateSpeed;
    }

    private void Update()
    {
        targetDirection = input.MoveAxis.Vector2ToVector3().normalized;
    }

    private void FixedUpdate()
    {
        if (targetDirection != Vector3.zero)
        {
            Vector3 newPosition = _rigidbody.position + transform.forward * moveSpeed * Time.fixedDeltaTime;
            _rigidbody.MovePosition(newPosition);

            int multiplier = Vector3.Dot(Vector3.right, targetDirection) > 0f ? 1 : -1;
            float angle = Vector3.Angle(Vector3.forward, targetDirection) * multiplier;
            Quaternion targetRotation = Quaternion.Euler(new Vector3(0f, angle, 0f));
            _rigidbody.rotation = Quaternion.Slerp(_rigidbody.rotation, targetRotation, rotationSpeed);
        }
    }

    private void UpdateSpeed()
    {
        moveSpeed = attributes.GetAttributeValue(AttributeID.Speed);
    }
}
