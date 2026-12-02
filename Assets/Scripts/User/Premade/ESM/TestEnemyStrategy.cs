using System.Collections.Generic;
using UnityEngine;

public interface TestEnemyStrategy
{
    public void Station(Vector3 position);
    public void Patrol(List<Vector3> patrolPoints);
    public void Chase(GameObject chaseTarget);
}
