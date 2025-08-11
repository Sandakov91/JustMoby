using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class Turret : MyMono
{
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private float bulletSpeed;

    private float bulletDamage;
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
        UpdateDamage();
        input.OnAttack += LaunchBullet;
        attributes.OnAttirbutesChange += UpdateDamage;
    }

    private void LaunchBullet()
    {
        Bullet bullet = Instantiate(bulletPrefab, spawnPoint.position, Quaternion.identity, null);
        bullet.Launch(input.RotationAxis.Vector2ToVector3(), bulletSpeed, bulletDamage);
    }
    
    private void UpdateDamage()
    {
        bulletDamage = attributes.GetAttributeValue(AttributeID.Damage);
    }
}
