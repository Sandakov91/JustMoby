using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MyMono
{
    private Vector3 direction;
    private float speed;
    private float damage;
    
    public void Launch(Vector3 _direction, float _speed, float _damage)
    {
        direction = _direction;
        speed = _speed;
        damage = _damage;
    }

    private void FixedUpdate()
    {
        _rigidbody.MovePosition(_rigidbody.position + speed * Time.fixedDeltaTime * direction);
    }

    private void OnCollisionEnter(Collision other)
    {
        Enemy enemy = other.gameObject.GetComponent<Enemy>();
        if (enemy)
        {
            enemy.Hit(damage);
        }
        
        Destroy(gameObject);
    }
}
