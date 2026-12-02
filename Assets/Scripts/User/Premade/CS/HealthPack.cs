using System;
using UnityEngine;

public class HealthPack : MonoBehaviour
{
    [SerializeField] public uint healValue;
    
    private void OnTriggerEnter(Collider other)
    {
        var health = other.GetComponent<IHealth>();
        
        if (health == null) return;
        if (health.GetHealth() == 0) return;
        
        health.GainHealth(healValue);
        Destroy(gameObject);
    }
}
