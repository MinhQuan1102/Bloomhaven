using System.Collections;
using System.Collections.Generic;

public class EnemyActionCard : BaseActionCard
{
    public bool IsReuseable;
    protected List<BaseActionData> listCardAction;

    public EnemyActionCard(string name, string characterName, int initiativeValue, bool isReusable)
    {
        Name = name;
        CharacterName = characterName;
        InitiativeValue = initiativeValue;
        IsReuseable = isReusable;
        listCardAction = new();
    }

    public List<BaseActionData> GetListCardAction() => listCardAction;
    public string GetName() => Name;

    public void AddCardAction(BaseActionData actionData)
    {
        listCardAction.Add(actionData);
    }
}