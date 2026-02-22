using System;
using System.Collections.Generic;

[Serializable]
public class BaseActionData
{
    public BaseAction BaseAction;
    public int Range = 1;
    public int TargetCount = 1;
    private AttackAction attackAction;
    private MoveAction moveAction;
    private BuffAction buffAction;
    private DebuffAction debuffAction;
    public List<IActionEffect> ListEffect = new();
  

    public BaseActionData(BaseAction baseAction)
    {
        BaseAction = baseAction;
    }

    public BuffAction BuffAction
    {
        get
        {
            buffAction ??= new BuffAction();
            return buffAction;
        }
    }

    public AttackAction AttackAction
    {
        get
        {
            attackAction ??= new AttackAction();
            return attackAction;
        }
    }
    
    public MoveAction MoveAction
    {
        get
        {
            moveAction ??= new MoveAction();
            return moveAction;
        }
    }

    public DebuffAction DebuffAction
    {
        get
        {
            debuffAction ??= new DebuffAction();
            return debuffAction;
        }
    }

    public void AddEffect(IActionEffect actionEffect)
    {
        ListEffect.Add(actionEffect);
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