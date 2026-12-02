using System;
using UnityEngine;

public class HealthPack : MonoBehaviour
{
    public uint healValue = 50;
    
    private void OnTriggerStay(Collider other)
    {
        var health = other.GetComponent<IHealth>();
        
        if (health == null) return;
        if (health.GetHealth() == 0) return;
        
        health.GainHealth(healValue);
        Destroy(gameObject);
    }
}
