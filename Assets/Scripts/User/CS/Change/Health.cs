using UnityEngine;

public abstract class Health : MonoBehaviour, IHealth
{
    public void LoseHealth(uint amount)
    {
        throw new System.NotImplementedException();
    }

    public void GainHealth(uint amount)
    {
        throw new System.NotImplementedException();
    }

    public uint GetHealth()
    {
        throw new System.NotImplementedException();
    }
}
