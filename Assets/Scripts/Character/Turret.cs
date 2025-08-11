using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class Turret : MyMono
{
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Bullet bulletPrefab;
    
    private float bulletSpeed;
    private float reloadTime;
    private float reloadTimer;
    private float bulletDamage;
    private bool canShoot;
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
        canShoot = true;
        bulletSpeed = attributes.baseAttributeSettings.bulletSpeed;
        reloadTime = attributes.baseAttributeSettings.turretReloadTime;
        input.OnAttack += LaunchBullet;
        attributes.OnAttirbutesChange += UpdateDamage;
    }

    private void Update()
    {
        UpdateTimer();
    }

    private void LaunchBullet()
    {
        if (canShoot)
        {
            Bullet bullet = Instantiate(bulletPrefab, spawnPoint.position, Quaternion.identity, null);
            bullet.Launch(transform.forward, bulletSpeed, bulletDamage);
            canShoot = false;
            reloadTimer = reloadTime;
        }
    }
    
    private void UpdateDamage()
    {
        bulletDamage = attributes.GetAttributeValue(AttributeID.Damage);
    }

    private void UpdateTimer()
    {
        if (reloadTimer > 0)
        {
            reloadTimer -= Time.deltaTime;
            canShoot = reloadTimer <= 0;
        }
        
    }
}
