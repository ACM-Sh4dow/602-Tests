using UnityEngine;

public interface ICombatStrategy
{
    public Health DetermineTarget(float range, string objectTag, bool isDead);
    
    public bool Attack(Health target, uint damageAmount);
}
