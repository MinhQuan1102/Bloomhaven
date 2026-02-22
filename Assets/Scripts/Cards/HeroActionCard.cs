using System.Collections;
using System.Collections.Generic;

public class HeroActionCard : BaseActionCard
{
    public bool IsBurnedAfterUseTop = false;
    public bool IsBurnedAfterUseBottom = false;
    public bool IsOnGoingEffectTop = false;
    public bool IsOnGoingEffectBottom = false;
    public int Index;
    public BaseHeroCharacter Hero;
    protected List<BaseActionData> listCardActionTop;
    protected List<BaseActionData> listCardActionBottom;

    public HeroActionCard(BaseHeroCharacter baseHeroCharacter, string name, int initiativeValue, int index)
    {
        Hero = baseHeroCharacter;
        Name = name;
        Index = index;
        InitiativeValue = initiativeValue;
        listCardActionTop = new();
        listCardActionBottom = new();
    }

    public List<BaseActionData> GetListCardActionTop() => listCardActionTop;
    public List<BaseActionData> GetListCardActionBottom() => listCardActionBottom;
    public string GetName() => Name;

    public void AddCardActionTop(BaseActionData actionData)
    {
        listCardActionTop.Add(actionData);
    }

    public void AddCardActionBottom(BaseActionData actionData)
    {
        listCardActionBottom.Add(actionData);
    }
}