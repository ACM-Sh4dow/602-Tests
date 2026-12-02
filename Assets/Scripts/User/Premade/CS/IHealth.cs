using UnityEngine;

public interface IHealth
{
    public void LoseHealth(uint amount);
    public void GainHealth(uint amount);
    public uint GetHealth();
}
