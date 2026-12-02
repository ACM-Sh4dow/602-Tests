using System;
using UnityEngine;

public class Enemy : Health
{
    private const string TargetTag = "Player";
    
    public float meleeRange = 3;
    public float rangedRange = 7.5f;
    
    public uint meleeDamage = 20;
    public uint rangedDamage = 10;
    
    private ICombatStrategy combatStrategy;

    private void Awake()
    {
        combatStrategy = GetComponent<ICombatStrategy>();
    }

    private void Update()
    {
        if (combatStrategy == null) return;
        if (GetHealth() <= 0) return;
        
        var meleeTarget = combatStrategy.DetermineTarget(meleeRange, TargetTag, false);
        if (meleeTarget)
        {
            combatStrategy.Attack(meleeTarget, meleeDamage);
            return;
        }
        
        var rangedTarget = combatStrategy.DetermineTarget(rangedRange, TargetTag, false);
        if (rangedTarget)
        {
            combatStrategy.Attack(rangedTarget, rangedDamage);
        }
    }
}