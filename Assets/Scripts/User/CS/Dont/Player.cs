using UnityEngine;

public class Player : Health
{
    private const string TargetTag = "Enemy";
    
    public float meleeRange = 5;
    public float rangedRange = 10;
    
    public uint meleeDamage = 50;
    public uint rangedDamage = 25;
    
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
