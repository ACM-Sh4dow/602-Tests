using UnityEngine;

public abstract class Health : MonoBehaviour, IHealth
{
    private const uint MaxHealth = 100;
    private uint currentHealth = MaxHealth;

    private float lastDamagedTime = Mathf.NegativeInfinity;
    private float invulnerableTime = 2.5f;
    
    public void LoseHealth(uint amount)
    {
        if (Time.time - lastDamagedTime < invulnerableTime) return;
        
        var damageAmount = (uint)Mathf.Abs(amount);
        if (damageAmount > currentHealth) damageAmount = currentHealth;
        
        currentHealth -= damageAmount;
        lastDamagedTime = Time.time;
    }

    public void GainHealth(uint amount)
    {
        currentHealth += (uint)Mathf.Abs(amount);
        
        if (currentHealth > MaxHealth)
        {
            currentHealth = MaxHealth;
        }
    }

    public uint GetHealth()
    {
        return currentHealth;
    }
}
