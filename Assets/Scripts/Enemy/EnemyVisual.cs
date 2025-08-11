using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyVisual : MyMono
{
    [SerializeField] private Material idleMaterial;
    [SerializeField] private Material hitMaterial;
    [SerializeField] private float hitTime;

    private float hitTimer;

    private void Update()
    {
        UpdateTimer();
    }

    public void Hit()
    {
        _renderer.sharedMaterial = hitMaterial;
        hitTimer = hitTime;
    }

    private void UpdateTimer()
    {
        if (hitTimer > 0)
        {
            hitTimer -= Time.deltaTime;
            if (hitTimer <= 0)
            {
                _renderer.sharedMaterial = idleMaterial;
            }
        }
    }
    
}
