using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class Trap : GridContent, IEffectContainer
{
    public int Damage = 2;
    public List<IActionEffect> ListEffect = new();

    void Awake()
    {
        // AddEffect(new StunEffect());
    }

    public void SetDamage(int damage)
    {
        Damage = damage;
    }

    public void Trigger(BaseCharacter character)
    {
        foreach (IActionEffect effect in ListEffect)
        {
            effect.Apply(character);
        }

        if (character is BaseHeroCharacter hero)
        {
            hero.BeforeTakeDamage(EDamageType.Trap, Damage);
        }
        else if (character is BaseEnemyCharacter enemy)
        {
            enemy.TakeDamage(Damage);
        }
        Remove();
    }

    public void Disarm()
    {
        Remove();
    }

    public void AddEffect(IActionEffect actionEffect)
    {
        ListEffect.Add(actionEffect);
    }

    public override string GetName() => "Trap";
    public override string GetDesc()
    {
        StringBuilder stringBuilder = new();
        if (Damage > 0)
        {
            stringBuilder.Append($"Damage: {Damage}, ");
        }
        foreach(IActionEffect actionEffect in ListEffect)
        {
            stringBuilder.Append(actionEffect.GetEffectName() + ", ");
        }

        return stringBuilder.ToString()[..^2];
    }


    public bool HasEffect<T>() where T : IActionEffect
    {
        foreach (var effect in ListEffect)
        {
            if (effect is T)
                return true;
        }
        return false;
    }
}