using System.Collections.Generic;

public class ExecuteWithSpecialCondition : IBonusWithCondition
{

    public bool CanApply(ActionContext context)
    {
        GridPosition targetPosition = context.Targets.GetGridPosition();
        bool isNearOurAlly = LevelGrid.Instance.HasAnyAllyOnNeighborGridPositions(targetPosition, context.Caster);
        bool isAlone = !LevelGrid.Instance.HasAnyAllyOnNeighborGridPositions(targetPosition, context.Targets);
        return isNearOurAlly && isAlone;
    }

    public void Apply(ActionContext context)
    {
        context.IsInstantKill = true;
    }

    public string GetCardDesc()
    {
        string text = "Kill one adjacent enemy that is adjacent to none of their allies and also adjacent to any of your allies";
        return text;
    }

    public bool IsOptional() => false;
}