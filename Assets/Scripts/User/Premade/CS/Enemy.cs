using System;
using UnityEngine;

public class Enemy : Health
{
    private const string TargetTag = "Player";
    
    [SerializeField] public float meleeRange;
    [SerializeField] public float rangedRange;
    
    [SerializeField] public uint meleeDamage;
    [SerializeField] public uint rangedDamage;
    
    private ICombatStrategy combatStrategy;

    private void Awake()
    {
        combatStrategy = GetComponent<ICombatStrategy>();
    }

    private void Update()
    {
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