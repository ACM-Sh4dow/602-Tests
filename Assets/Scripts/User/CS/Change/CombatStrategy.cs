using System.Collections.Generic;
using UnityEngine;

public class CombatStrategy : MonoBehaviour, ICombatStrategy
{
    public Health DetermineTarget(float range, string objectTag, bool isDead)
    {
        throw new System.NotImplementedException();
    }

    public bool Attack(Health target, uint damageAmount)
    {
        throw new System.NotImplementedException();
    }
}
