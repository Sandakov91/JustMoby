using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

public class EnemySpawner : MyMono
{
    [SerializeField] private float minHp;
    [SerializeField] private float maxHp;
    [SerializeField] private List<Transform> patrolPoints;

    [Inject] private Enemy.Factory enemyFactory;
    private void Start()
    {
        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        Enemy enemy = enemyFactory.Create();
        enemy.transform.position = transform.position;
        enemy.SetValues(Random.Range(minHp, maxHp), patrolPoints);
        enemy.OnKilled += SpawnEnemy;
    }
}
