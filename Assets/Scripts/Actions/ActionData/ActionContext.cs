using System.Collections.Generic;

public class ActionContext
{
    public BaseCharacter Caster;
    public BaseCharacter Targets;
    // public GridPosition Position;
    public BaseActionData ActionData;

    public int AttackModifier;
    public bool IsInstantKill;
    public List<IActionEffect> ListActionEffect = new();

    public ActionContext(BaseCharacter caster, BaseCharacter target, BaseActionData baseActionData)
    {
        Caster = caster;
        Targets = target;
        ActionData = baseActionData;
    }
}