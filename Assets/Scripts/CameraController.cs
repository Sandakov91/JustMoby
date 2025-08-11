using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MyMono
{
    private Vector3 relativePositionToPlayer;

    private void Start()
    {
        relativePositionToPlayer = transform.position - character.transform.position;
    }

    private void Update()
    {
        transform.position = character.transform.position + relativePositionToPlayer;
    }
}
