using System.Collections.Generic;
using UnityEngine;

public class CombatStrategy : MonoBehaviour, ICombatStrategy
{
    private float attackCooldown = 5f;
    private float lastAttackTime = Mathf.NegativeInfinity;
    
    public Health DetermineTarget(float range, string objectTag, bool isDead)
    {
        Collider[] inRangeColliders = Physics.OverlapSphere(transform.position, range);
        List<(float, Health)> foundTargets = new List<(float, Health)>();
        foreach (var potentialTarget in inRangeColliders)
        {
            if (Physics.Raycast(
                    transform.position, 
                    (potentialTarget.transform.position - transform.position).normalized,
                    out RaycastHit hit, 
                    range))
            {
                if (hit.collider != potentialTarget) continue;
            }
            
            if (!potentialTarget.CompareTag(objectTag)) continue;
            
            if (potentialTarget.TryGetComponent<Health>(out Health target))
            {
                if ((target.GetHealth() == 0) != isDead) continue;
                foundTargets.Add((Vector3.Distance(potentialTarget.ClosestPoint(transform.position), transform.position), target));
            }
        }

        if (foundTargets.Count == 0) return null;
        
        int currentBestIndex = 0;
        for (int i = 0; i < foundTargets.Count; i++)
        {
            if (currentBestIndex == i) continue;

            if (foundTargets[i].Item1 < foundTargets[currentBestIndex].Item1)
            {
                currentBestIndex = i;
            }
        }
        
        return foundTargets[currentBestIndex].Item2;
    }

    public bool Attack(Health target, uint damageAmount)
    {
        if (Time.time - lastAttackTime < attackCooldown) return false;
        
        lastAttackTime = Time.time;
        
        var startingHealth = target.GetHealth();
        
        if (damageAmount > startingHealth)
        {
            damageAmount = startingHealth;
        }
        
        target.LoseHealth(damageAmount);
        
        return target.GetHealth() < startingHealth;
    }
}
