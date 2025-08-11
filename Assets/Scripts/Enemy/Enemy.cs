using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class Enemy : MyMono
{
    [SerializeField] private EnemyVisual visual;
    
    private Attributes attributes;
    private float currentHP;
    private List<Transform> patrolPoints;
    private int currentpatrolPoint;
    
    public event Action OnKilled;
    
    public class Factory : PlaceholderFactory<Enemy> { }
    
    [Inject]
    private void Init(Attributes _attributes)
    {
        attributes = _attributes;
    }

    private void Update()
    {
        if (Vector3.Distance(transform.position, patrolPoints[currentpatrolPoint].position) <= _navMeshAgent.stoppingDistance)
        {
            currentpatrolPoint++;
            currentpatrolPoint = currentpatrolPoint >= patrolPoints.Count ? 0 : currentpatrolPoint;
            _navMeshAgent.SetDestination(patrolPoints[currentpatrolPoint].position);
        }
    }
    
    public void SetValues(float _currentHP, List<Transform> _patrolPoints)
    {
        currentHP = _currentHP;
        patrolPoints = _patrolPoints;
        currentpatrolPoint = 0;
        _navMeshAgent.SetDestination(patrolPoints[currentpatrolPoint].position);
    }
    
    public void Hit(float damage)
    {
        currentHP -= damage;
        visual.Hit();
        if (currentHP < 0)
        {
            OnDeath();
        }
    }

    private void OnDeath()
    {
        attributes.AddAvailableUpgrade();
        OnKilled?.Invoke();
        Destroy(gameObject);
    }
    

}
