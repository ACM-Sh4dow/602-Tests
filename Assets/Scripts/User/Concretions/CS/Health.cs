using UnityEngine;

public abstract class Health : MonoBehaviour, IHealth
{
    private const uint MaxHealth = 100;
    private uint currentHealth = MaxHealth;
    
    public void LoseHealth(uint amount)
    {
        if (currentHealth <= 0) return;
        
        currentHealth -= (uint)Mathf.Abs(amount);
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
