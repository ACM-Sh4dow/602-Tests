using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyStrategy : MonoBehaviour, IEnemyStrategy
{
    public void Station(Vector3 position)
    {
        throw new NotImplementedException();
    }

    public void Patrol(List<Vector3> patrolPoints)
    {
        throw new NotImplementedException();
    }

    public void Chase(GameObject chaseTarget)
    {
        throw new NotImplementedException();
    }
}
