using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyStrategy : MonoBehaviour, TestEnemyStrategy
{
    private enum EnemyState
    {
        Stationed,
        Patrolling,
        Chasing
    }

    private EnemyState currentState = EnemyState.Stationed;
    
    private NavMeshAgent agent;
    
    private List<Vector3> waypoints = new List<Vector3>();
    private List<Vector3> storedWaypoints = new List<Vector3>();
    private GameObject target;
    private int currentIndex = 0;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void Station(Vector3 position)
    {
        currentState = EnemyState.Stationed;
        currentIndex = 0;
        target = null;
        
        waypoints.Clear();

        if (storedWaypoints.Count != 0)
        {   
            waypoints.AddRange(storedWaypoints);
        }
        else
        {
            waypoints.Add(position);
        }
    }

    public void Patrol(List<Vector3> patrolPoints)
    {
        currentState = EnemyState.Patrolling;
        currentIndex = 0;
        target = null;

        waypoints.Clear();
        if (storedWaypoints.Count != 0)
        {
            waypoints.AddRange(storedWaypoints);
            storedWaypoints.Clear();
        }
        else
        {
            waypoints.AddRange(patrolPoints);
        }
    }

    public void Chase(GameObject chaseTarget)
    {
        currentState = EnemyState.Chasing;
        currentIndex = 0;

        storedWaypoints.Clear();
        storedWaypoints.AddRange(waypoints);
        waypoints.Clear();
        target = chaseTarget;
    }

    private void FixedUpdate()
    {
        if (currentState != EnemyState.Chasing)
        {
            var nearbyObjects = Physics.OverlapSphere(transform.position, 2f);
            foreach (var nearbyObject in nearbyObjects)
            {
                if (nearbyObject.CompareTag("Player"))
                {
                    Chase(nearbyObject.gameObject);
                }
            }
        }
        else
        {
            var nearbyObjects = Physics.OverlapSphere(transform.position, 3f);
            foreach (var nearbyObject in nearbyObjects)
            {
                if (nearbyObject.CompareTag("Player"))
                {
                    break;
                }
            }

            if (storedWaypoints.Count == 0)
            {
                Station(transform.position);
            }
            else if (storedWaypoints.Count == 1)
            {
                Station(storedWaypoints[0]);
            }
            else
            {
                Patrol(storedWaypoints);
            }
        }
        
        switch (currentState)
        {
            case EnemyState.Stationed:
                if (waypoints.Count == 0) break;
                if (agent.destination != waypoints[0])
                {
                    agent.SetDestination(waypoints[0]);
                }
                if (waypoints[0] == transform.position)
                {
                    waypoints.RemoveAt(0);
                }
                break;
            case EnemyState.Patrolling:
                if (waypoints.Count == 0) break;
                if (agent.destination != waypoints[currentIndex % waypoints.Count])
                {
                    agent.SetDestination(waypoints[currentIndex % waypoints.Count]);
                }

                if (transform.position == waypoints[currentIndex % waypoints.Count])
                {
                    currentIndex++;
                }
                break;
            case EnemyState.Chasing:
                agent.SetDestination(target.transform.position);
                break;
        }
    }
}
