using System;
using UnityEngine;

[RequireComponent(typeof(BaseCharacter))]
public class ShieldSystem : MonoBehaviour
{
    public event EventHandler<int> OnGainedShield;
    public event EventHandler<int> OnGainedRetaliate;
    private BaseCharacter character;
    private int shieldValue = 0;
    private int retaliateValue;
    private int retaliateRange;

    private void Awake()
    {
        character = GetComponent<BaseCharacter>();
        // shieldValue = 0;
    }

    public int GetShieldValue() => shieldValue;
    public int GetRetaliateValue() => retaliateValue;
    public int GetRetaliateRange() => retaliateRange;
    public void ClearShieldValue() 
    {
        shieldValue = 0;
        OnGainedShield?.Invoke(this, shieldValue);
    }
    public void ClearRetaliateValue()
    {
        retaliateValue = 0;
        OnGainedRetaliate?.Invoke(this, retaliateValue);
    }

    public void GainShield(int amount)
    {
        shieldValue += amount;
        if (shieldValue < 0) shieldValue = 0;
        OnGainedShield?.Invoke(this, shieldValue);
    }

    public void GainRetaliate(int amount, int retaliateRange)
    {
        retaliateValue += amount;
        this.retaliateRange = retaliateRange;
        if (retaliateValue < 0) retaliateValue = 0;
        OnGainedRetaliate?.Invoke(this, retaliateValue);
    }
}