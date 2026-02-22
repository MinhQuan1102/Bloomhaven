using System.Collections.Generic;

public abstract class CardBonusEffect
{
    public int RemainingCount = 100;
    public bool IsAppliedThisRoundOnly = false;
    public bool IsOnGoingEffect = false;
    public List<IBonusWithCondition> ListBonusWithCondition = new();

    public void AddBonusWithCondition(IBonusWithCondition bonusWithCondition)
    {
        ListBonusWithCondition.Add(bonusWithCondition);
    }
    protected bool Consume()
    {
        if (IsOnGoingEffect) return true;
        RemainingCount--;
        return RemainingCount <= 0;
    }

    public abstract string GetDesc();
    public abstract bool CanApply(ActionContext actionContext);
    public virtual void OnApply(BaseCharacter owner) { }
    public virtual void OnRemove(BaseCharacter owner) { }
}