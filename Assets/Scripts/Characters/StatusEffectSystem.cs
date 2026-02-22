using System;
using System.Collections.Generic;
using UnityEngine;

public class StatusEffectSystem : MonoBehaviour
{
    public event EventHandler<EStatusEffect> OnApplyEffect;
    public event EventHandler<EStatusEffect> OnRemoveEffect;
    [SerializeField] private HashSet<EStatusEffect> listStatusEffect = new();

    private void Awake()
    {
        // listStatusEffect.Add(StatusEffect.Burned);
        // listStatusEffect.Add(StatusEffect.Poisoned);
        // listStatusEffect.Add(StatusEffect.Immobilized);
        // listStatusEffect.Add(StatusEffect.Disarmed);
    }

    public HashSet<EStatusEffect> GetListStatusEffect() => listStatusEffect;

    public void ApplyEffect(EStatusEffect effect)
    {
        listStatusEffect.Add(effect);
        if (effect == EStatusEffect.Strengthen) RemoveEffect(EStatusEffect.Weaken);
        if (effect == EStatusEffect.Weaken) RemoveEffect(EStatusEffect.Strengthen);
        OnApplyEffect?.Invoke(this, effect);
    }

    public void RemoveEffect(EStatusEffect effect)
    {
        listStatusEffect.Remove(effect);
        OnRemoveEffect?.Invoke(this, effect);
    }

    public bool ContainsEffect(EStatusEffect effect) => listStatusEffect.Contains(effect);
}