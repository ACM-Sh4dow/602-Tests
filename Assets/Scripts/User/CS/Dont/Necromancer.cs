using UnityEngine;

public class Necromancer : Health
{
    private const string TargetTag = "Enemy";

    [SerializeField] private float reviveRange;
    [SerializeField] private uint onReviveHealth;
    
    [SerializeField] private float reviveCooldown;
    private float lastReviveTime = Mathf.NegativeInfinity;
    
    private ICombatStrategy combatStrategy;

    private void Awake()
    {
        combatStrategy = GetComponent<ICombatStrategy>();
    }

    private void Update()
    {
        if (GetHealth() <= 0) return;
        if (Time.time - lastReviveTime < reviveCooldown) return;
        
        var reviveTarget = combatStrategy.DetermineTarget(reviveRange, TargetTag, true);
        if (reviveTarget)
        {
            reviveTarget.GainHealth(onReviveHealth);
            lastReviveTime = Time.time;
        }
    }
}
