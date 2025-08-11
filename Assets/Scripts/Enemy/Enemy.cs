using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class Enemy : MyMono
{
    [SerializeField] private Material idleMaterial;
    [SerializeField] private Material hitMaterial;
    [SerializeField] private float maxHp;
    
    private float currentHP;
    private Attributes attributes;
    
    [Inject]
    private void Init(Attributes _attributes)
    {
        attributes = _attributes;
    }
    
    private void Start()
    {
        currentHP = maxHp;
    }

    public void Hit(float damage)
    {
        currentHP -= damage;
        if (currentHP < 0)
        {
            attributes.AddAvailableUpgrade();
            Destroy(gameObject);
        }
    }
}
